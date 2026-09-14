namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the relative height settings for a drawing element in a Wordprocessing document.
/// This class provides configuration for vertical size adjustment, including the reference point and percentage height relative to another element.
/// </summary>
[OpenXmlType(typeof(DXO10WD.RelativeHeight))]
[DataContract]
[XmlRoot("RelativeHeight", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Anchor))]
public partial class RelativeHeight : ModelElement<DXO10WD.RelativeHeight>
{
 /// <summary>
 /// The reference point used to determine the relative vertical sizing, such as margin, page, or paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WD.RelativeHeight.RelativeFrom))]
 public RelativeVerticalSize? RelativeFrom
 {
   get => GetProperty(ref _RelativeFrom, GetBackstageObject()?.RelativeFrom);
   set => SetProperty(ref _RelativeFrom, value);
 }
 private RelativeVerticalSize? _RelativeFrom;

  /// <summary>
  /// The percentage value specifying the height of the drawing element relative to the reference point.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WD.PercentageHeight))]
 public string? PercentageHeight
 {
   get => GetElement<string?, DXO10WD.PercentageHeight>(ref _PercentageHeight, GetBackstageObject());
   set => SetProperty(ref _PercentageHeight, value);
 }
 private string? _PercentageHeight;
}