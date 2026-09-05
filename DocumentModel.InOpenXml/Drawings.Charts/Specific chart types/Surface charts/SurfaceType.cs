namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the surface type for a chart, including thickness, shape properties, picture options, and extensibility.
/// </summary>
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
    get => GetElement<Byte?, DXDC.Thickness>(ref _Thickness, GetBackstageElement());
    set => UpdateField(ref _Thickness, value, nameof(Thickness));
  }

  private Byte? _Thickness;

  /// <summary>
  ///   Shape properties for the surface.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties, DXDC.ShapeProperties>(ref _ShapeProperties, GetBackstageElement());
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Picture options for the surface.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetElement<PictureOptions, DXDC.PictureOptions>(ref _PictureOptions, GetBackstageElement());
    set => UpdateField(ref _PictureOptions, value, nameof(PictureOptions));
  }

  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Extension list for additional surface properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}