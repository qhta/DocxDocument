namespace DocumentModel.Vml;
/// <summary>
///   Defines the Formulas Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Formula</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.Formulas))]
[DataContract]
[XmlRoot("Formulas", Namespace = "DocumentModel.Vml")]
public class Formulas : ModelElementCollection<Formula, DXV.Formulas, DXV.Formula>
{
}
