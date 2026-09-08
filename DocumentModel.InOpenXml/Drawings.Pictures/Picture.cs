namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Picture.
/// </summary>
[OpenXmlType(typeof(DXDP.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("Picture", Namespace = "DocumentModel.Drawings.Pictures")]
public partial class Picture : ModelElement<DXDP.NonVisualDrawingProperties>
{
 /// <summary>
 ///   Non-Visual Picture Properties.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDP.NonVisualPictureProperties))]
 public NonVisualPictureProperties? NonVisualPictureProperties { get => _NonVisualPictureProperties; set => UpdateField(ref _NonVisualPictureProperties, value); }
 private NonVisualPictureProperties? _NonVisualPictureProperties;

 /// <summary>
 ///   Picture Fill.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDP.BlipFill))]
 public BlipFill? BlipFill { get => _BlipFill; set => UpdateField(ref _BlipFill, value); }
 private BlipFill? _BlipFill;

 /// <summary>
 ///   Shape Properties.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDP.ShapeProperties))]
 public ShapeProperties? ShapeProperties { get => _ShapeProperties; set => UpdateField(ref _ShapeProperties, value); }
 private ShapeProperties? _ShapeProperties;

 /// <summary>
 ///   ShapeStyle.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ShapeStyle))]
 public ShapeStyle? ShapeStyle { get => _ShapeStyle; set => UpdateField(ref _ShapeStyle, value); }
 private ShapeStyle? _ShapeStyle;

 /// <summary>
 ///   OfficeArtExtensionList.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
 public OfficeArtExtensionList? OfficeArtExtensionList { get => _OfficeArtExtensionList; set => UpdateField(ref _OfficeArtExtensionList, value); }
 private OfficeArtExtensionList? _OfficeArtExtensionList;
}