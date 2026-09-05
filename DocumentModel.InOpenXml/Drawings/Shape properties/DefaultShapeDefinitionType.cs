namespace DocumentModel.Drawings;

/// <summary>
///   Represents the default shape definition, including visual properties, body properties, list style, and shape style.
/// </summary>
[OpenXmlType(typeof(DXD.DefaultShapeDefinitionType))]
[DataContract]
[XmlRoot("DefaultShapeDefinitionType", Namespace = "DocumentModel.Drawings")]
public partial class DefaultShapeDefinitionType: ModelElement<DXD.DefaultShapeDefinitionType>, IExtendableElement
{
  /// <summary>
  ///   Visual properties for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Body properties for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   List style for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;

  /// <summary>
  ///   Shape style for the default shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageElement()?.ShapeStyle);
    set => UpdateField(ref _ShapeStyle, value, nameof(ShapeStyle));
  }

  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DefaultShapeDefinitionType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}