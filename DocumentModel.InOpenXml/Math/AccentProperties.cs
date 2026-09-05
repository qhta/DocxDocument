namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the Accent function. 
///   If AccentChar is omitted, the default accent character is U+0302 (COMBINING CIRCUMFLEX ACCENT). 
/// </summary>
[OpenXmlType(typeof(DXM.AccentProperties))]
[DataContract]
[XmlRoot("AccentProperties", Namespace = "DocumentModel.Math")]
public partial class AccentProperties : MathElementProperties<DXM.AccentProperties>
{
  /// <summary>
  ///   Specifies visible accent character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.AccentProperties.AccentChar))]
  public string? AccentChar
  {
    get => _AccentChar ??= GetStringProperty(GetBackstageElement()?.AccentChar);
    set => UpdateStringField(ref _AccentChar, value, nameof(AccentChar));
  }
  private string? _AccentChar;

}