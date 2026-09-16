namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Picture.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Pictures.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.Pictures.NonVisualPictureProperties</description></item>
/// <item><description>DocumentModel.Drawings.Pictures.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Pictures.ShapeStyle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDP.Picture))]
[DataContract]
[XmlRoot("Picture", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMWD.GroupShape))]
[ChildOf(typeof(DMWD.WordprocessingCanvas))]
[ChildOf(typeof(DMWD.WordprocessingGroup))]
[ChildOf(typeof(DMWD.WordprocessingGroupType<>))]
public partial class Picture : ModelElement<DXDP.Picture>, IChildItem<GraphicData>
{

  /// <summary>
  ///   Non-Visual Picture Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.NonVisualPictureProperties))]
  public NonVisualPictureProperties? NonVisualPictureProperties
  {
    get => GetElement(ref _NonVisualPictureProperties, GetBackstageObject(), typeof(DXDP.NonVisualPictureProperties));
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
    get => GetElement(ref _BlipFill, GetBackstageObject(), typeof(DXDP.BlipFill));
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
    get => GetElement(ref _ShapeProperties, GetBackstageObject(), typeof(DXDP.ShapeProperties));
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
    get => GetElement(ref _ShapeStyle, GetBackstageObject(), typeof(DXD.ShapeStyle));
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
    get => GetElement(ref _OfficeArtExtensionList, GetBackstageObject(), typeof(DXOD.OfficeArtExtensionList));
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
