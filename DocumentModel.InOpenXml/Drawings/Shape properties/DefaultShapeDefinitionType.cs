namespace DocumentModel.Drawings;

/// <summary>
///   Represents the default shape definition, including visual properties, body properties, list style, and shape style.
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
[OpenXmlType(typeof(DXD.DefaultShapeDefinitionType))]
[DataContract]
[XmlRoot("DefaultShapeDefinitionType", Namespace = "DocumentModel.Drawings")]
public partial class DefaultShapeDefinitionType: ModelElement<DXD.DefaultShapeDefinitionType>
{
  /// <summary>
  ///   Visual properties for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Body properties for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   List style for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  ///   Shape style for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageObject()?.ShapeStyle);
    set => SetProperty(ref _ShapeStyle, value);
  }
  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
