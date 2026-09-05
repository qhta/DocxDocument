namespace DocumentModel.Drawings;

/// <summary>
///   Represents default formatting properties for objects in a theme, including shape, line, and text defaults.
/// </summary>
[OpenXmlType(typeof(DXD.ObjectDefaults))]
[DataContract]
[XmlRoot("ObjectDefaults", Namespace = "DocumentModel.Drawings")]
public partial class ObjectDefaults: ModelElement<DXD.ObjectDefaults>, IExtendableElement
{
  /// <summary>
  ///   Default formatting properties for shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.ShapeDefault))]
  public ShapeDefault? ShapeDefault
  {
    get => GetProperty<ShapeDefault>(ref _ShapeDefault, GetBackstageElement()?.ShapeDefault);
    set => UpdateField(ref _ShapeDefault, value, nameof(ShapeDefault));
  }

  private ShapeDefault? _ShapeDefault;

  /// <summary>
  ///   Default formatting properties for lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.LineDefault))]
  public LineDefault? LineDefault
  {
    get => GetProperty<LineDefault>(ref _LineDefault, GetBackstageElement()?.LineDefault);
    set => UpdateField(ref _LineDefault, value, nameof(LineDefault));
  }

  private LineDefault? _LineDefault;

  /// <summary>
  ///   Default formatting properties for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.TextDefault))]
  public TextDefault? TextDefault
  {
    get => GetProperty<TextDefault>(ref _TextDefault, GetBackstageElement()?.TextDefault);
    set => UpdateField(ref _TextDefault, value, nameof(TextDefault));
  }

  private TextDefault? _TextDefault;

  /// <summary>
  /// List of extensions for future extensions of the element type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}