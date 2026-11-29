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

    var mixedCaseXml = xml.Replace("name=\"name\"", "NaMe=\"name\"");
    if (mixedCaseXml == xml)
      throw new InvalidOperationException("Expected generated name attribute was not written.");
    using (var input = new StringReader(mixedCaseXml))
    {
      var mixedCase = (DocumentVariables)serializer.Deserialize(input)!;
      if (mixedCase.Count != 1 || mixedCase[0].Name != "name")
        throw new InvalidOperationException("Generated metadata failed case-insensitive attribute lookup.");
    }
    TestReflectionMetadata();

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

  private static void TestReflectionMetadata()
  {
    if (ModelTypeRegistry.TryGet(typeof(ReflectionTimingModel), out _))
      throw new InvalidOperationException("Expected reflection-based metadata.");
    using var reader = XmlReader.Create(new StringReader("<root NAME=\"parent\" ignored=\"x\"><cHiLd NAME=\"nested\" /></root>"));
    var model = new ReflectionTimingModel();
    model.ReadXml(reader);
    if (model.Name != "parent" || model.Child?.Name != "nested")
      throw new InvalidOperationException("Reflection metadata failed case-insensitive XML lookup.");

    var info = typeof(ReflectionTimingModel).GetModelPropertiesInfo();
    var name = info.PropertiesByName[nameof(ReflectionTimingModel.Name)];
    var wasAttribute = name.IsXmlAttribute;
    try
    {
      name.IsXmlAttribute = false;
      if (info.AttributeProperties.Contains(name))
        throw new InvalidOperationException("Attribute metadata changes were not observed.");
      name.IsXmlAttribute = true;
      if (!info.AttributeProperties.Contains(name))
        throw new InvalidOperationException("Attribute metadata changes were not observed.");
    }
    finally
    {
      name.IsXmlAttribute = wasAttribute;
    }

    var contentInfo = typeof(ReflectionContentModel).GetModelPropertiesInfo();
    var child = contentInfo.PropertiesByName[nameof(ReflectionTimingModel.Child)];
    if (!ReferenceEquals(contentInfo.ContentProperty, child))
      throw new InvalidOperationException("Case-insensitive content property lookup failed.");
    child.IsContentProperty = false;
    if (!ReferenceEquals(typeof(ReflectionContentModel).GetModelPropertiesInfo().ContentProperty, child))
      throw new InvalidOperationException("Content property metadata was not restored.");
  }

  public static void Benchmark()
  {
    const int itemCount = 50;
    const int iterations = 2000;
    var original = new DocumentVariables();
    for (var i = 0; i < itemCount; i++)
      original.Add(new DocumentVariable { Name = $"name{i}", Value = $"value{i}" });
    var serializer = XmlSerializationHelper.CreateXmlSerializer(typeof(DocumentVariables));

    string Serialize()
    {
      using var output = new StringWriter();
      serializer.Serialize(output, original, XmlSerializationHelper.Namespaces);
      return output.ToString();
    }

    DocumentVariables Deserialize(string xml)
    {
      using var input = new StringReader(xml);
      return (DocumentVariables)serializer.Deserialize(input)!;
    }

    var sample = Serialize();
    for (var i = 0; i < 10; i++)
    {
      Serialize();
      Deserialize(sample);
    }

    var watch = Stopwatch.StartNew();
    for (var i = 0; i < iterations; i++)
      if (Serialize() != sample)
        throw new InvalidOperationException("Serialization output changed between iterations.");
    watch.Stop();
    Console.WriteLine($"Serialize {iterations} x {itemCount}: {watch.Elapsed.TotalMilliseconds:F3} ms");

    watch.Restart();
    for (var i = 0; i < iterations; i++)
    {
      var restored = Deserialize(sample);
      if (restored.Count != itemCount || restored[0].Name != "name0" || restored[itemCount - 1].Value != "value49")
        throw new InvalidOperationException("Benchmark round-trip failed.");
    }
    watch.Stop();
    Console.WriteLine($"Deserialize {iterations} x {itemCount}: {watch.Elapsed.TotalMilliseconds:F3} ms");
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

[System.Runtime.Serialization.DataContract]
internal class ReflectionTimingModel : ModelElement
{
  [System.Runtime.Serialization.DataMember]
  public string? Name { get; set; }

  [System.Runtime.Serialization.DataMember]
  public ReflectionTimingChild? Child { get; set; }
}

[System.Runtime.Serialization.DataContract]
internal class ReflectionTimingChild : ModelElement
{
  public ReflectionTimingChild() { }

  [System.Runtime.Serialization.DataMember]
  public string? Name { get; set; }
}

[DocumentModel.Attributes.ContentProperty("cHiLd")]
internal class ReflectionContentModel : ReflectionTimingModel
{
}
