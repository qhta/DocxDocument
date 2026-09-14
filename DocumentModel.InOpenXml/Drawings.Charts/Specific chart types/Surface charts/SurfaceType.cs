namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the surface type for a chart, including thickness, shape properties, picture options, and extensibility.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SurfaceType))]
[DataContract]
[XmlRoot("SurfaceType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SurfaceType: ModelElement<DXDC.SurfaceType>
{
  /// <summary>
  ///   Thickness of the surface.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Thickness))]
  public Byte? Thickness
  {
    get => GetElement<Byte?, DXDC.Thickness>(ref _Thickness, GetBackstageObject());
    set => SetProperty(ref _Thickness, value);
  }
  private Byte? _Thickness;

  /// <summary>
  ///   Shape properties for the surface.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties, DXDC.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Picture options for the surface.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetElement<PictureOptions, DXDC.PictureOptions>(ref _PictureOptions, GetBackstageObject());
    set => SetProperty(ref _PictureOptions, value);
  }
  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Extension list for additional surface properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
