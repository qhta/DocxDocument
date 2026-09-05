namespace DocumentModel.Math;

/// <summary>
///   Group-Character Properties.
/// </summary>
[OpenXmlType(typeof(DXM.GroupCharProperties))]
[DataContract]
[XmlRoot("GroupCharProperties", Namespace = "DocumentModel.Math")]
public partial class GroupCharProperties: ModelElement<DXM.GroupCharProperties>
{
  /// <summary>
  ///   Group Character (Grouping Character).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.AccentChar))]
  public string? AccentChar
  {
    get => GetStringProperty(ref _AccentChar, GetBackstageElement()?.AccentChar);
    set => UpdateStringField(ref _AccentChar, value);
  }

  private string? _AccentChar;

  /// <summary>
  ///   Position (Group Character).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.Position))]
  public VerticalJustification? Position
  {
    get => GetValueProperty<VerticalJustification>(ref _Position, GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value);
  }

  private VerticalJustification? _Position;

  /// <summary>
  ///   Vertical Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.VerticalJustification))]
  public VerticalJustification? VerticalJustification
  {
    get => GetValueProperty<VerticalJustification>(ref _VerticalJustification, GetBackstageElement()?.VerticalJustification);
    set => UpdateField(ref _VerticalJustification, value);
  }

  private VerticalJustification? _VerticalJustification;

  /// <summary>
  ///   Specifies formatting of group-char object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupCharProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value);
  }

  private ControlProperties? _ControlProperties;
}