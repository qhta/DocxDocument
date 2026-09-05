namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents suggested filtering options for the list of document styles in a Wordprocessing document.
/// This class provides properties for filtering by style type, usage, visibility, formatting, and alternate names, enabling advanced style pane customization and management.
/// </summary>
[OpenXmlType(typeof(DXW.StylePaneFormatFilter))]
[DataContract]
[XmlRoot("StylePaneFormatFilter", Namespace = "DocumentModel.Wordprocessing")]
public partial class StylePaneFormatFilter: ModelElement<DXW.StylePaneFormatFilter>
{
  /// <summary>
  /// Hexadecimal value representing the style pane format filter settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.Val))]
  [Obsolete("This property is deprecated. Use the individual filter properties instead.")]
  public HexChar? Val
  {
    get => GetValueProperty<HexChar>(ref _Val, GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value);
  }

  private HexChar? _Val;

  /// <summary>
  /// Indicates whether all styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.AllStyles))]
  public bool? AllStyles
  {
    get => GetValueProperty<bool>(ref _AllStyles, GetBackstageElement()?.AllStyles);
    set => UpdateField(ref _AllStyles, value);
  }

  private bool? _AllStyles;

  /// <summary>
  /// Indicates whether only custom styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.CustomStyles))]
  public bool? CustomStyles
  {
    get => GetValueProperty<bool>(ref _CustomStyles, GetBackstageElement()?.CustomStyles);
    set => UpdateField(ref _CustomStyles, value);
  }

  private bool? _CustomStyles;

  /// <summary>
  /// Indicates whether latent styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.LatentStyles))]
  public bool? LatentStyles
  {
    get => GetValueProperty<bool>(ref _LatentStyles, GetBackstageElement()?.LatentStyles);
    set => UpdateField(ref _LatentStyles, value);
  }

  private bool? _LatentStyles;

  /// <summary>
  /// Indicates whether only styles currently in use are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.StylesInUse))]
  public bool? StylesInUse
  {
    get => GetValueProperty<bool>(ref _StylesInUse, GetBackstageElement()?.StylesInUse);
    set => UpdateField(ref _StylesInUse, value);
  }

  private bool? _StylesInUse;

  /// <summary>
  /// Indicates whether heading styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.HeadingStyles))]
  public bool? HeadingStyles
  {
    get => GetValueProperty<bool>(ref _HeadingStyles, GetBackstageElement()?.HeadingStyles);
    set => UpdateField(ref _HeadingStyles, value);
  }

  private bool? _HeadingStyles;

  /// <summary>
  /// Indicates whether numbering styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.NumberingStyles))]
  public bool? NumberingStyles
  {
    get => GetValueProperty<bool>(ref _NumberingStyles, GetBackstageElement()?.NumberingStyles);
    set => UpdateField(ref _NumberingStyles, value);
  }

  private bool? _NumberingStyles;

  /// <summary>
  /// Indicates whether table styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.TableStyles))]
  public bool? TableStyles
  {
    get => GetValueProperty<bool>(ref _TableStyles, GetBackstageElement()?.TableStyles);
    set => UpdateField(ref _TableStyles, value);
  }

  private bool? _TableStyles;

  /// <summary>
  /// Indicates whether direct formatting on runs is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnRuns))]
  public bool? DirectFormattingOnRuns
  {
    get => GetValueProperty<bool>(ref _DirectFormattingOnRuns, GetBackstageElement()?.DirectFormattingOnRuns);
    set => UpdateField(ref _DirectFormattingOnRuns, value);
  }

  private bool? _DirectFormattingOnRuns;

  /// <summary>
  /// Indicates whether direct formatting on paragraphs is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnParagraphs))]
  public bool? DirectFormattingOnParagraphs
  {
    get => GetValueProperty<bool>(ref _DirectFormattingOnParagraphs, GetBackstageElement()?.DirectFormattingOnParagraphs);
    set => UpdateField(ref _DirectFormattingOnParagraphs, value);
  }

  private bool? _DirectFormattingOnParagraphs;

  /// <summary>
  /// Indicates whether direct formatting on numbering is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnNumbering))]
  public bool? DirectFormattingOnNumbering
  {
    get => GetValueProperty<bool>(ref _DirectFormattingOnNumbering, GetBackstageElement()?.DirectFormattingOnNumbering);
    set => UpdateField(ref _DirectFormattingOnNumbering, value);
  }

  private bool? _DirectFormattingOnNumbering;

  /// <summary>
  /// Indicates whether direct formatting on tables is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnTables))]
  public bool? DirectFormattingOnTables
  {
    get => GetValueProperty<bool>(ref _DirectFormattingOnTables, GetBackstageElement()?.DirectFormattingOnTables);
    set => UpdateField(ref _DirectFormattingOnTables, value);
  }

  private bool? _DirectFormattingOnTables;

  /// <summary>
  /// Indicates whether clear formatting is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.ClearFormatting))]
  public bool? ClearFormatting
  {
    get => GetValueProperty<bool>(ref _ClearFormatting, GetBackstageElement()?.ClearFormatting);
    set => UpdateField(ref _ClearFormatting, value);
  }

  private bool? _ClearFormatting;

  /// <summary>
  /// Indicates whether the top three heading styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.Top3HeadingStyles))]
  public bool? Top3HeadingStyles
  {
    get => GetValueProperty<bool>(ref _Top3HeadingStyles, GetBackstageElement()?.Top3HeadingStyles);
    set => UpdateField(ref _Top3HeadingStyles, value);
  }

  private bool? _Top3HeadingStyles;

  /// <summary>
  /// Indicates whether only visible styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.VisibleStyles))]
  public bool? VisibleStyles
  {
    get => GetValueProperty<bool>(ref _VisibleStyles, GetBackstageElement()?.VisibleStyles);
    set => UpdateField(ref _VisibleStyles, value);
  }

  private bool? _VisibleStyles;

  /// <summary>
  /// Indicates whether alternate style names are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.AlternateStyleNames))]
  public bool? AlternateStyleNames
  {
    get => GetValueProperty<bool>(ref _AlternateStyleNames, GetBackstageElement()?.AlternateStyleNames);
    set => UpdateField(ref _AlternateStyleNames, value);
  }

  private bool? _AlternateStyleNames;
}