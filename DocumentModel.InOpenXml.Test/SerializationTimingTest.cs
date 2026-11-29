namespace DocumentModel.InOpenXml.Test;

internal static class SerializationTimingTest
{
  public static void Run()
  {
    var collectionType = typeof(DocumentVariables);
    var itemType = typeof(DocumentVariable);
    var collectionWrite = GetCounter(nameof(ModelElement.WriteXml), collectionType);
    var itemWrite = GetCounter(nameof(ModelElement.WriteXml), itemType);
    var collectionRead = GetCounter(nameof(ModelElement.ReadXml), collectionType);
    var itemRead = GetCounter(nameof(ModelElement.ReadXml), itemType);

    var original = new DocumentVariables();
    original.Add(new DocumentVariable { Name = "name", Value = "value" });
    var serializer = XmlSerializationHelper.CreateXmlSerializer(collectionType);
    string xml;
    using (var output = new StringWriter())
    {
      serializer.Serialize(output, original, XmlSerializationHelper.Namespaces);
      xml = output.ToString();
    }

    AssertIncrement(nameof(ModelElement.WriteXml), collectionType, collectionWrite);
    AssertIncrement(nameof(ModelElement.WriteXml), itemType, itemWrite);

    DocumentVariables restored;
    using (var input = new StringReader(xml))
      restored = (DocumentVariables)serializer.Deserialize(input)!;
    if (restored.Count != 1 || restored[0].Name != "name" || restored[0].Value != "value")
      throw new InvalidOperationException("Document variables did not survive XML round-trip.");

    AssertIncrement(nameof(ModelElement.ReadXml), collectionType, collectionRead);
    AssertIncrement(nameof(ModelElement.ReadXml), itemType, itemRead);

    var zoomType = typeof(Zoom);
    var zoomWrite = GetCounter(nameof(ModelElement.WriteXml), zoomType);
    var zoomRead = GetCounter(nameof(ModelElement.ReadXml), zoomType);
    var zoom = new Zoom { Percent = 100 };
    var zoomSerializer = new XmlSerializer(zoomType);
    using (var output = new StringWriter())
    {
      zoomSerializer.Serialize(output, zoom);
      xml = output.ToString();
    }
    AssertIncrement(nameof(ModelElement.WriteXml), zoomType, zoomWrite);
    using (var input = new StringReader(xml))
    {
      var restoredZoom = (Zoom)zoomSerializer.Deserialize(input)!;
      if (restoredZoom.Percent?.ToString() != zoom.Percent?.ToString())
        throw new InvalidOperationException("Zoom did not survive XML round-trip.");
    }
    AssertIncrement(nameof(ModelElement.ReadXml), zoomType, zoomRead);

    Console.WriteLine("ModelElement XML timing test passed.");
  }

  private static (int Count, long Time) GetCounter(string method, Type type)
  {
    var counters = Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters;
    lock (counters)
    {
      var key = $"{nameof(ModelElement)}.{method}";
      if (counters.TryGetValue(key, out var counter) &&
          counter.SubCounters.TryGetValue(type.FullName ?? type.Name, out var value))
        return value;
      return (0, 0);
    }
  }

  private static void AssertIncrement(string method, Type type, (int Count, long Time) before)
  {
    var after = GetCounter(method, type);
    if (after.Count != before.Count + 1 || after.Time < before.Time)
      throw new InvalidOperationException($"Unexpected {method} timing for {type.FullName}.");
  }
}
