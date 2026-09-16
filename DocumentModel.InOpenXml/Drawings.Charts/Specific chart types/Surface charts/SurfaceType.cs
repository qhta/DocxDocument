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
    get => GetElement(ref _Thickness, GetBackstageObject(), typeof(DXDC.Thickness));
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
    get => GetElement(ref _ShapeProperties, GetBackstageObject(), typeof(DXDC.ShapeProperties));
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
    get => GetElement(ref _PictureOptions, GetBackstageObject(), typeof(DXDC.PictureOptions));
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
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXDC.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
