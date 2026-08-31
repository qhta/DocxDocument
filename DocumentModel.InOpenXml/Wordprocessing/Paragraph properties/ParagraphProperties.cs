namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties for a paragraph in a WordprocessingML document.
/// This class extends <see cref = "AbstractParagraphProperties"/> and provides properties for paragraph mark run formatting, section properties, and tracked changes to paragraph properties, enabling advanced formatting, layout, and revision management for paragraphs.
/// </summary>
[OpenXmlType(typeof(DXW.ParagraphProperties))]
[DataContract]
[XmlRoot("ParagraphProperties", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess]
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
    get => _ParagraphStyleId ??= (string?)GetProperty<string?>(GetBackstageElement()?.ParagraphStyleId);
    set => UpdateField(ref _ParagraphStyleId, value, nameof(ParagraphStyleId));
  }
  private string? _ParagraphStyleId;

  /// <summary>
  /// HTML div ID for the paragraph, used to map the paragraph to a specific HTML div when saving as HTML. Preserves fidelity of existing HTML documents in WordprocessingML format.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.DivId))]
  public string? DivId
  {
    get => _DivId ??= (string?)GetProperty<string?>(GetBackstageElement()?.DivId);
    set => UpdateField(ref _DivId, value, nameof(DivId));
  }
  private string? _DivId;

  /// <summary>
  /// Set of conditional table style formatting properties applied to this paragraph, if contained within a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ConditionalFormatStyle))]
  public ConditionalFormatFlags? ConditionalFormatStyle
  {
    get => _ConditionalFormatStyle ??=
      (ConditionalFormatFlags?)GetProperty<ConditionalFormatFlags?>(GetBackstageElement()?.ConditionalFormatStyle);
    set => UpdateField(ref _ConditionalFormatStyle, value, nameof(ConditionalFormatStyle));
  }
  private ConditionalFormatFlags? _ConditionalFormatStyle;

  /// <summary>
  /// Run properties for the paragraph mark, specifying formatting for the paragraph end character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ParagraphMarkRunProperties))]
  public ParagraphMarkRunProperties? ParagraphMarkRunProperties
  {
    get => _ParagraphMarkRunProperties ??=
      (ParagraphMarkRunProperties?)GetProperty<ParagraphMarkRunProperties?>(GetBackstageElement()
        ?.ParagraphMarkRunProperties);
    set => UpdateField(ref _ParagraphMarkRunProperties, value, nameof(ParagraphMarkRunProperties));
  }
  private ParagraphMarkRunProperties? _ParagraphMarkRunProperties;

  /// <summary>
  /// Section properties associated with the paragraph, specifying layout and configuration for the section containing the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.SectionProperties))]
  public SectionProperties? SectionProperties
  {
    get => _SectionProperties ??=
      (SectionProperties?)GetProperty<SectionProperties?>(GetBackstageElement()?.SectionProperties);
    set => UpdateField(ref _SectionProperties, value, nameof(SectionProperties));
  }
  private SectionProperties? _SectionProperties;

  /// <summary>
  /// Tracked changes to paragraph properties, enabling revision tracking and management of property changes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ParagraphPropertiesChange))]
  public ParagraphPropertiesChange? ParagraphPropertiesChange
  {
    get => _ParagraphPropertiesChange ??=
      (ParagraphPropertiesChange?)GetProperty<ParagraphPropertiesChange?>(GetBackstageElement()
        ?.ParagraphPropertiesChange);
    set => UpdateField(ref _ParagraphPropertiesChange, value, nameof(ParagraphPropertiesChange));
  }
  private ParagraphPropertiesChange? _ParagraphPropertiesChange;
}