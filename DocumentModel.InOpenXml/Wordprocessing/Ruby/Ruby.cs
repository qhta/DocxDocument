namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a phonetic guide (ruby text) at the current location in the document.
/// A phonetic guide is a run of content with base text at the normal baseline and phonetic guide text displayed above it. This construct is typically used to map words in one language to another phonetically, enabling pronunciation aids for East Asian scripts and other language learning scenarios.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RubyBase</description></item>
/// <item><description>DocumentModel.Wordprocessing.RubyProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Ruby))]
[DataContract]
[XmlRoot("Ruby", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class Ruby: ModelElement<DXW.Ruby>, IChildItem<Run>, IRubyContent
{
  /// <summary>
  /// Properties for the phonetic guide, specifying formatting and alignment options for the ruby text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Ruby.RubyProperties))]
  public RubyProperties? RubyProperties
  {
    get => GetProperty<RubyProperties>(ref _RubyProperties, GetBackstageObject()?.RubyProperties);
    set => SetProperty(ref _RubyProperties, value);
  }
  private RubyProperties? _RubyProperties;

  /// <summary>
  /// Phonetic guide text content, displayed above the base text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Ruby.RubyContent))]
  public IRubyContent? RubyContent
  {
    get => GetProperty<IRubyContent>(ref _RubyContent, GetBackstageObject()?.RubyContent);
    set => SetProperty(ref _RubyContent, value);
  }
  private IRubyContent? _RubyContent;

  /// <summary>
  /// Base text for the phonetic guide, displayed at the normal baseline location.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Ruby.RubyBase))]
  public RubyBase? RubyBase
  {
    get => GetProperty<RubyBase>(ref _RubyBase, GetBackstageObject()?.RubyBase);
    set => SetProperty(ref _RubyBase, value);
  }
  private RubyBase? _RubyBase;
}
