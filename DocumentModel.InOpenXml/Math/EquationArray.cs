namespace DocumentModel.Math;

/// <summary>
///   This element specifies the Array object (sometimes referred to as "Equation Array", 
///   despite its ability to hold mathematical text other than equations), 
///   an object consisting of one or more equations, expressions, or other mathematical text runs 
///   that can be vertically justified as a unit with respect to surrounding text on the line. 
///   Alignment of multiple points within each run of mathematical text can occur within the array 
///   through the use of align values and spacer values. An align value is an ampersand within the array 
///   which acts as an alignment point (as described in Â§22.1.2.3). A spacer value is an ampersand within the array 
///   which designates where space can be added in order to align the align values on different rows of the array. 
///   Within each argument in the array, every odd ampersand is an align value and every even ampersand is a spacer value 
///   (as well, the beginning of each argument provides an implied spacer value).
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.EquationArrayProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.EquationArray))]
[DataContract]
[XmlRoot("EquationArray", Namespace = "DocumentModel.Math")]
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
public partial class EquationArray: ModelElementWithItems<DXM.EquationArray>, IArgumentCollection, ICommonMathContent
{
  /// <summary>
  ///   Specifies Equation Array properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArray.EquationArrayProperties))]
  public EquationArrayProperties? EquationArrayProperties
  {
    get => GetProperty(ref _EquationArrayProperties);
    set => SetProperty(ref _EquationArrayProperties, value);
  }
  private EquationArrayProperties? _EquationArrayProperties;

  ///// <summary>
  /////   Specifies the base of the equation array.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXM.Base))]
  //public Base? Base
  //{
  //  get => GetProperty(ref _Base);
  //  set => SetProperty(ref _Base, value);
  //}
  //private Base? _Base;
}

