namespace DocumentModel.Drawings;
/// <summary>
///   Represents the space after a paragraph, allowing specification as a percentage or in points.
/// </summary>
[OpenXmlType(typeof(DXD.SpaceAfter))]
[DataContract]
[XmlRoot("SpaceAfter", Namespace = "DocumentModel.Drawings")]
public partial class SpaceAfter : ModelElement<DXD.SpaceAfter>
{
  /// <summary>
  ///   Space after the paragraph specified as a percentage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.SpaceAfter.SpacingPercent))]
  public Int32? SpacingPercent { get => _SpacingPercent; set => UpdateField(ref _SpacingPercent, value); }
  private Int32? _SpacingPercent;

  /// <summary>
  ///   Space after the paragraph specified in points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.SpaceAfter.SpacingPoints))]
  public Int32? SpacingPoints { get => _SpacingPoints; set => UpdateField(ref _SpacingPoints, value); }
  private Int32? _SpacingPoints;
}