namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Picture.
/// </summary>
[OpenXmlType(typeof(DXDP.Picture))]
[DataContract]
[XmlRoot("Picture", Namespace = "DocumentModel.Drawings.Pictures")]
public partial class Picture : ModelElement<DXDP.Picture>, IChildItem<GraphicData>
{

  /// <summary>
  ///   Non-Visual Picture Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.NonVisualPictureProperties))]
  public NonVisualPictureProperties? NonVisualPictureProperties
  {
    get => GetElement<NonVisualPictureProperties?, DXDP.NonVisualPictureProperties>(ref _NonVisualPictureProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualPictureProperties, value);
  }
  private NonVisualPictureProperties? _NonVisualPictureProperties;

  /// <summary>
  ///   Picture Fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.BlipFill))]
  public BlipFill? BlipFill
  {
    get => GetElement<BlipFill?, DXDP.BlipFill>(ref _BlipFill, GetBackstageObject());
    set { SetProperty(ref _BlipFill, value); }
  }
  private BlipFill? _BlipFill;

  /// <summary>
  ///   Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties?, DXDP.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   ShapeStyle.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetElement<ShapeStyle?, DXD.ShapeStyle>(ref _ShapeStyle, GetBackstageObject());
    set => SetProperty(ref _ShapeStyle, value);
  }
  private ShapeStyle? _ShapeStyle;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}