namespace DocumentModel.Wordprocessing;
/// <summary>
/// Run Properties class for formatting text runs in WordprocessingML documents.
/// Provides complete control over character-level formatting including font name, size, style, color, spacing, effects, and advanced typography features.
/// Corresponds to the DocumentFormat.OpenXml.Wordprocessing.RunProperties class and contains all properties for comprehensive run formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Drawings.FillTextEffect</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Glow</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Reflection</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Scene3D</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Shadow</description></item>
/// <item><description>DocumentModel.Wordprocessing.EastAsianLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.FitText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Languages</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunFonts</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunPropertiesChange</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.StylisticSets</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.RunProperties))]
[DataContract]
[XmlRoot("RunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.ControlProperties))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(DeletedMathControl))]
[ChildOf(typeof(InsertedMathControl))]
[ChildOf(typeof(MathControlMoveType))]
[ChildOf(typeof(MoveFromMathControl))]
[ChildOf(typeof(MoveToMathControl))]
[ChildOf(typeof(Run))]
[ChildOf(typeof(SdtEndCharProperties))]
[ChildOf(typeof(SdtProperties))]
public partial class RunProperties : BaseRunProperties<DXW.RunProperties>
{
  /// <summary>
  /// Initializes a new instance of the RunProperties class.
  /// </summary>
  public RunProperties() { }

  /// <summary>
  /// Initializes a new instance of the RunProperties class with the specified parent element.
  /// </summary>
  /// <param name="parent">The parent ModelElement that contains this element. Can be null if this is a root element.</param>
  public RunProperties(ModelElement parent) : base(parent) { }

  /// <summary>
  /// Initializes a new instance of the RunProperties class with the specified parent element and OpenXml RunProperties element.
  /// </summary>
  /// <param name="parent">The parent ModelElement that contains this element. Can be null if this is a root element.</param>
  /// <param name="runProperties">The OpenXml RunProperties element that provides the underlying element for the run properties. Can be null.</param>
  public RunProperties(ModelElement parent, DXW.RunProperties? runProperties) : base(parent, runProperties) { }

  /// <summary>
  /// Initializes a new instance of the RunProperties class with the specified OpenXml RunProperties element.
  /// </summary>
  /// <param name="runProperties">The OpenXml RunProperties element that provides the underlying element for the run properties.</param>
  public RunProperties(DXW.RunProperties runProperties) : base(runProperties) { }

  /// <summary>
  /// Run style identifier, referencing a style defined in the document's styles part.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunStyle), Order = 0)]
  public string? RunStyle { get => GetProperty(ref _RunStyle); set => SetProperty(ref _RunStyle, value); }

  private string? _RunStyle;
  /// <summary>
  /// Highlight color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Highlight), Order = 25)]
  public HighlightColors? Highlight { get => GetProperty(ref _Highlight); set => SetProperty(ref _Highlight, value); }

  private HighlightColors? _Highlight;
  /// <summary>
  /// Indicates whether text direction is right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RightToLeftText), Order = 32)]
  public bool? RightToLeftText { get => GetProperty(ref _RightToLeftText); set => SetProperty(ref _RightToLeftText, value); }

  private bool? _RightToLeftText;
  /// <summary>
  /// Indicates whether text uses complex script formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ComplexScript), Order = 33)]
  public bool? ComplexScript { get => GetProperty(ref _ComplexScript); set => SetProperty(ref _ComplexScript, value); }

  private bool? _ComplexScript;
  /// <summary>
  /// Glow effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Glow))]
  public DMWD.Glow? Glow { get => GetProperty(ref _Glow); set => SetProperty(ref _Glow, value); }

  private DMWD.Glow? _Glow;
  /// <summary>
  /// Shadow effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Shadow), Order = 11)]
  public DMWD.Shadow? Shadow { get => GetProperty(ref _Shadow); set => SetProperty(ref _Shadow, value); }

  private DMWD.Shadow? _Shadow;
  /// <summary>
  /// Reflection effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Reflection))]
  public DMWD.Reflection? Reflection { get => GetProperty(ref _Reflection); set => SetProperty(ref _Reflection, value); }

  private DMWD.Reflection? _Reflection;
  /// <summary>
  /// Text outline effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.TextOutlineEffect))]
  public DMWD.TextOutlineEffect? TextOutlineEffect { get => GetProperty(ref _TextOutlineEffect); set => SetProperty(ref _TextOutlineEffect, value); }

  private DMWD.TextOutlineEffect? _TextOutlineEffect;
  /// <summary>
  /// Text fill effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.FillTextEffect))]
  public DMWD.FillTextEffect? FillTextEffect { get => GetProperty(ref _FillTextEffect); set => SetProperty(ref _FillTextEffect, value); }

  private DMWD.FillTextEffect? _FillTextEffect;
  /// <summary>
  /// 3D scene properties (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Scene3D))]
  public DMWD.Scene3D? Scene3D { get => GetProperty(ref _Scene3D); set => SetProperty(ref _Scene3D, value); }

  private DMWD.Scene3D? _Scene3D;
  /// <summary>
  /// 3D text properties (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Properties3D))]
  public DMWD.Properties3D? Properties3D { get => GetProperty(ref _Properties3D); set => SetProperty(ref _Properties3D, value); }

  private DMWD.Properties3D? _Properties3D;
  /// <summary>
  /// OpenType ligatures setting (Office 2010+), controls which ligatures are used in OpenType fonts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Ligatures))]
  public Ligatures? Ligatures { get => GetProperty(ref _Ligatures); set => SetProperty(ref _Ligatures, value); }

  private Ligatures? _Ligatures;
  /// <summary>
  /// Number form for OpenType fonts (Office 2010+), specifies lining or old-style numerals.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.NumberingFormat))]
  public NumberForm? NumberingFormat { get => GetProperty(ref _NumberingFormat); set => SetProperty(ref _NumberingFormat, value); }

  private NumberForm? _NumberingFormat;
  /// <summary>
  /// Number spacing for OpenType fonts (Office 2010+), specifies proportional or tabular spacing for numbers.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.NumberSpacing))]
  public NumberSpacing? NumberSpacing { get => GetProperty(ref _NumberSpacing); set => SetProperty(ref _NumberSpacing, value); }

  private NumberSpacing? _NumberSpacing;
  /// <summary>
  /// Stylistic sets collection (Office 2010+), OpenType fonts may include alternate glyph sets.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.StylisticSets))]
  public StylisticSets? StylisticSets { get => GetProperty(ref _StylisticSets); set => SetProperty(ref _StylisticSets, value); }

  private StylisticSets? _StylisticSets;
  /// <summary>
  /// Indicates whether to use contextual alternates (Office 2010+), adjusts glyphs based on surrounding characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ContextualAlternatives))]
  public Boolean? ContextualAlternatives { get => GetProperty(ref _ContextualAlternatives); set => SetProperty(ref _ContextualAlternatives, value); }

  private Boolean? _ContextualAlternatives;
  /// <summary>
  /// Run properties change tracking information, records the previous state of run properties when changes are tracked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunPropertiesChange), Order = 39)]
  public RunPropertiesChange? RunPropertiesChange { get => GetProperty(ref _RunPropertiesChange); set => SetProperty(ref _RunPropertiesChange, value); }

  private RunPropertiesChange? _RunPropertiesChange;
}