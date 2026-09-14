namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents suggested filtering options for the list of document styles in a Wordprocessing document.
/// This class provides properties for filtering by style type, usage, visibility, formatting, and alternate names, enabling advanced style pane customization and management.
/// </summary>
[OpenXmlType(typeof(DXW.StylePaneFormatFilter))]
[DataContract]
[XmlRoot("StylePaneFormatFilter", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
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
    get => GetProperty<HexChar>(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private HexChar? _Val;

  /// <summary>
  /// Indicates whether all styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.AllStyles))]
  public bool? AllStyles
  {
    get => GetProperty<bool>(ref _AllStyles, GetBackstageObject()?.AllStyles);
    set => SetProperty(ref _AllStyles, value);
  }
  private bool? _AllStyles;

  /// <summary>
  /// Indicates whether only custom styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.CustomStyles))]
  public bool? CustomStyles
  {
    get => GetProperty<bool>(ref _CustomStyles, GetBackstageObject()?.CustomStyles);
    set => SetProperty(ref _CustomStyles, value);
  }
  private bool? _CustomStyles;

  /// <summary>
  /// Indicates whether latent styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.LatentStyles))]
  public bool? LatentStyles
  {
    get => GetProperty<bool>(ref _LatentStyles, GetBackstageObject()?.LatentStyles);
    set => SetProperty(ref _LatentStyles, value);
  }
  private bool? _LatentStyles;

  /// <summary>
  /// Indicates whether only styles currently in use are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.StylesInUse))]
  public bool? StylesInUse
  {
    get => GetProperty<bool>(ref _StylesInUse, GetBackstageObject()?.StylesInUse);
    set => SetProperty(ref _StylesInUse, value);
  }
  private bool? _StylesInUse;

  /// <summary>
  /// Indicates whether heading styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.HeadingStyles))]
  public bool? HeadingStyles
  {
    get => GetProperty<bool>(ref _HeadingStyles, GetBackstageObject()?.HeadingStyles);
    set => SetProperty(ref _HeadingStyles, value);
  }
  private bool? _HeadingStyles;

  /// <summary>
  /// Indicates whether numbering styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.NumberingStyles))]
  public bool? NumberingStyles
  {
    get => GetProperty<bool>(ref _NumberingStyles, GetBackstageObject()?.NumberingStyles);
    set => SetProperty(ref _NumberingStyles, value);
  }
  private bool? _NumberingStyles;

  /// <summary>
  /// Indicates whether table styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.TableStyles))]
  public bool? TableStyles
  {
    get => GetProperty<bool>(ref _TableStyles, GetBackstageObject()?.TableStyles);
    set => SetProperty(ref _TableStyles, value);
  }
  private bool? _TableStyles;

  /// <summary>
  /// Indicates whether direct formatting on runs is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnRuns))]
  public bool? DirectFormattingOnRuns
  {
    get => GetProperty<bool>(ref _DirectFormattingOnRuns, GetBackstageObject()?.DirectFormattingOnRuns);
    set => SetProperty(ref _DirectFormattingOnRuns, value);
  }
  private bool? _DirectFormattingOnRuns;

  /// <summary>
  /// Indicates whether direct formatting on paragraphs is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnParagraphs))]
  public bool? DirectFormattingOnParagraphs
  {
    get => GetProperty<bool>(ref _DirectFormattingOnParagraphs, GetBackstageObject()?.DirectFormattingOnParagraphs);
    set => SetProperty(ref _DirectFormattingOnParagraphs, value);
  }
  private bool? _DirectFormattingOnParagraphs;

  /// <summary>
  /// Indicates whether direct formatting on numbering is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnNumbering))]
  public bool? DirectFormattingOnNumbering
  {
    get => GetProperty<bool>(ref _DirectFormattingOnNumbering, GetBackstageObject()?.DirectFormattingOnNumbering);
    set => SetProperty(ref _DirectFormattingOnNumbering, value);
  }
  private bool? _DirectFormattingOnNumbering;

  /// <summary>
  /// Indicates whether direct formatting on tables is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.DirectFormattingOnTables))]
  public bool? DirectFormattingOnTables
  {
    get => GetProperty<bool>(ref _DirectFormattingOnTables, GetBackstageObject()?.DirectFormattingOnTables);
    set => SetProperty(ref _DirectFormattingOnTables, value);
  }
  private bool? _DirectFormattingOnTables;

  /// <summary>
  /// Indicates whether clear formatting is included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.ClearFormatting))]
  public bool? ClearFormatting
  {
    get => GetProperty<bool>(ref _ClearFormatting, GetBackstageObject()?.ClearFormatting);
    set => SetProperty(ref _ClearFormatting, value);
  }
  private bool? _ClearFormatting;

  /// <summary>
  /// Indicates whether the top three heading styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.Top3HeadingStyles))]
  public bool? Top3HeadingStyles
  {
    get => GetProperty<bool>(ref _Top3HeadingStyles, GetBackstageObject()?.Top3HeadingStyles);
    set => SetProperty(ref _Top3HeadingStyles, value);
  }
  private bool? _Top3HeadingStyles;

  /// <summary>
  /// Indicates whether only visible styles are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.VisibleStyles))]
  public bool? VisibleStyles
  {
    get => GetProperty<bool>(ref _VisibleStyles, GetBackstageObject()?.VisibleStyles);
    set => SetProperty(ref _VisibleStyles, value);
  }
  private bool? _VisibleStyles;

  /// <summary>
  /// Indicates whether alternate style names are included in the filter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StylePaneFormatFilter.AlternateStyleNames))]
  public bool? AlternateStyleNames
  {
    get => GetProperty<bool>(ref _AlternateStyleNames, GetBackstageObject()?.AlternateStyleNames);
    set => SetProperty(ref _AlternateStyleNames, value);
  }
  private bool? _AlternateStyleNames;
}