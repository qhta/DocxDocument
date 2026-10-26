using Qhta.OpenXmlTools;

namespace DocumentModel.DocumentProperties;
/// <summary>
///   Custom-defined document property.
/// </summary>
[OpenXmlType(typeof(DXCP.CustomDocumentProperty))]
[DataContract]
[XmlRoot("CustomProperty", Namespace = "DocumentModel")]
[JsonConverter(typeof(DocumentPropertyJsonConverter<CustomProperty>))]
[ChildOf(typeof(CustomProperties))]
public sealed partial class CustomProperty : DocumentProperty
{

  /// <summary>
  /// Default constructor needed for serialization.
  /// </summary>
  public CustomProperty() : base()
  {
    OpenXmlCustomProperty = new DXCP.CustomDocumentProperty();
  }

  private DXCP.CustomDocumentProperty? OpenXmlCustomProperty
  {
    get => GetBackstageObject(true,"OpenXmlCustomProperty") as DXCP.CustomDocumentProperty;
    set => SetBackstageObject(value, "OpenXmlCustomProperty");
  }

  /// <summary>
  /// Initialization constructor.
  /// </summary>
  /// <param name = "propertiesCollection">Collection that contains this property</param>
  public CustomProperty(CustomProperties propertiesCollection) : this()
  {
    SetCollection(propertiesCollection);
    OpenXmlCustomProperty = new DXCP.CustomDocumentProperty();
  }

  /// <summary>
  /// Initialization constructor.
  /// </summary>
  /// <param name = "propertiesCollection">Collection that contains this property</param>
  /// <param name = "openXmlOpenXmlCustomProperty">Element from the Open XML SDK representing a custom document property.</param>
  public CustomProperty(CustomProperties propertiesCollection, DXCP.CustomDocumentProperty openXmlOpenXmlCustomProperty) : this()
  {
    SetCollection(propertiesCollection);
    OpenXmlCustomProperty = openXmlOpenXmlCustomProperty;
    LoadData(openXmlOpenXmlCustomProperty, "Create");
  }

  /// <summary>
  /// Creates and initializes an open custom document property based on the current state of the object.
  /// </summary>
  /// <remarks>If the custom document property has already been created, this method returns the existing
  /// instance. Otherwise, it creates a new property and initializes it with the current values.</remarks>
  /// <returns>A <see cref = "DXCP.CustomDocumentProperty"/> instance representing the open custom document property with values set
  /// from the current object.</returns>
  public DXCP.CustomDocumentProperty CreateOpenCustomDocumentProperty()
  {
    OpenXmlCustomProperty ??= new DXCP.CustomDocumentProperty();
    UpdateData(OpenXmlCustomProperty, "Create");
    return OpenXmlCustomProperty!;
  }

  /// <summary>
  ///   Property identifier. Should be unique within the document properties.
  ///   In OpenXml property identifiers start from 2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXCP.CustomDocumentProperty.PropertyId))]
  public override int? PropertyId
  {
    get => base.PropertyId;
    set => base.PropertyId = value;
  }

  /// <summary>
  ///   Property identifier. Should be unique within the document properties.
  ///   In OpenXml property identifiers start from 2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXCP.CustomDocumentProperty.Name))]
  public override string? Name
  {
    get => base.Name;
    set => base.Name = value;
  }

  /// <summary>
  /// Format identifier (FormatId) for the custom document property in OpenXml.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("FormatId")]
  public Guid? FormatId
  {
    get => GetProperty(ref _FormatId);
    // ReSharper disable once ValueParameterNotUsed
    set { /* this setter is intentionally left blank */}
  }

  private Guid? _FormatId = new Guid("D5CDD505-2E9C-101B-9397-08002B2CF9AE");

