namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the Accent function. 
///   If AccentChar is omitted, the default accent character is U+0302 (COMBINING CIRCUMFLEX ACCENT). 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.AccentProperties))]
[DataContract]
[XmlRoot("AccentProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Accent))]
public partial class AccentProperties : MathElementProperties<DXM.AccentProperties>
{
  /// <summary>
  ///   Specifies visible accent character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.AccentProperties.AccentChar))]
  public string? AccentChar
  {
    get => GetProperty(ref _AccentChar, GetBackstageObject()?.AccentChar);
    set => SetProperty(ref _AccentChar, value);
  }
  private string? _AccentChar;
}
