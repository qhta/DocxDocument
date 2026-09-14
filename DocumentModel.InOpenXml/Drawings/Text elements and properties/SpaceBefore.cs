namespace DocumentModel.Drawings;
/// <summary>
///   Represents the space before a paragraph, allowing specification as a percentage or in points.
/// </summary>
[OpenXmlType(typeof(DXD.SpaceBefore))]
[DataContract]
[XmlRoot("SpaceBefore", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ParagraphProperties))]
public partial class SpaceBefore : ModelElement<DXD.SpaceBefore>
{
 /// <summary>
 ///   Space before the paragraph specified as a percentage.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.SpaceBefore.SpacingPercent))]
 public Int32? SpacingPercent
 {
   get => GetProperty(ref _SpacingPercent, GetBackstageObject()?.SpacingPercent);
   set => SetProperty(ref _SpacingPercent, value);
 }
 private Int32? _SpacingPercent;

 /// <summary>
 ///   Space before the paragraph specified in points.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.SpaceBefore.SpacingPoints))]
 public Int32? SpacingPoints
 {
   get => GetProperty(ref _SpacingPoints, GetBackstageObject()?.SpacingPoints);
   set => SetProperty(ref _SpacingPoints, value);
 }
 private Int32? _SpacingPoints;
}