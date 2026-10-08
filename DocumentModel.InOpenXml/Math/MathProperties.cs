namespace DocumentModel.Math;
/// <summary>
///   This element specifies the document-level properties for all math in the document.
/// </summary>
[OpenXmlType(typeof(DXM.MathProperties))]
[DataContract]
[XmlRoot("MathProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMW.DocumentSettings))]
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
  ///   If this element is omitted, font substitution (Â§17.8.2) should be used 
  ///   to determine the most appropriate font for use throughout the document.  
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.MathFont), Order = 0)]
  public string? Typeface { get => GetProperty(ref _typeface); set => SetProperty(ref _typeface, value); }

  private string? _typeface;
  /// <summary>
  ///   This element specifies how binary operators are treated when they coincide with a line break. 
  ///   If this element is omitted, the line break occurs before the binary operator. 
  ///   That is, the binary operator is the first element on the wrapped line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.BreakBinary), Order = 1)]
  public BreakBinaryOperator? BreakBinary { get => GetProperty(ref _BreakBinary); set => SetProperty(ref _BreakBinary, value); }

  private BreakBinaryOperator? _BreakBinary;
  /// <summary>
  ///   Specifies how the subtraction operator is treated when it coincides with a line break, 
  ///   when brkBin is set to repeat. 
  ///   If this element is omitted, the subtraction operator is repeated before and after the break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.BreakBinarySubtraction), Order = 2)]
  public BreakBinarySubtraction? BreakBinarySubtraction { get => GetProperty(ref _BreakBinarySubtraction); set => SetProperty(ref _BreakBinarySubtraction, value); }

  private BreakBinarySubtraction? _BreakBinarySubtraction;
  /// <summary>
  ///   Specifies a reduced fraction size display math, such that the numerator and denominator 
  ///   are written in script size instead of at the size of regular text.
  ///   When the element is absent, the default value of the option is 0 meaning that this option is not applied.  
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this option is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.SmallFraction), Order = 3)]
  public bool? SmallFraction { get => GetProperty(ref _SmallFraction); set => SetProperty(ref _SmallFraction, value); }

  private bool? _SmallFraction;
  /// <summary>
  ///   Specifies the document-level property to overwrite paragraph settings for mathematical text. 
  ///   When omitted, this element is set to 1 or true and special math settings are applied. 
  ///   Whether the element is absent or present without the val attribute, 
  ///   the default of the val attribute is 1 meaning that this option is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.DisplayDefaults), Order = 4)]
  public bool? DisplayDefaults { get => GetProperty(ref _DisplayDefaults); set => SetProperty(ref _DisplayDefaults, value); }

  private bool? _DisplayDefaults;
  /// <summary>
  ///   Specifies the left margin for math, in twips. If this element is omitted, no left margin is used. 
  ///   In other words, when the element is absent, the default value of the option is 0.  
  ///   When the element is present and the val attribute is absent, the default of the val attribute is 1440 (or 1 inch). 
  ///   Math margins are added to the paragraph settings for margins. 
  ///   If the sum of lMargin and rMargin exceed the width available, lMargin should be ignored. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.LeftMargin), Order = 5)]
  public Twips? LeftMargin { get => GetProperty(ref _LeftMargin); set => SetProperty(ref _LeftMargin, value); }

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
  [OpenXmlElement(typeof(DXM.RightMargin), Order = 6)]
  public Twips? RightMargin { get => GetProperty(ref _RightMargin); set => SetProperty(ref _RightMargin, value); }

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
  [OpenXmlElement(typeof(DXM.DefaultJustification), Order = 7)]
  public MathJustification? DefaultJustification { get => GetProperty(ref _DefaultJustification); set => SetProperty(ref _DefaultJustification, value); }

  private MathJustification? _DefaultJustification;
  /// <summary>
  ///   Specifies the spacing before a math paragraph, in twips. 
  ///   If this element is omitted, no spacing is applied before the paragraph. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.PreSpacing), Order = 8)]
  public Twips? PreSpacing { get => GetProperty(ref _PreSpacing); set => SetProperty(ref _PreSpacing, value); }

  private Twips? _PreSpacing;
  /// <summary>
  ///   Specifies the spacing after a math paragraph, in twips. 
  ///   If this element is omitted, no spacing is applied after the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.PostSpacing), Order = 9)]
  public Twips? PostSpacing { get => GetProperty(ref _PostSpacing); set => SetProperty(ref _PostSpacing, value); }

  private Twips? _PostSpacing;
  /// <summary>
  ///   Specifies spacing between equations, expressions, or other instances of mathematical text within a display math paragraph, in twips.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.InterSpacing), Order = 10)]
  public Twips? InterSpacing { get => GetProperty(ref _InterSpacing); set => SetProperty(ref _InterSpacing, value); }

  private Twips? _InterSpacing;
  /// <summary>
  ///   Specifies the spacing between adjacent display math paragraphs, in twips. 
  ///   If this element is omitted, no spacing is applied between adjacent math paragraphs..
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.IntraSpacing), Order = 11)]
  public Twips? IntraSpacing { get => GetProperty(ref _IntraSpacing); set => SetProperty(ref _IntraSpacing, value); }

  private Twips? _IntraSpacing;
  /// <summary>
  ///   Specifies the indent of the wrapped line of an instance of mathematical text. 
  ///   The line or lines of a wrapped instance of mathematical text after the line break 
  ///   can either be indented by a specified amount from the left margin, or right aligned. 
  ///   The default indent is 1". In other words, whether the element is absent or present without the val attribute, 
  ///   the default of the val attribute is 1440 twips (or 1 inch). 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.WrapIndent), Order = 12)]
  public Twips? WrapIndent
  {
    get => GetProperty(ref _WrapIndent);
    set
    {
      if (WrapRight != null)
        WrapRight = null;
      SetProperty(ref _WrapIndent, value);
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
  [OpenXmlElement(typeof(DXM.WrapRight), Order = 13)]
  public bool? WrapRight
  {
    get => GetProperty(ref _WrapRight);
    set
    {
      if (WrapIndent != null)
        WrapIndent = null;
      SetProperty(ref _WrapRight, value);
    }
  }

  private bool? _WrapRight;
  /// <summary>
  ///   Specifies the document setting for the default placement of integral limits, 
  ///   when converted from a linear form to a two-dimensional output (professional form). 
  ///   Limits can be either centered above and below the integral, or positioned just to the right of the operator.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.IntegralLimitLocation), Order = 14)]
  public LimitLocation? IntegralLimitLocation { get => GetProperty(ref _IntegralLimitLocation); set => SetProperty(ref _IntegralLimitLocation, value); }

  private LimitLocation? _IntegralLimitLocation;
  /// <summary>
  ///   Specifies the location of limits in n-ary operators. 
  ///   Limits can be either centered above and below the n-ary operator, or positioned just to the right of the operator.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.NaryLimitLocation), Order = 15)]
  public LimitLocation? NaryLimitLocation { get => GetProperty(ref _NaryLimitLocation); set => SetProperty(ref _NaryLimitLocation, value); }

  private LimitLocation? _NaryLimitLocation;
}