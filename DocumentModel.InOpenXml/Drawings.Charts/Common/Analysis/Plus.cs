namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Plus.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Plus))]
[DataContract]
[XmlRoot("Plus", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ErrorBars))]
public partial class Plus : PlusMinus<DXDC.Plus>
{
}
