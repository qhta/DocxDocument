namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Non-Visual Picture Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Pictures.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.Pictures.NonVisualPictureDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDP.NonVisualPictureProperties))]
[DataContract]
[XmlRoot("NonVisualPictureProperties", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(Picture))]
public partial class NonVisualPictureProperties : ModelElement<DXDP.NonVisualPictureProperties>
{
  /// <summary>
  ///   Non-Visual Drawing Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetElement<NonVisualDrawingProperties?, DXDP.NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  ///   Non-Visual Picture Drawing Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.NonVisualPictureDrawingProperties))]
  public NonVisualPictureDrawingProperties? NonVisualPictureDrawingProperties
  {
    get => GetElement<NonVisualPictureDrawingProperties?, DXDP.NonVisualPictureDrawingProperties>(ref _NonVisualPictureDrawingProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualPictureDrawingProperties, value);
  }
  private NonVisualPictureDrawingProperties? _NonVisualPictureDrawingProperties;
}
