namespace DocumentModel.Drawings;

/// <summary>
///   Represents default formatting properties for objects in a theme, including shape, line, and text defaults.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.LineDefault</description></item>
/// <item><description>DocumentModel.Drawings.ShapeDefault</description></item>
/// <item><description>DocumentModel.Drawings.TextDefault</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ObjectDefaults))]
[DataContract]
[XmlRoot("ObjectDefaults", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Theme))]
public partial class ObjectDefaults: ModelElement<DXD.ObjectDefaults>
{
  /// <summary>
  ///   Default formatting properties for shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.ShapeDefault))]
  public ShapeDefault? ShapeDefault
  {
    get => GetProperty<ShapeDefault>(ref _ShapeDefault, GetBackstageObject()?.ShapeDefault);
    set => SetProperty(ref _ShapeDefault, value);
  }
  private ShapeDefault? _ShapeDefault;

  /// <summary>
  ///   Default formatting properties for lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.LineDefault))]
  public LineDefault? LineDefault
  {
    get => GetProperty<LineDefault>(ref _LineDefault, GetBackstageObject()?.LineDefault);
    set => SetProperty(ref _LineDefault, value);
  }
  private LineDefault? _LineDefault;

  /// <summary>
  ///   Default formatting properties for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.TextDefault))]
  public TextDefault? TextDefault
  {
    get => GetProperty<TextDefault>(ref _TextDefault, GetBackstageObject()?.TextDefault);
    set => SetProperty(ref _TextDefault, value);
  }
  private TextDefault? _TextDefault;

  /// <summary>
  /// List of extensions for future extensions of the element type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ObjectDefaults.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
