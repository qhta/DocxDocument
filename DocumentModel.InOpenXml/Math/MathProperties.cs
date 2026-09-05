namespace DocumentModel.Math;

/// <summary>
///   This element specifies the document-level properties for all math in the document.
/// </summary>
[OpenXmlType(typeof(DXM.MathProperties))]
[DataContract]
[XmlRoot("MathProperties", Namespace = "DocumentModel.Math")]
public partial class MathProperties : ModelElement<DXM.MathProperties>
{
  /// <summary>
  /// Known properties that can be set in MathProperties.
  /// </summary>
  public static KnownProperties KnownProperties
  {
    get
    {
      if (_KnownProperties == null)
        _KnownProperties = new KnownProperties(typeof(MathProperties));
      return _KnownProperties;
    }
  }
  private static KnownProperties? _KnownProperties;

  /// <summary>
  ///   Specifies the default math font to be used in the document. 
  ///   If this element is omitted, font substitution (§17.8.2) should be used 
  ///   to determine the most appropriate font for use throughout the document.  
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.MathFont))]
  public string? Typeface
  {
    get => GetElement<string, DXM.MathFont>(ref _typeface, GetBackstageElement());
    set => UpdateStringField(ref _typeface, value, nameof(Typeface));
  }
  private string? _typeface;

  /// <summary>
  ///   This element specifies how binary operators are treated when they coincide with a line break. 
  ///   If this element is omitted, the line break occurs before the binary operator. 
  ///   That is, the binary operator is the first element on the wrapped line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.BreakBinary))]
  public BreakBinaryOperator? BreakBinary
  {
    get => GetElement<BreakBinaryOperator?, DXM.BreakBinary>(ref _BreakBinary, GetBackstageElement());
    set => UpdateField(ref _BreakBinary, value, nameof(BreakBinary));
  }
  private BreakBinaryOperator? _BreakBinary;

  /// <summary>
  ///   Specifies how the subtraction operator is treated when it coincides with a line break, 
  ///   when brkBin is set to repeat. 
  ///   If this element is omitted, the subtraction operator is repeated before and after the break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.BreakBinarySubtraction))]
  public BreakBinarySubtraction? BreakBinarySubtraction
  {
    get => GetElement<BreakBinarySubtraction?, DXM.BreakBinarySubtraction>(ref _BreakBinarySubtraction, GetBackstageElement());
    set => UpdateField(ref _BreakBinarySubtraction, value, nameof(BreakBinarySubtraction));
  }
  private BreakBinarySubtraction? _BreakBinarySubtraction;

  /// <summary>
  ///   Specifies a reduced fraction size display math, such that the numerator and denominator 
  ///   are written in script size instead of at the size of regular text.
  ///   When the element is absent, the default value of the option is 0 meaning that this option is not applied.  
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this option is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.SmallFraction))]
  public bool? SmallFraction
  {
    get => GetElement<bool?, DXM.SmallFraction>(ref _SmallFraction, GetBackstageElement());
    set => UpdateField(ref _SmallFraction, value, nameof(SmallFraction));
  }
  private bool? _SmallFraction;

  /// <summary>
  ///   Specifies the document-level property to overwrite paragraph settings for mathematical text. 
  ///   When omitted, this element is set to 1 or true and special math settings are applied. 
  ///   Whether the element is absent or present without the val attribute, 
  ///   the default of the val attribute is 1 meaning that this option is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.DisplayDefaults))]
  public bool? DisplayDefaults
  {
    get => GetElement<bool?, DXM.DisplayDefaults>(ref _DisplayDefaults, GetBackstageElement());
    set => UpdateField(ref _DisplayDefaults, value, nameof(DisplayDefaults));
  }
  private bool? _DisplayDefaults;

  /// <summary>
  ///   Specifies the left margin for math, in twips. If this element is omitted, no left margin is used. 
  ///   In other words, when the element is absent, the default value of the option is 0.  
  ///   When the element is present and the val attribute is absent, the default of the val attribute is 1440 (or 1 inch). 
  ///   Math margins are added to the paragraph settings for margins. 
  ///   If the sum of lMargin and rMargin exceed the width available, lMargin should be ignored. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.LeftMargin))]
  public Twips? LeftMargin
  {
    get => GetElement<Twips, DXM.LeftMargin>(ref _LeftMargin, GetBackstageElement());
    set => UpdateField(ref _LeftMargin, value, nameof(LeftMargin));
  }
  private Twips? _LeftMargin;

  /// <summary>
  ///   Specifies the right margin for math, in twips. If this element is omitted, no right margin is used. 
  ///   In other words, when the element is absent, the default value of the option is 0. 
  ///   When the element is present and the val attribute is absent, the default of the val attribute is 1440 (or 1 inch).
  ///   Math margins are added to the paragraph settings for margins. 
  ///   If the sum of lMargin and rMargin exceed the width available, lMargin should be ignored. 
  ///   If rMargin exceeds the width available, a default indent of 1440 twips should be used. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.RightMargin))]
  public Twips? RightMargin
  {
    get => GetElement<Twips, DXM.RightMargin>(ref _RightMargin, GetBackstageElement());
    set => UpdateField(ref _RightMargin, value, nameof(RightMargin));
  }
  private Twips? _RightMargin;

  /// <summary>
  ///   Specifies the default justification of display math, at the document level. 
  ///   Individual instances of mathematical text can overrule the default setting. 
  ///   If this element is omitted, the default justification is centerGroup. 
  ///   Whether the element is absent or present without the val attribute, the default of the val attribute is centerGroup. 
  ///   Display math can be left justified, right justified, centered, or centered as a group. 
  ///   When display math is centered as a group, the mathematical text is left aligned within a block, 
  ///   and the entire block is centered with respect to column margins. 
  ///   If this element is omitted, the mathematical text is centered as a group. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.DefaultJustification))]
  public MathJustification? DefaultJustification
  {
    get => GetElement<MathJustification?, DXM.DefaultJustification>(ref _DefaultJustification, GetBackstageElement());
    set => UpdateField(ref _DefaultJustification, value, nameof(DefaultJustification));
  }
  private MathJustification? _DefaultJustification;

  /// <summary>
  ///   Specifies the spacing before a math paragraph, in twips. 
  ///   If this element is omitted, no spacing is applied before the paragraph. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.PreSpacing))]
  public Twips? PreSpacing
  {
    get => GetElement<Twips, DXM.PreSpacing>(ref _PreSpacing, GetBackstageElement());
    set => UpdateField(ref _PreSpacing, value, nameof(PreSpacing));
  }
  private Twips? _PreSpacing;

  /// <summary>
  ///   Specifies the spacing after a math paragraph, in twips. 
  ///   If this element is omitted, no spacing is applied after the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.PostSpacing))]
  public Twips? PostSpacing
  {
    get => GetElement<Twips, DXM.PostSpacing>(ref _PostSpacing, GetBackstageElement());
    set => UpdateField(ref _PostSpacing, value, nameof(PostSpacing));
  }
  private Twips? _PostSpacing;

  /// <summary>
  ///   Specifies spacing between equations, expressions, or other instances of mathematical text within a display math paragraph, in twips.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.InterSpacing))]
  public Twips? InterSpacing
  {
    get => GetElement<Twips, DXM.InterSpacing>(ref _InterSpacing, GetBackstageElement());
    set => UpdateField(ref _InterSpacing, value, nameof(InterSpacing));
  }
  private Twips? _InterSpacing;

  /// <summary>
  ///   Specifies the spacing between adjacent display math paragraphs, in twips. 
  ///   If this element is omitted, no spacing is applied between adjacent math paragraphs..
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.IntraSpacing))]
  public Twips? IntraSpacing
  {
    get => GetElement<Twips, DXM.IntraSpacing>(ref _IntraSpacing, GetBackstageElement());
    set => UpdateField(ref _IntraSpacing, value, nameof(IntraSpacing));
  }
  private Twips? _IntraSpacing;

  /// <summary>
  ///   Specifies the indent of the wrapped line of an instance of mathematical text. 
  ///   The line or lines of a wrapped instance of mathematical text after the line break 
  ///   can either be indented by a specified amount from the left margin, or right aligned. 
  ///   The default indent is 1". In other words, whether the element is absent or present without the val attribute, 
  ///   the default of the val attribute is 1440 twips (or 1 inch). 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.WrapIndent))]
  public Twips? WrapIndent
  {
    get => _WrapIndent;
    set
    {
      if (WrapRight != null)
        WrapRight = null;
      UpdateField(ref _WrapIndent, value, nameof(WrapIndent));
    }
  }
  private Twips? _WrapIndent;

  /// <summary>
  ///   Specifies the right justification of the wrapped line of an instance of mathematical text. 
  ///   The line or lines of a wrapped instance of mathematical text after the line break 
  ///   can either be indented by a specified amount from the left margin, or right aligned. 
  ///   If this element is present, the continuation is right aligned. 
  ///   When the element is absent, the default value of the option is 0 meaning that this option is not applied. 
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this option is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.WrapRight))]
  public bool? WrapRight
  {
    get => _WrapRight;
    set
    {
      if (WrapIndent != null)
        WrapIndent = null;
      UpdateField(ref _WrapRight, value, nameof(WrapRight));
    }
  }
  private bool? _WrapRight;

  /// <summary>
  ///   Specifies the document setting for the default placement of integral limits, 
  ///   when converted from a linear form to a two-dimensional output (professional form). 
  ///   Limits can be either centered above and below the integral, or positioned just to the right of the operator.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.IntegralLimitLocation))]
  public LimitLocation? IntegralLimitLocation
  {
    get => GetElement<LimitLocation?, DXM.IntegralLimitLocation>(ref _IntegralLimitLocation, GetBackstageElement());
    set => UpdateField(ref _IntegralLimitLocation, value, nameof(IntegralLimitLocation));
  }
  private LimitLocation? _IntegralLimitLocation;

  /// <summary>
  ///   Specifies the location of limits in n-ary operators. 
  ///   Limits can be either centered above and below the n-ary operator, or positioned just to the right of the operator.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.NaryLimitLocation))]
  public LimitLocation? NaryLimitLocation
  {
    get => GetElement<LimitLocation?, DXM.NaryLimitLocation>(ref _NaryLimitLocation, GetBackstageElement());
    set => UpdateField(ref _NaryLimitLocation, value, nameof(NaryLimitLocation));
  }
  private LimitLocation? _NaryLimitLocation;
}