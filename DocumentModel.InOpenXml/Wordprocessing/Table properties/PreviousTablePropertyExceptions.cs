namespace DocumentModel.Wordprocessing;
/// <summary>
/// Previous table property exceptions interface used in <see cref = "TablePropertyExceptionsChange"/>.
/// Represents the previous version of <see cref = "TablePropertyExceptions"/>, enabling tracking and management of historical table property exception settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLook</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousTablePropertyExceptions))]
[DataContract]
[XmlRoot("PreviousTablePropertyExceptions", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TablePropertyExceptionsChange))]
public partial class PreviousTablePropertyExceptions : CurrentTableProperties<DXW.PreviousTablePropertyExceptions>
{
}
