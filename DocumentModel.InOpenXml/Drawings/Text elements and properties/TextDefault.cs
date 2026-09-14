namespace DocumentModel.Drawings;

/// <summary>
///   Represents default text properties for a shape, including shape, body, list, and style settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ShapeStyle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.TextDefault))]
[DataContract]
[XmlRoot("TextDefault", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ObjectDefaults))]
public partial class TextDefault: ModelElement<DXD.TextDefault>
{
  /// <summary>
  ///   Default shape properties for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Default body properties for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Default list style for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  ///   Default shape style for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageObject()?.ShapeStyle);
    set => SetProperty(ref _ShapeStyle, value);
  }
  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extension properties for the text default, used for extensibility scenarios.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
