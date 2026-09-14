namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties for a phonetic guide (ruby text) in WordprocessingML documents.
/// This class provides options for alignment, font size, distance between guide and base text, base text size, language, and field cache status, enabling advanced formatting and localization of ruby annotations.
/// </summary>
[OpenXmlType(typeof(DXW.RubyProperties))]
[DataContract]
[XmlRoot("RubyProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Ruby))]
public partial class RubyProperties: ModelElement<DXW.RubyProperties>
{
  /// <summary>
  /// Alignment of the phonetic guide text relative to the base text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.RubyAlign))]
  public RubyAlign? RubyAlign
  {
    get => GetProperty<RubyAlign>(ref _RubyAlign, GetBackstageObject()?.RubyAlign);
    set => SetProperty(ref _RubyAlign, value);
  }
  private RubyAlign? _RubyAlign;

  /// <summary>
  /// TextFormat size of the phonetic guide text, specified in half-points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.PhoneticGuideTextFontSize))]
  public HPS? PhoneticGuideTextFontSize
  {
    get => GetProperty<HPS>(ref _PhoneticGuideTextFontSize, GetBackstageObject()?.PhoneticGuideTextFontSize);
    set => SetProperty(ref _PhoneticGuideTextFontSize, value);
  }
  private HPS? _PhoneticGuideTextFontSize;

  /// <summary>
  /// Distance between the phonetic guide text and the base text, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.PhoneticGuideRaise))]
  public Int16? PhoneticGuideRaise
  {
    get => GetProperty<Int16>(ref _PhoneticGuideRaise, GetBackstageObject()?.PhoneticGuideRaise);
    set => SetProperty(ref _PhoneticGuideRaise, value);
  }
  private Int16? _PhoneticGuideRaise;

  /// <summary>
  /// TextFormat size of the phonetic guide base text, specified in half-points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.PhoneticGuideBaseTextSize))]
  public HPS? PhoneticGuideBaseTextSize
  {
    get => GetProperty<HPS>(ref _PhoneticGuideBaseTextSize, GetBackstageObject()?.PhoneticGuideBaseTextSize);
    set => SetProperty(ref _PhoneticGuideBaseTextSize, value);
  }
  private HPS? _PhoneticGuideBaseTextSize;

  /// <summary>
  /// Languages ID for the phonetic guide, specifying the language used for annotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.LanguageId))]
  public string? LanguageId
  {
    get => GetProperty(ref _LanguageId, GetBackstageObject()?.LanguageId);
    set => SetProperty(ref _LanguageId, value);
  }
  private string? _LanguageId;

  /// <summary>
  /// Indicates whether the field cache is invalidated for the phonetic guide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.Dirty))]
  public bool? Dirty
  {
    get => GetProperty<bool>(ref _Dirty, GetBackstageObject()?.Dirty);
    set => SetProperty(ref _Dirty, value);
  }
  private bool? _Dirty;
}