  /// <summary>
  /// Link target for the custom document property in OpenXml.
  /// </summary>
  /// <remarks>
  /// <para>
  /// The <b>LinkTarget</b> property specifies the target of a link if the custom property is a linked property.
  /// This is typically a reference to an external file, object, or location that the property is associated with.
  /// </para>
  /// <para>
  /// If the custom property is not a link, this property is usually <c>null</c> or empty.
  /// </para>
  /// <para>
  /// For more information, see:
  /// <see href="https://learn.microsoft.com/en-us/dotnet/api/documentformat.openxml.customproperties.customdocumentproperty.linktarget"/>
  /// </para>
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXCP.CustomDocumentProperty.LinkTarget))]
  public override string? LinkTarget
  {
    get => base.LinkTarget;
    set => base.LinkTarget = value;
  }

  /// <summary>
  ///   Value of the property
  /// </summary>
  [NotMapped]
  public override object? Value
  {
    get
    {
      if (base.Value != null)
        return base.Value;

      if (OpenXmlCustomProperty != null)
        return GetAttachedPropertyValue();

      return null;
    }
    set
    {
      base.Value = value;
      base.ValueType = value?.GetType();
      if (OpenXmlCustomProperty != null)
        SetAttachedPropertyValue(value);
    }
  }

  /// <summary>
  /// Sets the value of the built-in property using the provided string value.
  /// The method converts the string value to the appropriate type based on the PropertyInfo and sets it on the BaseObject.
  /// If the conversion or setting of the value fails, an InvalidOperationException is thrown with details about the failure.
  /// </summary>
  /// <param name="value">The string value to set for the built-in property.</param>
  /// <exception cref="InvalidOperationException">Thrown when the conversion or setting of the value fails.</exception>
  internal void SetAttachedPropertyValue(object? value)
  {
    if (OpenXmlCustomProperty != null)
    {
      ContentProperties.RegisterOpenXmlConversion();
      var valElement = VariantConverter.CreateOpenXmlElement(value);
      var openXmlElement = OpenXmlCustomProperty.FirstChild;
      if (openXmlElement != null)
        openXmlElement.Remove();
      OpenXmlCustomProperty.Append(valElement);

    }
  }

  /// <summary>
  /// Gets the value of the built-in property as a string by retrieving the value from the BaseObject using the PropertyInfo and converting it to a string representation.
  /// </summary>
  /// <returns>The string representation of the built-in property's value.</returns>
  /// <exception cref="InvalidOperationException">Thrown when the conversion or retrieval of the value fails.</exception>
  internal object? GetAttachedPropertyValue()
  {
    if (OpenXmlCustomProperty != null)
    {
      try
      {
        var openXmlElement = (OpenXmlCustomProperty)?.FirstChild;
        if (openXmlElement != null)
        {
          var vtVariant = VariantConverter.CreateVariant(openXmlElement);
          var value = vtVariant.Value;
          base.ValueType = value?.GetType();
          return value;
        }
        return null;
      }
      catch (Exception e)
      {
        throw new InvalidOperationException($"Failed to get the value of the custom property '{Name}'.",
          e);
      }
    }
    return null;
  }

  /// <summary>
  /// Value of the custom document property.
  /// </summary>
  [DataMember]
  [OpenXmlUpdateData(nameof(UpdateValueInOpenXml))]
  [OpenXmlLoadData(nameof(LoadValueFromOpenXml))]
  public Variant? VariantValue
  {
    get
    {
      var value = new Variant(base.Value);
      var openXmlElement = (GetBackstageObject(false,"VariantValue") as DXCP.CustomDocumentProperty)?.FirstChild;
      if (openXmlElement != null)
      {
        var vtVariant = openXmlElement.AsVTVariant();
        if (vtVariant != null)
          value = VariantConverter.CreateVariant(vtVariant!);
      }
      return value;
    }

    set
    {
      var _Value = new Variant(base.Value);
      if (value != _Value)
      {
        base.Value = value;
        base.ValueType = value?.GetType();
        if (GetBackstageObject(false,"VariantValue") is DXCP.CustomDocumentProperty openXmlElement)
        {
          openXmlElement.RemoveAllChildren();
          if (value != null)
            openXmlElement.AppendChild(value.AsVTVariant());
        }

        NotifyPropertyChanged(nameof(Value));
      }
    }
  }

  /// <summary>
  /// Needed to set the value in OpenXml element.
  /// </summary>
  /// <param name = "openXmlElement">OpenXml element to set the value in.</param>
  public void UpdateValueInOpenXml(DX.OpenXmlElement openXmlElement)
  {
    openXmlElement.RemoveAllChildren();
    if (Value != null)
      openXmlElement.AppendChild(Value.AsVTVariant());
    else if (ExpectedType != DocumentPropertyType.Unknown)
    {
      openXmlElement.AppendChild(new DXVT.VTVector() { BaseType = _documentPropertyTypeToVectorBaseValues[ExpectedType] });
    }
  }

  /// <summary>
  /// Needed to get the value in OpenXml element.
  /// </summary>
  /// <param name = "openXmlElement">OpenXml element to set the value in.</param>
  public object? LoadValueFromOpenXml(DX.OpenXmlElement openXmlElement)
  {
    var firstChild = openXmlElement.FirstChild;
    if (firstChild != null)
    {
      if (firstChild is DXVT.VTVector vtVector && vtVector.BaseType?.Value != null)
      {
        return ExpectedType = _documentPropertyTypeToVectorBaseValues.GetValue1(vtVector.BaseType.Value!);
      }
      else
      {
        var value = VariantConverter.GetValue(firstChild);
        base.Value = value;
        base.ValueType = value?.GetType();
        SetBackstageObject(openXmlElement.Parent, "LoadValueFromOpenXml");
        return value;
      }
    }
    return null;
  }

  private static BiDiDictionary<DocumentPropertyType, DXVT.VectorBaseValues> _documentPropertyTypeToVectorBaseValues
  = new BiDiDictionary<DocumentPropertyType, DXVT.VectorBaseValues>
  {
    { DocumentPropertyType.String, DXVT.VectorBaseValues.Lpwstr },
    { DocumentPropertyType.Integer, DXVT.VectorBaseValues.FourBytesSignedInteger },
    { DocumentPropertyType.Boolean, DXVT.VectorBaseValues.Bool },
    { DocumentPropertyType.DateTime, DXVT.VectorBaseValues.Filetime },
    { DocumentPropertyType.Float, DXVT.VectorBaseValues.FourBytesReal }
  };
}