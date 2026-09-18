namespace DocumentModel.Wordprocessing;

/// <summary>
/// Extended base interface for run properties, containing additional character-level formatting properties not applied to <see cref = "BaseRunProperties{T}"/>.
/// Includes support for complex script, right-to-left text, highlighting, OpenType features, and Office 2010+ advanced effects.
/// </summary>
[OpenXmlType(typeof(DXW.RunProperties))]
public partial class ExtBaseRunProperties<T>: BaseRunProperties<T>
  where T: DX.OpenXmlCompositeElement
{
  public bool BreakTest;

  /// <summary>
  /// GroupStyle ID of the character style used to format the contents of this paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunStyle))]
  public string? RunStyle
  {
    get
    {
      if (BreakTest)
        Debug.Assert(true);
      return GetElement(ref _RunStyle, GetBackstageObject(), typeof(DXW.RunStyle));
    }
    set => SetProperty(ref _RunStyle, value);
  }
  private string? _RunStyle;

  /// <summary>
  /// Indicates whether the run contents are treated as complex script text regardless of Unicode values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.ComplexScript))]
  public bool? ComplexScript
  {
    get => GetProperty(ref _ComplexScript, GetBackstageObject(), "ComplexScript");
    set => SetProperty(ref _ComplexScript, value);
  }
  private bool? _ComplexScript;

  /// <summary>
  /// Indicates whether the run contents have right-to-left characteristics.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.RightToLeftText))]
  public bool? RightToLeftText
  {
    get => GetProperty(ref _RightToLeftText, GetBackstageObject(), "RightToLeftText");
    set => SetProperty(ref _RightToLeftText, value);
  }
  private bool? _RightToLeftText;

  /// <summary>
  /// Highlighting color applied as a background behind the run contents. Supersedes shading when displayed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Highlight))]
  public HighlightColors? Highlight
  {
    get => GetProperty(ref _Highlight, GetBackstageObject(), "Highlight");
    set => SetProperty(ref _Highlight, value);
  }
  private HighlightColors? _Highlight;

  /// <summary>
  /// Glow effect, a colored, blurred outline added outside the edges of text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Glow))]
  public DMWD.Glow? Glow
  {
    get => GetProperty(ref _Glow, GetBackstageObject(), "Glow");
    set => SetProperty(ref _Glow, value);
  }
  private DMWD.Glow? _Glow;

  /// <summary>
  /// Shadow effect for the run (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Shadow14))]
  public DMWD.Shadow? Shadow14
  {
    get => GetProperty(ref _Shadow14, GetBackstageObject(), "Shadow14");
    set => SetProperty(ref _Shadow14, value);
  }
  private DMWD.Shadow? _Shadow14;

  /// <summary>
  /// 3-D reflection properties for the run (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Reflection))]
  public DMWD.Reflection? Reflection
  {
    get => GetProperty(ref _Reflection, GetBackstageObject(), "Reflection");
    set => SetProperty(ref _Reflection, value);
  }
  private DMWD.Reflection? _Reflection;

  /// <summary>
  /// Text outline effect for the run (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.TextOutlineEffect))]
  public DMWD.TextOutlineEffect? TextOutlineEffect
  {
    get => GetProperty(ref _TextOutlineEffect, GetBackstageObject(), "TextOutlineEffect");
    set => SetProperty(ref _TextOutlineEffect, value);
  }
  private DMWD.TextOutlineEffect? _TextOutlineEffect;

  /// <summary>
  /// Text fill effect for the run (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.FillTextEffect))]
  public DMWD.FillTextEffect? FillTextEffect
  {
    get => GetProperty(ref _FillTextEffect, GetBackstageObject(), "FillTextEffect");
    set => SetProperty(ref _FillTextEffect, value);
  }
  private DMWD.FillTextEffect? _FillTextEffect;

  /// <summary>
  /// 3D scene properties for the run (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Scene3D))]
  public DMWD.Scene3D? Scene3D
  {
    get => GetProperty(ref _Scene3D, GetBackstageObject(), "Scene3D");
    set => SetProperty(ref _Scene3D, value);
  }
  private DMWD.Scene3D? _Scene3D;

  /// <summary>
  /// 3D text properties for the run (Office 2010+).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Properties3D))]
  public DMWD.Properties3D? Properties3D
  {
    get => GetProperty(ref _Properties3D, GetBackstageObject(), "Properties3D");
    set => SetProperty(ref _Properties3D, value);
  }
  private DMWD.Properties3D? _Properties3D;

  /// <summary>
  /// Indicates whether to display characters using contextual alternates according to OpenType TextFormat specification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.ContextualAlternatives))]
  public Boolean? ContextualAlternatives
  {
    get => GetProperty(ref _ContextualAlternatives, GetBackstageObject(), "ContextualAlternatives");
    set => SetProperty(ref _ContextualAlternatives, value);
  }
  private Boolean? _ContextualAlternatives;

  /// <summary>
  /// Specifies which kinds of ligatures to use when displaying the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.Ligatures))]
  public Ligatures? Ligatures
  {
    get => GetProperty(ref _Ligatures, GetBackstageObject(), "Ligatures");
    set => SetProperty(ref _Ligatures, value);
  }
  private Ligatures? _Ligatures;

  /// <summary>
  /// Number form for OpenType fonts, specifies lining or old-style numerals.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.NumberingFormat))]
  public NumberForm? NumberingFormat
  {
    get => GetProperty(ref _NumberingFormat, GetBackstageObject(), "NumberingFormat");
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberForm? _NumberingFormat;

  /// <summary>
  /// Number spacing for OpenType fonts, specifies proportional or tabular spacing for numbers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.NumberSpacing))]
  public NumberSpacing? NumberSpacing
  {
    get => GetProperty(ref _NumberSpacing, GetBackstageObject(), "NumberSpacing");
    set => SetProperty(ref _NumberSpacing, value);
  }
  private NumberSpacing? _NumberSpacing;

  /// <summary>
  /// Stylistic sets collection for OpenType fonts, enabling alternate glyph sets.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunProperties.StylisticSets))]
  public StylisticSets? StylisticSets
  {
    get => GetProperty(ref _StylisticSets, GetBackstageObject(), "StylisticSets");
    set => SetProperty(ref _StylisticSets, value);
  }
  private StylisticSets? _StylisticSets;
}