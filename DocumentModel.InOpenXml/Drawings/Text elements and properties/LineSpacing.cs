namespace DocumentModel.Drawings;
/// <summary>
///   Represents line spacing settings for text, allowing specification as a percentage or in points.
/// </summary>
[OpenXmlType(typeof(DXD.LineSpacing))]
[DataContract]
[XmlRoot("LineSpacing", Namespace = "DocumentModel.Drawings")]
public partial class LineSpacing : ModelElement<DXD.LineSpacing>
{
 /// <summary>
 ///   Distance spacing value specified as a percentage.
 /// </summary>
 public Int32? SpacingPercent { get => _SpacingPercent; set => UpdateField(ref _SpacingPercent, value, nameof(SpacingPercent)); }
 private Int32? _SpacingPercent;

 /// <summary>
 ///   Distance spacing value specified in points.
 /// </summary>
 public Int32? SpacingPoints { get => _SpacingPoints; set => UpdateField(ref _SpacingPoints, value, nameof(SpacingPoints)); }
 private Int32? _SpacingPoints;
}