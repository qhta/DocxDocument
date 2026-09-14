namespace DocumentModel.Math;

/// <summary>
///   This element specifies the Group-Character object, consisting of a character drawn above or below text, 
///   often with the purpose of visually grouping items.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.GroupCharProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.GroupChar))]
[DataContract]
[XmlRoot("GroupChar", Namespace = "DocumentModel.Math")]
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
public partial class GroupChar: ModelElement<DXM.GroupChar>, ICommonMathContent
{
  /// <summary>
  ///   Group-Character Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupChar.GroupCharProperties))]
  public GroupCharProperties? GroupCharProperties
  {
    get => GetProperty<GroupCharProperties>(ref _GroupCharProperties, GetBackstageObject()?.GroupCharProperties);
    set => SetProperty(ref _GroupCharProperties, value);
  }
  private GroupCharProperties? _GroupCharProperties;

  /// <summary>
  ///   Specifies the argument of group char.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.GroupChar.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
