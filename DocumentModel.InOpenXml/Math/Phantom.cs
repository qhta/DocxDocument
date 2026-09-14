namespace DocumentModel.Math;

/// <summary>
///   This element specifies the phantom object. This object has two primary uses: 
///   adding the spacing of the phantom base element e without displaying that base; 
///   and suppressing part of the glyph for spacing considerations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.PhantomProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Phantom))]
[DataContract]
[XmlRoot("Phantom", Namespace = "DocumentModel.Math")]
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
public partial class Phantom: ModelElement<DXM.Phantom>, ICommonMathContent
{
  /// <summary>
  ///   Phantom Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Phantom.PhantomProperties))]
  public PhantomProperties? PhantomProperties
  {
    get => GetProperty<PhantomProperties>(ref _PhantomProperties, GetBackstageObject()?.PhantomProperties);
    set => SetProperty(ref _PhantomProperties, value);
  }
  private PhantomProperties? _PhantomProperties;

  /// <summary>
  ///   Specifies the argument of phantom function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Phantom.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
