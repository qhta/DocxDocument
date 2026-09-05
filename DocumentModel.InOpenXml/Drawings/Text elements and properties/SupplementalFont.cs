namespace DocumentModel.Drawings;

/// <summary>
///   Represents a supplemental font for a specific script, including script identifier and typeface.
/// </summary>
[OpenXmlType(typeof(DXD.SupplementalFont))]
[DataContract]
[XmlRoot("SupplementalFont", Namespace = "DocumentModel.Drawings")]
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
    get => _Script ??= GetStringProperty(GetBackstageElement()?.Script);
    set => UpdateStringField(ref _Script, value, nameof(Script));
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
    get => _Typeface ??= GetStringProperty(GetBackstageElement()?.Typeface);
    set => UpdateStringField(ref _Typeface, value, nameof(Typeface));
  }

  private string? _Typeface;
}