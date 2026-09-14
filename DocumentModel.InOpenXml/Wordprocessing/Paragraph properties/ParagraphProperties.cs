namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties for a paragraph in a WordprocessingML document.
/// This class extends <see cref = "AbstractParagraphProperties"/> and provides properties for paragraph mark run formatting, section properties, and tracked changes to paragraph properties, enabling advanced formatting, layout, and revision management for paragraphs.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.BaseSectionProperties<T></description></item>
/// <item><description>DocumentModel.Wordprocessing.FrameProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.NumberingProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.ParagraphBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.ParagraphMarkRunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.ParagraphPropertiesChange</description></item>
/// <item><description>DocumentModel.Wordprocessing.SectionProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.Tabs</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.ParagraphProperties))]
[DataContract]
[XmlRoot("ParagraphProperties", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess]
[ChildOf(typeof(Paragraph))]
public partial class ParagraphProperties: BaseParagraphProperties<DXW.ParagraphProperties>
{
  /// <summary>
  /// Default constructor for the <see cref = "ParagraphProperties"/> class, initializing a new instance of paragraph properties with default values.
  /// </summary>
  public ParagraphProperties(): base() { }

  /// <summary>
  /// Constructor that initializes the paragraph properties with a parent paragraph.
  /// </summary>
  /// <param name="parent">The parent paragraph to which these properties belong.</param>
  public ParagraphProperties(DMW.Paragraph parent): base()
  {
    SetParent(parent);
  }

  /// <summary>
  /// GroupStyle ID of the paragraph style used to format the contents of this paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ParagraphStyleId))]
  public string? ParagraphStyleId
  {
    get => GetProperty(ref _ParagraphStyleId, GetBackstageObject()?.ParagraphStyleId);
    set => SetProperty(ref _ParagraphStyleId, value);
  }
  private string? _ParagraphStyleId;

  /// <summary>
  /// HTML div ID for the paragraph, used to map the paragraph to a specific HTML div when saving as HTML. Preserves fidelity of existing HTML documents in WordprocessingML format.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.DivId))]
  public string? DivId
  {
    get => GetProperty(ref _DivId, GetBackstageObject()?.DivId);
    set => SetProperty(ref _DivId, value);
  }
  private string? _DivId;

  /// <summary>
  /// Set of conditional table style formatting properties applied to this paragraph, if contained within a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ConditionalFormatStyle))]
  public ConditionalFormatFlags? ConditionalFormatStyle
  {
    get => GetProperty<ConditionalFormatFlags>(ref _ConditionalFormatStyle, GetBackstageObject()?.ConditionalFormatStyle);
    set => SetProperty(ref _ConditionalFormatStyle, value);
  }
  private ConditionalFormatFlags? _ConditionalFormatStyle;

  /// <summary>
  /// Run properties for the paragraph mark, specifying formatting for the paragraph end character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ParagraphMarkRunProperties))]
  public ParagraphMarkRunProperties? ParagraphMarkRunProperties
  {
    get => GetProperty<ParagraphMarkRunProperties>(ref _ParagraphMarkRunProperties, GetBackstageObject()
        ?.ParagraphMarkRunProperties);
    set => SetProperty(ref _ParagraphMarkRunProperties, value);
  }
  private ParagraphMarkRunProperties? _ParagraphMarkRunProperties;

  /// <summary>
  /// Section properties associated with the paragraph, specifying layout and configuration for the section containing the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.SectionProperties))]
  public SectionProperties? SectionProperties
  {
    get => GetProperty<SectionProperties>(ref _SectionProperties, GetBackstageObject()?.SectionProperties);
    set => SetProperty(ref _SectionProperties, value);
  }
  private SectionProperties? _SectionProperties;

  /// <summary>
  /// Tracked changes to paragraph properties, enabling revision tracking and management of property changes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ParagraphPropertiesChange))]
  public ParagraphPropertiesChange? ParagraphPropertiesChange
  {
    get => GetProperty<ParagraphPropertiesChange>(ref _ParagraphPropertiesChange, GetBackstageObject()
        ?.ParagraphPropertiesChange);
    set => SetProperty(ref _ParagraphPropertiesChange, value);
  }
  private ParagraphPropertiesChange? _ParagraphPropertiesChange;
}
