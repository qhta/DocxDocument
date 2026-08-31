namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the Accent function. 
///   If AccentChar is omitted, the default accent character is U+0302 (COMBINING CIRCUMFLEX ACCENT). 
/// </summary>
[OpenXmlType(typeof(DXM.AccentProperties))]
[DataContract]
[XmlRoot("AccentProperties", Namespace = "DocumentModel.Math")]
public partial class AccentProperties : ModelElement<DXM.AccentProperties>
{
  /// <summary>
  ///   Specifies visible accent character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.AccentProperties.AccentChar))]
  public string? AccentChar
  {
    get => _AccentChar ??= (string?)GetProperty<string?>(GetBackstageElement()?.AccentChar);
    set => UpdateField(ref _AccentChar, value, nameof(AccentChar));
  }
  private string? _AccentChar;

  /// <summary>
  ///   Specifies formatting of accent character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.AccentProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }
  private ControlProperties? _ControlProperties;
}