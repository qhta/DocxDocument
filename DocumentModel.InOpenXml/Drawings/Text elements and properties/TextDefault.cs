namespace DocumentModel.Drawings;

/// <summary>
///   Represents default text properties for a shape, including shape, body, list, and style settings.
/// </summary>
[OpenXmlType(typeof(DXD.TextDefault))]
[DataContract]
[XmlRoot("TextDefault", Namespace = "DocumentModel.Drawings")]
public partial class TextDefault: ModelElement<DXD.TextDefault>, IExtendableElement
{
  /// <summary>
  ///   Default shape properties for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties ??= (ShapeProperties?)GetProperty<ShapeProperties?>(GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Default body properties for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => _BodyProperties ??= (BodyProperties?)GetProperty<BodyProperties?>(GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Default list style for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ListStyle))]
  public ListStyle? ListStyle
  {
    get => _ListStyle ??= (ListStyle?)GetProperty<ListStyle?>(GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;

  /// <summary>
  ///   Default shape style for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => _ShapeStyle ??= (ShapeStyle?)GetProperty<ShapeStyle?>(GetBackstageElement()?.ShapeStyle);
    set => UpdateField(ref _ShapeStyle, value, nameof(ShapeStyle));
  }

  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extension properties for the text default, used for extensibility scenarios.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextDefault.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}