namespace DocumentModel.Drawings;
/// <summary>
///   Represents line spacing settings for text, allowing specification as a percentage or in points.
/// </summary>
[OpenXmlType(typeof(DXD.LineSpacing))]
[DataContract]
[XmlRoot("LineSpacing", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ParagraphProperties))]
public partial class LineSpacing : ModelElement<DXD.LineSpacing>
{
 /// <summary>
 ///   Distance spacing value specified as a percentage.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.LineSpacing.SpacingPercent))]
 public Int32? SpacingPercent
 {
   get => GetProperty(ref _SpacingPercent, GetBackstageObject()?.SpacingPercent);
   set => SetProperty(ref _SpacingPercent, value);
 }
 private Int32? _SpacingPercent;

 /// <summary>
 ///   Distance spacing value specified in points.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.LineSpacing.SpacingPoints))]
 public Int32? SpacingPoints
 {
   get => GetProperty(ref _SpacingPoints, GetBackstageObject()?.SpacingPoints);
   set => SetProperty(ref _SpacingPoints, value);
 }
 private Int32? _SpacingPoints;
}