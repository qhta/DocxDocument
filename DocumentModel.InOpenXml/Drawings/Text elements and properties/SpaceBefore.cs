namespace DocumentModel.Drawings;
/// <summary>
///   Represents the space before a paragraph, allowing specification as a percentage or in points.
/// </summary>
[OpenXmlType(typeof(DXD.SpaceBefore))]
[DataContract]
[XmlRoot("SpaceBefore", Namespace = "DocumentModel.Drawings")]
public partial class SpaceBefore : ModelElement<DXD.SpaceBefore>
{
 /// <summary>
 ///   Space before the paragraph specified as a percentage.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.SpaceBefore.SpacingPercent))]
 public Int32? SpacingPercent
 {
   get => GetProperty(ref _SpacingPercent, GetBackstageElement()?.SpacingPercent);
   set => UpdateField(ref _SpacingPercent, value);
 }
 private Int32? _SpacingPercent;

 /// <summary>
 ///   Space before the paragraph specified in points.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.SpaceBefore.SpacingPoints))]
 public Int32? SpacingPoints
 {
   get => GetProperty(ref _SpacingPoints, GetBackstageElement()?.SpacingPoints);
   set => UpdateField(ref _SpacingPoints, value);
 }
 private Int32? _SpacingPoints;
}