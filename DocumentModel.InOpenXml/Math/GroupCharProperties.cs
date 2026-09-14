namespace DocumentModel.Math;

/// <summary>
///   Group-Character Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.GroupCharProperties))]
[DataContract]
[XmlRoot("GroupCharProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(GroupChar))]
public partial class GroupCharProperties: ModelElement<DXM.GroupCharProperties>
{
  /// <summary>
  ///   Group Character (Grouping Character).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.AccentChar))]
  public string? AccentChar
  {
    get => GetProperty(ref _AccentChar, GetBackstageObject()?.AccentChar);
    set => SetProperty(ref _AccentChar, value);
  }
  private string? _AccentChar;

  /// <summary>
  ///   Position (Group Character).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.Position))]
  public VerticalJustification? Position
  {
    get => GetProperty<VerticalJustification>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private VerticalJustification? _Position;

  /// <summary>
  ///   Vertical Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.VerticalJustification))]
  public VerticalJustification? VerticalJustification
  {
    get => GetProperty<VerticalJustification>(ref _VerticalJustification, GetBackstageObject()?.VerticalJustification);
    set => SetProperty(ref _VerticalJustification, value);
  }
  private VerticalJustification? _VerticalJustification;

  /// <summary>
  ///   Specifies formatting of group-char object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
