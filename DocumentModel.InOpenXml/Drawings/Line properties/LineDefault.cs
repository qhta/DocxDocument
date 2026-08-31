namespace DocumentModel.Drawings;

/// <summary>
///   Represents default line properties, including shape, body, list, and style settings.
/// </summary>
[OpenXmlType(typeof(DXD.LineDefault))]
[DataContract]
[XmlRoot("LineDefault", Namespace = "DocumentModel.Drawings")]
public partial class LineDefault: ModelElement<DXD.LineDefault>, IExtendableElement
{
  /// <summary>
  ///   Default shape properties for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties ??= (ShapeProperties?)GetProperty<ShapeProperties?>(GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Default body properties for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => _BodyProperties ??= (BodyProperties?)GetProperty<BodyProperties?>(GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Default list style for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ListStyle))]
  public ListStyle? ListStyle
  {
    get => _ListStyle ??= (ListStyle?)GetProperty<ListStyle?>(GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;

  /// <summary>
  ///   Default shape style for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => _ShapeStyle ??= (ShapeStyle?)GetProperty<ShapeStyle?>(GetBackstageElement()?.ShapeStyle);
    set => UpdateField(ref _ShapeStyle, value, nameof(ShapeStyle));
  }

  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// List of extensions for additional line default properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineDefault.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}