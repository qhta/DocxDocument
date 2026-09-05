namespace DocumentModel.Wordprocessing;

/// <summary>
/// Run Properties class for formatting text runs in WordprocessingML documents.
/// Provides complete control over character-level formatting including font name, size, style, color, spacing, effects, and advanced typography features.
/// Corresponds to the DocumentFormat.OpenXml.Wordprocessing.RunProperties class and contains all properties for comprehensive run formatting.
/// </summary>
[OpenXmlType(typeof(DXW.RunProperties))]
[DataContract]
[XmlRoot("RunProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class RunProperties: BaseRunProperties<DXW.RunProperties>
{
  /// <summary>
  /// Run style identifier, referencing a style defined in the document's styles part.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunStyle))]
  public string? RunStyle
  {
    get => GetElement<string?, DXW.RunStyle>(ref _RunStyle, GetBackstageElement());
    set => UpdateStringField(ref _RunStyle, value, nameof(RunStyle));
  }

  private string? _RunStyle;

  /// <summary>
  /// Highlight color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Highlight))]
  public HighlightColors? Highlight
  {
    get => GetElement<HighlightColors?, DXW.Highlight>(ref _Highlight, GetBackstageElement());
    set => UpdateField(ref _Highlight, value, nameof(Highlight));
  }

  private HighlightColors? _Highlight;

  /// <summary>
  /// Indicates whether text direction is right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RightToLeftText))]
  public bool? RightToLeftText
  {
    get => GetElement<bool?, DXW.RightToLeftText>(ref _RightToLeftText, GetBackstageElement());
    set => UpdateField(ref _RightToLeftText, value, nameof(RightToLeftText));
  }

  private bool? _RightToLeftText;

  /// <summary>
  /// Indicates whether text uses complex script formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ComplexScript))]
  public bool? ComplexScript
  {
    get => GetElement<bool?, DXW.ComplexScript>(ref _ComplexScript, GetBackstageElement());
    set => UpdateField(ref _ComplexScript, value, nameof(ComplexScript));
  }

  private bool? _ComplexScript;

  /// <summary>
  /// Glow effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Glow))]
  public DMWD.Glow? Glow
  {
    get => GetElement<DMWD.Glow?, DXO10W.Glow>(ref _Glow, GetBackstageElement());
    set => UpdateField(ref _Glow, value, nameof(Glow));
  }

  private DMWD.Glow? _Glow;

  /// <summary>
  /// Shadow effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Shadow))]
  public DMWD.Shadow? Shadow
  {
    get => GetElement<DMWD.Shadow?, DXW.Shadow>(ref _Shadow, GetBackstageElement());
    set => UpdateField(ref _Shadow, value, nameof(Shadow));
  }

  private DMWD.Shadow? _Shadow;

  /// <summary>
  /// Reflection effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Reflection))]
  public DMWD.Reflection? Reflection
  {
    get => GetElement<DMWD.Reflection?, DXO10W.Reflection>(ref _Reflection, GetBackstageElement());
    set => UpdateField(ref _Reflection, value, nameof(Reflection));
  }

  private DMWD.Reflection? _Reflection;

  /// <summary>
  /// Text outline effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.TextOutlineEffect))]
  public DMWD.TextOutlineEffect? TextOutlineEffect
  {
    get => GetElement<DMWD.TextOutlineEffect?, DXO10W.TextOutlineEffect>(ref _TextOutlineEffect, GetBackstageElement());
    set => UpdateField(ref _TextOutlineEffect, value, nameof(TextOutlineEffect));
  }

  private DMWD.TextOutlineEffect? _TextOutlineEffect;

  /// <summary>
  /// Text fill effect (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.FillTextEffect))]
  public DMWD.FillTextEffect? FillTextEffect
  {
    get => GetElement<DMWD.FillTextEffect?, DXO10W.FillTextEffect>(ref _FillTextEffect, GetBackstageElement());
    set => UpdateField(ref _FillTextEffect, value, nameof(FillTextEffect));
  }

  private DMWD.FillTextEffect? _FillTextEffect;

  /// <summary>
  /// 3D scene properties (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Scene3D))]
  public DMWD.Scene3D? Scene3D
  {
    get => GetElement<DMWD.Scene3D?, DXO10W.Scene3D>(ref _Scene3D, GetBackstageElement());
    set => UpdateField(ref _Scene3D, value, nameof(Scene3D));
  }

  private DMWD.Scene3D? _Scene3D;

  /// <summary>
  /// 3D text properties (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Properties3D))]
  public DMWD.Properties3D? Properties3D
  {
    get => GetElement<DMWD.Properties3D?, DXO10W.Properties3D>(ref _Properties3D, GetBackstageElement());
    set => UpdateField(ref _Properties3D, value, nameof(Properties3D));
  }

  private DMWD.Properties3D? _Properties3D;

  /// <summary>
  /// OpenType ligatures setting (Office 2010+), controls which ligatures are used in OpenType fonts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.Ligatures))]
  public Ligatures? Ligatures
  {
    get => GetElement<Ligatures?, DXO10W.Ligatures>(ref _Ligatures, GetBackstageElement());
    set => UpdateField(ref _Ligatures, value, nameof(Ligatures));
  }

  private Ligatures? _Ligatures;

  /// <summary>
  /// Number form for OpenType fonts (Office 2010+), specifies lining or old-style numerals.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.NumberingFormat))]
  public NumberForm? NumberingFormat
  {
    get => GetElement<NumberForm?, DXO10W.NumberingFormat>(ref _NumberingFormat, GetBackstageElement());
    set => UpdateField(ref _NumberingFormat, value, nameof(NumberingFormat));
  }

  private NumberForm? _NumberingFormat;

  /// <summary>
  /// Number spacing for OpenType fonts (Office 2010+), specifies proportional or tabular spacing for numbers.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.NumberSpacing))]
  public NumberSpacing? NumberSpacing
  {
    get => GetElement<NumberSpacing?, DXO10W.NumberSpacing>(ref _NumberSpacing, GetBackstageElement());
    set => UpdateField(ref _NumberSpacing, value, nameof(NumberSpacing));
  }

  private NumberSpacing? _NumberSpacing;

  /// <summary>
  /// Stylistic sets collection (Office 2010+), OpenType fonts may include alternate glyph sets.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.StylisticSets))]
  public StylisticSets? StylisticSets
  {
    get => GetElement<StylisticSets?, DXO10W.StylisticSets>(ref _StylisticSets, GetBackstageElement());
    set => UpdateField(ref _StylisticSets, value, nameof(StylisticSets));
  }

  private StylisticSets? _StylisticSets;

  /// <summary>
  /// Indicates whether to use contextual alternates (Office 2010+), adjusts glyphs based on surrounding characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ContextualAlternatives))]
  public Boolean? ContextualAlternatives
  {
    get => GetElement<Boolean?, DXO10W.ContextualAlternatives>(ref _ContextualAlternatives, GetBackstageElement());
    set => UpdateField(ref _ContextualAlternatives, value, nameof(ContextualAlternatives));
  }

  private Boolean? _ContextualAlternatives;

  /// <summary>
  /// Run properties change tracking information, records the previous state of run properties when changes are tracked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunPropertiesChange))]
  public RunPropertiesChange? RunPropertiesChange
  {
    get => GetElement<RunPropertiesChange?, DXW.RunPropertiesChange>(ref _RunPropertiesChange, GetBackstageElement());
    set => UpdateField(ref _RunPropertiesChange, value, nameof(RunPropertiesChange));
  }

  private RunPropertiesChange? _RunPropertiesChange;
}