namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Minus.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Minus))]
[DataContract]
[XmlRoot("Minus", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ErrorBars))]
public partial class Minus : PlusMinus<DXDC.Minus>
{
}
