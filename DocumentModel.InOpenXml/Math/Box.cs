namespace DocumentModel.Math;

/// <summary>
///   This element specifies the box object, which is used to group components of an equation or other instance of mathematical text. 
///   A boxed object can (for example) serve as an operator emulator with or without an alignment point, 
///   serve as a line break point, have associated argSz, or be grouped such as not to allow line breaks within. 
///   If boxPr is omitted, all properties will be â€śfalseâ€ť by default.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.BoxProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Box))]
[DataContract]
[XmlRoot("Box", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Base))]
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
public partial class Box: ModelElement<DXM.Box>, ICommonMathContent
{
  /// <summary>
  ///   Specifies properties of box object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Box.BoxProperties))]
  public BoxProperties? BoxProperties
  {
    get => GetProperty<BoxProperties>(ref _BoxProperties, GetBackstageObject()?.BoxProperties);
    set => SetProperty(ref _BoxProperties, value);
  }
  private BoxProperties? _BoxProperties;

  /// <summary>
  ///   Specifies the argument of box function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Box.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
