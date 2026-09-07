using System.Text;

namespace DocumentModel.XmlSerialization;

using System.Xml;
using System.Xml.Serialization;

/// <summary>
/// Runtime XML serializer for DocumentModel elements.
/// </summary>
public class XmlModelSerializer
{
  internal string? DefaultNamespace;
  private Type? _rootType;
  private static readonly XmlWriterSettings s_writerSettings = new XmlWriterSettings() { Encoding = new UTF8Encoding(false), Indent = true };


  protected XmlModelSerializer()
  {
  }

  public XmlModelSerializer(Type type, XmlAttributeOverrides? overrides, Type[]? extraTypes, XmlRootAttribute? root, string? defaultNamespace) :
      this(type, overrides, extraTypes, root, defaultNamespace, null)
  {
  }

  public XmlModelSerializer(Type type, XmlRootAttribute? root) : this(type, null, Type.EmptyTypes, root, null, null)
  {
  }

  public XmlModelSerializer(Type type, Type[]? extraTypes) : this(type, null, extraTypes, null, null, null)
  {
  }

  public XmlModelSerializer(Type type, XmlAttributeOverrides? overrides) : this(type, overrides, Type.EmptyTypes, null, null, null)
  {
  }

  public XmlModelSerializer(XmlTypeMapping xmlTypeMapping)
  {
    //ArgumentNullException.ThrowIfNull(xmlTypeMapping);

    //if (Mode != SerializationMode.ReflectionOnly)
    //{
    //  _tempAssembly = GenerateTempAssembly(xmlTypeMapping);
    //}
    //_mapping = xmlTypeMapping;
  }

  public XmlModelSerializer(Type type) : this(type, (string?)null)
  {
  }

  public XmlModelSerializer(Type type, string? defaultNamespace)
  {
    //ArgumentNullException.ThrowIfNull(type);

    //DefaultNamespace = defaultNamespace;
    //_rootType = type;

    //_mapping = GetKnownMapping(type, defaultNamespace)!;
    //if (_mapping != null)
    //{
    //  _primitiveType = type;
    //  return;
    //}

    //if (Mode == SerializationMode.ReflectionOnly)
    //{
    //  return;
    //}

    //_tempAssembly = s_cache[defaultNamespace, type];
    //if (_tempAssembly == null)
    //{
    //  lock (s_cache)
    //  {
    //    _tempAssembly = s_cache[defaultNamespace, type];
    //    if (_tempAssembly == null)
    //    {
    //      XmlSerializerImplementation? contract = null;
    //      Assembly? assembly = TempAssembly.LoadGeneratedAssembly(type, defaultNamespace, out contract);
    //      if (assembly == null)
    //      {
    //        if (Mode == SerializationMode.PreGenOnly)
    //        {
    //          AssemblyName name = type.Assembly.GetName();
    //          var serializerName = Compiler.GetTempAssemblyName(name, defaultNamespace);
    //          throw new FileLoadException(SR.Format(SR.FailLoadAssemblyUnderPregenMode, serializerName));
    //        }

    //        // need to reflect and generate new serialization assembly
    //        XmlReflectionImporter importer = new XmlReflectionImporter(defaultNamespace);
    //        _mapping = importer.ImportTypeMapping(type, null, defaultNamespace);
    //        _tempAssembly = GenerateTempAssembly(_mapping, type, defaultNamespace)!;
    //      }
    //      else
    //      {
    //        // we found the pre-generated assembly, now make sure that the assembly has the right serializer
    //        // try to avoid the reflection step, need to get ElementName, namespace and the Key form the type
    //        _mapping = XmlReflectionImporter.GetTopLevelMapping(type, defaultNamespace);
    //        _tempAssembly = new TempAssembly(new XmlMapping[] { _mapping }, assembly, contract);
    //      }
    //    }
    //    s_cache.Add(defaultNamespace, type, _tempAssembly);
    //  }
    //}

    //_mapping ??= XmlReflectionImporter.GetTopLevelMapping(type, defaultNamespace);
  }

  public XmlModelSerializer(Type type, XmlAttributeOverrides? overrides, Type[]? extraTypes, XmlRootAttribute? root, string? defaultNamespace, string? location)
  {
    //ArgumentNullException.ThrowIfNull(type);

    //DefaultNamespace = defaultNamespace;
    //_rootType = type;
    //_mapping = GenerateXmlTypeMapping(type, overrides, extraTypes, root, defaultNamespace);
    //if (Mode != SerializationMode.ReflectionOnly)
    //{
    //  _tempAssembly = GenerateTempAssembly(_mapping, type, defaultNamespace, location);
    //}
  }

  public bool CanDeserialize(XmlReader xmlReader)
  {
    throw new NotImplementedException();
  }

  protected XmlSerializationReader CreateReader()
  {
    throw new NotImplementedException();
  }

  protected XmlSerializationWriter CreateWriter()
  {
    throw new NotImplementedException();
  }

  protected object Deserialize(System.Xml.Serialization.XmlSerializationReader reader)
  {
    throw new NotImplementedException();
  }

  protected void Serialize(object? o, System.Xml.Serialization.XmlSerializationWriter writer)
  {
    throw new NotImplementedException();
  }

  public void Serialize(TextWriter textWriter, object? o)
  {
    Serialize(textWriter, o, null);
  }

  public void Serialize(TextWriter textWriter, object? o, XmlSerializerNamespaces? namespaces)
  {
    XmlWriter xmlWriter = XmlWriter.Create(textWriter, s_writerSettings);
    Serialize(xmlWriter, o, namespaces);
  }

  public void Serialize(Stream stream, object? o)
  {
    Serialize(stream, o, null);
  }

