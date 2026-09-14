namespace DocumentModel.Wordprocessing;
/// <summary>
///   Specifies that a given numbering level is from an earlier word processing application 
///   which did not support the full richness of the numbering properties supported by WordprocessingML.
/// </summary>
[OpenXmlType(typeof(DXW.LegacyNumbering))]
[DataContract]
[XmlRoot("LegacyNumbering", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingLevel))]
public partial class LegacyNumbering : ModelElement<DXW.LegacyNumbering>
{
  /// <summary>
  ///   Use Legacy Numbering Properties
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LegacyNumbering.Legacy))]
  public Boolean? Use
  {
    get => GetProperty(ref _Use, GetBackstageObject()?.Legacy);
    set => SetProperty(ref _Use, value);
  }
  private Boolean? _Use;

  /// <summary>
  ///   Legacy Spacing
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LegacyNumbering.LegacySpace))]
  public Twips? Space
  {
    get => GetProperty(ref _Space, GetBackstageObject()?.LegacySpace);
    set => SetProperty(ref _Space, value);
  }
  private Twips? _Space;

  /// <summary>
  ///   Legacy ParagraphIndent
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LegacyNumbering.LegacyIndent))]
  public Twips? Indent
  {
    get => GetProperty(ref _Indent, GetBackstageObject()?.LegacyIndent);
    set => SetProperty(ref _Indent, value);
  }
  private Twips? _Indent;
}