namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the math run r.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Break</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.RunProperties))]
[DataContract]
[XmlRoot("RunProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Run))]
public partial class RunProperties: ModelElement<DXM.RunProperties>
{
  /// <summary>
  ///   Specifies that the characters in the run are literal; that is, they are to be interpreted literally 
  ///   and not be built up based on any implied mathematical meaning. 
  ///   This is especially useful for operators or other special characters that signal a need for build up to an OMML reader. 
  ///   These characters are often encountered during a given instance of mathematical text 
  ///   when presented in a1-dimensional linear format, such as the linear format defined by Unicode Technical Note #28 (Sargent 2006).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.RunProperties.Literal))]
  public bool? Literal
  {
    get => GetProperty<bool>(ref _Literal, GetBackstageObject()?.Literal);
    set => SetProperty(ref _Literal, value);
  }
  private bool? _Literal;

  /// <summary>
  ///   Specifies that the run is normal text, i.e., math italics and math spacing are not applied. 
  ///   In a normal text run, no characters will trigger reformatting of a linear expression into a two-dimensional expression.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.NormalText))]
  public bool? NormalText
  {
    get => GetElement<bool?, DXM.NormalText>(ref _NormalText, GetBackstageObject());
    set => SetProperty(ref _NormalText, value);
  }
  private bool? _NormalText;

  /// <summary>
  ///  Describes the script applied to the characters in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.Script))]
  public RunScript? Script
  {
    get => GetElement<RunScript?, DXM.Script>(ref _Script, GetBackstageObject());
    set => SetProperty(ref _Script, value);
  }
  private RunScript? _Script;

  /// <summary>
  /// Describes the font style applied to the characters in the run. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.Style))]
  public RunStyle? Style
  {
    get => GetElement<RunStyle?, DXM.Style>(ref _Style, GetBackstageObject());
    set => SetProperty(ref _Style, value);
  }
  private RunStyle? _Style;

  /// <summary>
  /// Specifies whether there is a line break at the start of a run, or at the start of the Box object, 
  /// such that the line wraps at the start of the run or box object. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.Break))]
  public Break? Break
  {
    get => GetElement<Break?, DXM.Break>(ref _Break, GetBackstageObject());
    set => SetProperty(ref _Break, value);
  }
  private Break? _Break;

  /// <summary>
  /// Specifies the alignment property on the box object. 
  /// It is utilized only when the box is designated as an operator emulator. 
  /// When 1 or true, this operator emulator serves as an alignment point; 
  /// that is, designated alignment points in other equations can be aligned with it.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.Alignment))]
  public bool? Alignment
  {
    get => GetElement<bool?, DXM.Alignment>(ref _Alignment, GetBackstageObject());
    set => SetProperty(ref _Alignment, value);
  }
  private bool? _Alignment;
}