  public void Serialize(Stream stream, object? o, XmlSerializerNamespaces? namespaces)
  {
    XmlWriter xmlWriter = XmlWriter.Create(stream, s_writerSettings);
    Serialize(xmlWriter, o, namespaces);
  }

  public void Serialize(XmlWriter xmlWriter, object? o)
  {
    Serialize(xmlWriter, o, null);
  }

  public void Serialize(XmlWriter xmlWriter, object? o, XmlSerializerNamespaces? namespaces)
  {
    Serialize(xmlWriter, o, namespaces, null);
  }

  public void Serialize(XmlWriter xmlWriter, object? o, XmlSerializerNamespaces? namespaces, string? encodingStyle)
  {
    Serialize(xmlWriter, o, namespaces, encodingStyle, null);
  }

  public void Serialize(XmlWriter xmlWriter, object? o, XmlSerializerNamespaces? namespaces, string? encodingStyle, string? id)
  {
    try
    {
      if (_primitiveType != null)
      {
        if (encodingStyle != null && encodingStyle.Length > 0)
        {
          throw new InvalidOperationException(SR.Format(SR.XmlInvalidEncodingNotEncoded1, encodingStyle));
        }
        SerializePrimitive(xmlWriter, o, namespaces);
      }
      else if (ShouldUseReflectionBasedSerialization(_mapping) || _isReflectionBasedSerializer)
      {
        SerializeUsingReflection(xmlWriter, o, namespaces, encodingStyle, id);
      }
      else if (_tempAssembly == null || _typedSerializer)
      {
        XmlSerializationWriter writer = CreateWriter();
        writer.Init(xmlWriter, namespaces == null || namespaces.Count == 0 ? DefaultNamespaces : namespaces, encodingStyle, id);
        Serialize(o, writer);
      }
      else
      {
        _tempAssembly.InvokeWriter(_mapping, xmlWriter, o, namespaces == null || namespaces.Count == 0 ? DefaultNamespaces : namespaces, encodingStyle, id);
      }
    }
    catch (Exception? e)
    {
      if (e is TargetInvocationException)
        e = e.InnerException;
      throw new InvalidOperationException(SR.XmlGenError, e);
    }
    xmlWriter.Flush();
  }

  [RequiresUnreferencedCode("calls GetMapping")]
  private void SerializeUsingReflection(XmlWriter xmlWriter, object? o, XmlSerializerNamespaces? namespaces, string? encodingStyle, string? id)
  {
    XmlMapping mapping = GetMapping();
    var writer = new ReflectionXmlSerializationWriter(mapping, xmlWriter, namespaces == null || namespaces.Count == 0 ? DefaultNamespaces : namespaces, encodingStyle, id);
    writer.WriteObject(o);
  }


  /// <summary>
  /// Serializes the specified model into XML text.
  /// </summary>
  /// <param name="value">The model instance to serialize.</param>
  /// <returns>The serialized XML string.</returns>
  public string SerializeToString(object value)
  {
    using var sw = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
    Serialize(value, sw);
    return sw.ToString();
  }

  /// <summary>
  /// Serializes the specified model to a text writer.
  /// </summary>
  /// <param name="value">The model instance to serialize.</param>
  /// <param name="textWriter">The destination text writer.</param>
  public void Serialize(object value, TextWriter textWriter)
  {
    if (value == null) throw new ArgumentNullException(nameof(value));
    if (textWriter == null) throw new ArgumentNullException(nameof(textWriter));

    var settings = new XmlWriterSettings
    {
      Indent = true,
      OmitXmlDeclaration = false,
      Encoding = textWriter.Encoding
    };

    using var xmlWriter = System.Xml.XmlWriter.Create(textWriter, settings);
    var writer = new XmlSerializationWriter(xmlWriter);
    writer.Write(value);
    xmlWriter.Flush();
  }

  /// <summary>
  /// Serializes the specified model to a stream.
  /// </summary>
  /// <param name="value">The model instance to serialize.</param>
  /// <param name="stream">The destination stream.</param>
  public void Serialize(object value, Stream stream)
  {
    if (stream == null) throw new ArgumentNullException(nameof(stream));
    using var tw = new StreamWriter(stream, System.Text.Encoding.UTF8, bufferSize: 1024, leaveOpen: true);
    Serialize(value, tw);
    tw.Flush();
  }

  /// <summary>
  /// Deserializes the model from XML text.
  /// </summary>
  /// <param name="xml">The XML text to deserialize.</param>
  /// <returns>The deserialized model instance.</returns>
  public object Deserialize(string xml)
  {
    if (string.IsNullOrWhiteSpace(xml)) throw new ArgumentException("XML cannot be null or whitespace.", nameof(xml));
    using var sr = new StringReader(xml);
    return Deserialize(sr);
  }

  /// <summary>
  /// Deserializes the model from a text reader.
  /// </summary>
  /// <param name="textReader">The reader that provides XML content.</param>
  /// <returns>The deserialized model instance.</returns>
  public object Deserialize(TextReader textReader)
  {
    if (textReader == null) throw new ArgumentNullException(nameof(textReader));
    using var xmlReader = System.Xml.XmlReader.Create(textReader, new XmlReaderSettings { IgnoreComments = true, IgnoreWhitespace = true });
    var reader = new XmlSerializationReader(xmlReader);
    return reader.Read(typeof(object));
  }

  /// <summary>
  /// Deserializes the model from a stream.
  /// </summary>
  /// <param name="stream">The stream that provides XML content.</param>
  /// <returns>The deserialized model instance.</returns>
  public object Deserialize(Stream stream)
  {
    if (stream == null) throw new ArgumentNullException(nameof(stream));
    using var sr = new StreamReader(stream, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
    return Deserialize(sr);
  }
}
