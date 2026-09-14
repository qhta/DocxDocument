namespace DocumentModel.Drawings;

/// <summary>
///   Represents default line properties, including shape, body, list, and style settings.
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
[OpenXmlType(typeof(DXD.LineDefault))]
[DataContract]
[XmlRoot("LineDefault", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ObjectDefaults))]
public partial class LineDefault: ModelElement<DXD.LineDefault>
{
  /// <summary>
  ///   Default shape properties for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Default body properties for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Default list style for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  ///   Default shape style for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageObject()?.ShapeStyle);
    set => SetProperty(ref _ShapeStyle, value);
  }
  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extensions for additional line default properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
