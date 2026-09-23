namespace DocumentModel.Math;

/// <summary>
///   This element specifies the delimiter object, consisting of opening and closing delimiters 
///   (such as parentheses, braces, brackets, and vertical bars), and an element contained inside. 
///   The delimiter may have more than one element, with a designated separator character between each element. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.DelimiterProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Delimiter))]
[DataContract]
[XmlRoot("Delimiter", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Argument))]
[ChildOf(typeof(Degree))]
[ChildOf(typeof(Denominator))]
[ChildOf(typeof(FunctionName))]
[ChildOf(typeof(Limit))]
[ChildOf(typeof(Numerator))]
[ChildOf(typeof(OfficeMath))]
[ChildOf(typeof(SubArgument))]
[ChildOf(typeof(SuperArgument))]
[ChildOf(typeof(DMW.BidirectionalEmbedding))]
[ChildOf(typeof(DMW.BidirectionalOverride))]
[ChildOf(typeof(DMW.Hyperlink))]
[ChildOf(typeof(DMW.HyperlinkRuby))]
[ChildOf(typeof(DMW.Paragraph))]
[ChildOf(typeof(DMW.RubyBase))]
[ChildOf(typeof(DMW.RunTrackChangeType))]
[ChildOf(typeof(DMW.SimpleField))]
[ChildOf(typeof(DMW.SimpleFieldRuby))]
public partial class Delimiter: ModelElement<DXM.Delimiter> //, IElementCollection<Argument>, ICommonMathContent
{
  /// <summary>
  ///   Specifies Delimiter object properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Delimiter.DelimiterProperties))]
  public DelimiterProperties? DelimiterProperties
  {
    get => GetProperty(ref _DelimiterProperties);
    set => SetProperty(ref _DelimiterProperties, value);
  }
  private DelimiterProperties? _DelimiterProperties;

  /// <summary>
  ///  Specifies the argument object contained within the delimiter.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.Base))]
  public Argument? Argument
  {
    get => GetProperty(ref _Argument);
    set => SetProperty(ref _Argument, value);
  }
  private Argument? _Argument;
}

