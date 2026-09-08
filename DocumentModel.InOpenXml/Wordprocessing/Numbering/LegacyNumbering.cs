namespace DocumentModel.Wordprocessing;
/// <summary>
///   Specifies that a given numbering level is from an earlier word processing application 
///   which did not support the full richness of the numbering properties supported by WordprocessingML.
/// </summary>
[OpenXmlType(typeof(DXW.LegacyNumbering))]
[DataContract]
[XmlRoot("LegacyNumbering", Namespace = "DocumentModel.Wordprocessing")]
public partial class LegacyNumbering : ModelElement<DXW.LegacyNumbering>
{
  /// <summary>
  ///   Use Legacy Numbering Properties
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LegacyNumbering.Legacy))]
  public Boolean? Use
  {
    get => GetProperty(ref _Use, GetBackstageElement()?.Legacy);
    set => UpdateField(ref _Use, value);
  }
  private Boolean? _Use;

  /// <summary>
  ///   Legacy Spacing
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LegacyNumbering.LegacySpace))]
  public Twips? Space
  {
    get => GetProperty(ref _Space, GetBackstageElement()?.LegacySpace);
    set => UpdateField(ref _Space, value);
  }
  private Twips? _Space;

  /// <summary>
  ///   Legacy ParagraphIndent
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LegacyNumbering.LegacyIndent))]
  public Twips? Indent
  {
    get => GetProperty(ref _Indent, GetBackstageElement()?.LegacyIndent);
    set => UpdateField(ref _Indent, value);
  }
  private Twips? _Indent;
}