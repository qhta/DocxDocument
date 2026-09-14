namespace DocumentModel.Drawings;

/// <summary>
///   Represents a supplemental font for a specific script, including script identifier and typeface.
/// </summary>
[OpenXmlType(typeof(DXD.SupplementalFont))]
[DataContract]
[XmlRoot("SupplementalFont", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(MajorFont))]
[ChildOf(typeof(MinorFont))]
[ChildOf(typeof(SupplementalFonts))]
public partial class SupplementalFont: ModelElement<DXD.SupplementalFont>
{
  /// <summary>
  ///   Script identifier for which the font is used.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.SupplementalFont.Script))]
  [XmlAttribute("script")]
  public string? Script
  {
    get => GetProperty(ref _Script, GetBackstageObject()?.Script);
    set => SetProperty(ref _Script, value);
  }
  private string? _Script;

  /// <summary>
  ///   Name name for the specified script.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.SupplementalFont.Typeface))]
  [XmlAttribute("typeface")]
  public string? Typeface
  {
    get => GetProperty(ref _Typeface, GetBackstageObject()?.Typeface);
    set => SetProperty(ref _Typeface, value);
  }
  private string? _Typeface;
}