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
    get => GetProperty(ref _RubyAlign);
    set => SetProperty(ref _RubyAlign, value);
  }
  private RubyAlign? _RubyAlign;

  /// <summary>
  /// TextFormat size of the phonetic guide text, specified in half-points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.PhoneticGuideTextFontSize))]
  public HalfPoints? PhoneticGuideTextFontSize
  {
    get => GetProperty(ref _PhoneticGuideTextFontSize);
    set => SetProperty(ref _PhoneticGuideTextFontSize, value);
  }
  private HalfPoints? _PhoneticGuideTextFontSize;

  /// <summary>
  /// Distance between the phonetic guide text and the base text, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.PhoneticGuideRaise))]
  public Int16? PhoneticGuideRaise
  {
    get => GetProperty(ref _PhoneticGuideRaise);
    set => SetProperty(ref _PhoneticGuideRaise, value);
  }
  private Int16? _PhoneticGuideRaise;

  /// <summary>
  /// TextFormat size of the phonetic guide base text, specified in half-points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.PhoneticGuideBaseTextSize))]
  public HalfPoints? PhoneticGuideBaseTextSize
  {
    get => GetProperty(ref _PhoneticGuideBaseTextSize);
    set => SetProperty(ref _PhoneticGuideBaseTextSize, value);
  }
  private HalfPoints? _PhoneticGuideBaseTextSize;

  /// <summary>
  /// Languages ID for the phonetic guide, specifying the language used for annotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RubyProperties.LanguageId))]
  public string? LanguageId
  {
    get => GetProperty(ref _LanguageId);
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
    get => GetProperty(ref _Dirty);
    set => SetProperty(ref _Dirty, value);
  }
  private bool? _Dirty;
}
