namespace DocumentModel.Drawings;

/// <summary>
///   Represents default shape properties, including shape, body, list, and style settings.
/// </summary>
[OpenXmlType(typeof(DXD.ShapeDefault))]
[DataContract]
[XmlRoot("ShapeDefault", Namespace = "DocumentModel.Drawings")]
public partial class ShapeDefault: ModelElement<DXD.ShapeDefault>, IExtendableElement
{
  /// <summary>
  ///   Default shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeDefault.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties ??= (ShapeProperties?)GetProperty<ShapeProperties?>(GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Default body properties for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeDefault.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => _BodyProperties ??= (BodyProperties?)GetProperty<BodyProperties?>(GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Default list style for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeDefault.ListStyle))]
  public ListStyle? ListStyle
  {
    get => _ListStyle ??= (ListStyle?)GetProperty<ListStyle?>(GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;

  /// <summary>
  ///   Default shape style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeDefault.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => _ShapeStyle ??= (ShapeStyle?)GetProperty<ShapeStyle?>(GetBackstageElement()?.ShapeStyle);
    set => UpdateField(ref _ShapeStyle, value, nameof(ShapeStyle));
  }

  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeDefault.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}