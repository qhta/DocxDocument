namespace DocumentModel.Drawings.Charts;

/// <summary>
///   3D floor formatting.
/// </summary>
[OpenXmlType(typeof(DXDC.Floor))]
[DataContract]
[XmlRoot("Floor", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Floor: ModelElement<DXDC.Floor>
{
  /// <summary>
  /// The thickness of the floor.
  /// The value is in percentage of the depth of the chart.
  /// The default value is 100000, which means 100%.
  /// The minimum value is 0, and the maximum value is 300000, which means 300%.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Floor.Thickness))]
  public Byte? Thickness
  {
    get => _Thickness ??= (Byte?)GetProperty<Byte?>(GetBackstageElement()?.Thickness);
    set => UpdateField(ref _Thickness, value, nameof(Thickness));
  }

  private Byte? _Thickness;

  /// <summary>
  /// The shape properties of the floor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Floor.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties ??= (ShapeProperties?)GetProperty<ShapeProperties?>(GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// The picture options of the floor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Floor.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => _PictureOptions ??= (PictureOptions?)GetProperty<PictureOptions?>(GetBackstageElement()?.PictureOptions);
    set => UpdateField(ref _PictureOptions, value, nameof(PictureOptions));
  }

  private PictureOptions? _PictureOptions;

  /// <summary>
  /// The extension list of the floor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Floor.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}