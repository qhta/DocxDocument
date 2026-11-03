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
  [OpenXmlElement(typeof(DXDP.NonVisualPictureProperties), Order = 0)]
  public NonVisualPictureProperties? NonVisualPictureProperties
  {
    get => GetProperty(ref _NonVisualPictureProperties);
    set
    {
      SetProperty(ref _NonVisualPictureProperties, value);
      if (BackstageObject?.NonVisualPictureProperties==null)
      {
        throw new InvalidOperationException($"BackstageObject's NonVisualPictureProperties is null when attempting to set NonVisualPictureProperties for {this}.");
      }
      else
      {
        if (BackstageObject.NonVisualPictureProperties.NonVisualDrawingProperties== null)
        {
          throw new InvalidOperationException($"BackstageObject's NonVisualPictureProperties.NonVisualDrawingProperties is null when attempting to set NonVisualPictureProperties for {this}.");
        }
      }
    }
  }

  private NonVisualPictureProperties? _NonVisualPictureProperties;

  /// <summary>
  ///   Picture Fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.BlipFill), Order = 1)]
  public BlipFill? BlipFill
  {
    get => GetProperty(ref _BlipFill);
    set => SetProperty(ref _BlipFill, value);
  }
  private BlipFill? _BlipFill;

  /// <summary>
  ///   Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.ShapeProperties), Order = 2)]
  public ShapeProperties? ShapeProperties { get => GetProperty(ref _ShapeProperties); set => SetProperty(ref _ShapeProperties, value); }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   ShapeStyle.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapeStyle))]
  public ShapeStyle? ShapeStyle { get => GetProperty(ref _ShapeStyle); set => SetProperty(ref _ShapeStyle, value); }
  private ShapeStyle? _ShapeStyle;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList { get => GetProperty(ref _OfficeArtExtensionList); set => SetProperty(ref _OfficeArtExtensionList, value); }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}