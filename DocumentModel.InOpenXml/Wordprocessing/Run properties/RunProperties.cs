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
public partial class RunProperties: BaseRunProperties<DXW.RunProperties>
{
  /// <summary>
  /// Run style identifier, referencing a style defined in the document's styles part.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunStyle))]
  public string? RunStyle
  {
    get => GetElement(ref _RunStyle, GetBackstageObject(), typeof(DXW.RunStyle));
    set => SetProperty(ref _RunStyle, value);
  }
  private string? _RunStyle;

  /// <summary>
  /// Highlight color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Highlight))]
  public HighlightColors? Highlight
  {
    get => GetElement(ref _Highlight, GetBackstageObject(), typeof(DXW.Highlight));
    set => SetProperty(ref _Highlight, value);
  }
  private HighlightColors? _Highlight;

  /// <summary>
  /// Indicates whether text direction is right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RightToLeftText))]
  public bool? RightToLeftText
  {
    get => GetElement(ref _RightToLeftText, GetBackstageObject(), typeof(DXW.RightToLeftText));
    set => SetProperty(ref _RightToLeftText, value);
  }
  private bool? _RightToLeftText;

  /// <summary>
  /// Indicates whether text uses complex script formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ComplexScript))]
  public bool? ComplexScript
  {
    get => GetElement(ref _ComplexScript, GetBackstageObject(), typeof(DXW.ComplexScript));
    set => SetProperty(ref _ComplexScript, value);
  }
  private bool? _ComplexScript;

  /// <summary>
  /// Glow effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Glow))]
  public DMWD.Glow? Glow
  {
    get => GetElement(ref _Glow, GetBackstageObject(), typeof(DXO10W.Glow));
    set => SetProperty(ref _Glow, value);
  }
  private DMWD.Glow? _Glow;

  /// <summary>
  /// Shadow effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Shadow))]
  public DMWD.Shadow? Shadow
  {
    get => GetElement(ref _Shadow, GetBackstageObject(), typeof(DXW.Shadow));
    set => SetProperty(ref _Shadow, value);
  }
  private DMWD.Shadow? _Shadow;

  /// <summary>
  /// Reflection effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Reflection))]
  public DMWD.Reflection? Reflection
  {
    get => GetElement(ref _Reflection, GetBackstageObject(), typeof(DXO10W.Reflection));
    set => SetProperty(ref _Reflection, value);
  }
  private DMWD.Reflection? _Reflection;

  /// <summary>
  /// Text outline effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.TextOutlineEffect))]
  public DMWD.TextOutlineEffect? TextOutlineEffect
  {
    get => GetElement(ref _TextOutlineEffect, GetBackstageObject(), typeof(DXO10W.TextOutlineEffect));
    set => SetProperty(ref _TextOutlineEffect, value);
  }
  private DMWD.TextOutlineEffect? _TextOutlineEffect;

  /// <summary>
  /// Text fill effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.FillTextEffect))]
  public DMWD.FillTextEffect? FillTextEffect
  {
    get => GetElement(ref _FillTextEffect, GetBackstageObject(), typeof(DXO10W.FillTextEffect));
    set => SetProperty(ref _FillTextEffect, value);
  }
  private DMWD.FillTextEffect? _FillTextEffect;

  /// <summary>
  /// 3D scene properties (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Scene3D))]
  public DMWD.Scene3D? Scene3D
  {
    get => GetElement(ref _Scene3D, GetBackstageObject(), typeof(DXO10W.Scene3D));
    set => SetProperty(ref _Scene3D, value);
  }
  private DMWD.Scene3D? _Scene3D;

  /// <summary>
  /// 3D text properties (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Properties3D))]
  public DMWD.Properties3D? Properties3D
  {
    get => GetElement(ref _Properties3D, GetBackstageObject(), typeof(DXO10W.Properties3D));
    set => SetProperty(ref _Properties3D, value);
  }
  private DMWD.Properties3D? _Properties3D;

  /// <summary>
  /// OpenType ligatures setting (Office 2010+), controls which ligatures are used in OpenType fonts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Ligatures))]
  public Ligatures? Ligatures
  {
    get => GetElement(ref _Ligatures, GetBackstageObject(), typeof(DXO10W.Ligatures));
    set => SetProperty(ref _Ligatures, value);
  }
  private Ligatures? _Ligatures;

  /// <summary>
  /// Number form for OpenType fonts (Office 2010+), specifies lining or old-style numerals.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.NumberingFormat))]
  public NumberForm? NumberingFormat
  {
    get => GetElement(ref _NumberingFormat, GetBackstageObject(), typeof(DXO10W.NumberingFormat));
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberForm? _NumberingFormat;

  /// <summary>
  /// Number spacing for OpenType fonts (Office 2010+), specifies proportional or tabular spacing for numbers.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.NumberSpacing))]
  public NumberSpacing? NumberSpacing
  {
    get => GetElement(ref _NumberSpacing, GetBackstageObject(), typeof(DXO10W.NumberSpacing));
    set => SetProperty(ref _NumberSpacing, value);
  }
  private NumberSpacing? _NumberSpacing;

  /// <summary>
  /// Stylistic sets collection (Office 2010+), OpenType fonts may include alternate glyph sets.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.StylisticSets))]
  public StylisticSets? StylisticSets
  {
    get => GetElement(ref _StylisticSets, GetBackstageObject(), typeof(DXO10W.StylisticSets));
    set => SetProperty(ref _StylisticSets, value);
  }
  private StylisticSets? _StylisticSets;

  /// <summary>
  /// Indicates whether to use contextual alternates (Office 2010+), adjusts glyphs based on surrounding characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ContextualAlternatives))]
  public Boolean? ContextualAlternatives
  {
    get => GetElement(ref _ContextualAlternatives, GetBackstageObject(), typeof(DXO10W.ContextualAlternatives));
    set => SetProperty(ref _ContextualAlternatives, value);
  }
  private Boolean? _ContextualAlternatives;

  /// <summary>
  /// Run properties change tracking information, records the previous state of run properties when changes are tracked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunPropertiesChange))]
  public RunPropertiesChange? RunPropertiesChange
  {
    get => GetElement(ref _RunPropertiesChange, GetBackstageObject(), typeof(DXW.RunPropertiesChange));
    set => SetProperty(ref _RunPropertiesChange, value);
  }
  private RunPropertiesChange? _RunPropertiesChange;
}
