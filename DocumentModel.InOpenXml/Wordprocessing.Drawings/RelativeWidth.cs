namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the relative width settings for a drawing element in a Wordprocessing document.
/// This class provides configuration for horizontal size adjustment, including the reference object and percentage width relative to another element.
/// </summary>
[OpenXmlType(typeof(DXO10WD.RelativeWidth))]
[DataContract]
[XmlRoot("RelativeWidth", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Anchor))]
public partial class RelativeWidth : ModelElement<DXO10WD.RelativeWidth>
{
 /// <summary>
 /// The reference object used to determine the relative horizontal sizing, such as margin, page, or paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WD.RelativeWidth.ObjectId))]
 public RelativeHorizontalSize? ObjectId
 {
   get => GetProperty(ref _ObjectId, GetBackstageObject()?.ObjectId);
   set => SetProperty(ref _ObjectId, value);
 }
 private RelativeHorizontalSize? _ObjectId;

 /// <summary>
 /// The percentage value specifying the width of the drawing element relative to the reference object.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WD.RelativeWidth.PercentageWidth))]
 public string? PercentageWidth
 {
   get => GetProperty(ref _PercentageWidth, GetBackstageObject()?.PercentageWidth);
   set => SetProperty(ref _PercentageWidth, value);
 }
 private string? _PercentageWidth;
}