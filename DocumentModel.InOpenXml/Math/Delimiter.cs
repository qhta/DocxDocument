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
public partial class Delimiter: ModelElement<DXM.Delimiter> //, IElementCollection<Argument>, ICommonMathContent
{
  /// <summary>
  ///   Specifies Delimiter object properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Delimiter.DelimiterProperties))]
  public DelimiterProperties? DelimiterProperties
  {
    get => GetProperty<DelimiterProperties>(ref _DelimiterProperties, GetBackstageObject()?.DelimiterProperties);
    set => SetProperty(ref _DelimiterProperties, value);
  }
  private DelimiterProperties? _DelimiterProperties;
}
