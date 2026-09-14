namespace DocumentModel.Drawings.Charts;

/// <summary>
///   3D back wall formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BackWall))]
[DataContract]
[XmlRoot("BackWall", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Chart))]
public partial class BackWall: ModelElement<DXDC.BackWall>
{
  /// <summary>
  /// The thickness of the back wall.
  /// The value is in percentage of the depth of the chart.
  /// The default value is 100000, which means 100%.
  /// The minimum value is 0, and the maximum value is 300000, which means 300%.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BackWall.Thickness))]
  public Byte? Thickness
  {
    get => GetProperty<Byte>(ref _Thickness, GetBackstageObject()?.Thickness);
    set => SetProperty(ref _Thickness, value);
  }
  private Byte? _Thickness;

  /// <summary>
  /// The shape properties of the back wall.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BackWall.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// The picture options of the back wall.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BackWall.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty<PictureOptions>(ref _PictureOptions, GetBackstageObject()?.PictureOptions);
    set => SetProperty(ref _PictureOptions, value);
  }
  private PictureOptions? _PictureOptions;

  /// <summary>
  /// The extension list of the back wall.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BackWall.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
