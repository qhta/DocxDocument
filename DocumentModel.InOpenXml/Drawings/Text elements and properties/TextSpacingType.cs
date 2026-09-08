namespace DocumentModel.Drawings;
/// <summary>
///   Represents text spacing settings, allowing specification of spacing as a percentage or in points.
/// </summary>
[OpenXmlType(typeof(DXD.TextSpacingType))]
[DataContract]
[XmlRoot("TextSpacingType", Namespace = "DocumentModel.Drawings")]
public partial class TextSpacingType : ModelElement<DXD.TextSpacingType>
{
  /// <summary>
  ///   Spacing value specified as a percentage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextSpacingType.SpacingPercent))]
  public Int32? SpacingPercent
  {
    get => GetProperty(ref _SpacingPercent, GetBackstageElement()?.SpacingPercent);
    set => UpdateField(ref _SpacingPercent, value);
  }
  private Int32? _SpacingPercent;

  /// <summary>
  ///   Spacing value specified in points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextSpacingType.SpacingPoints))]
  public Int32? SpacingPoints
  {
    get => GetProperty(ref _SpacingPoints, GetBackstageElement()?.SpacingPoints);
    set => UpdateField(ref _SpacingPoints, value);
  }
  private Int32? _SpacingPoints;
}