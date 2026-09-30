namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies a set of table properties to be applied to the contents of this row in place of the table properties specified in the tblPr element.
/// These properties are typically used in cases involving legacy documents, as well as cases where two existing independent tables are merged, in order to prevent the look of the second table from being superseded by the first table.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLook</description></item>
/// <item><description>DocumentModel.Wordprocessing.TablePropertyExceptionsChange</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TablePropertyExceptions))]
[DataContract]
[XmlRoot("TablePropertyExceptions", Namespace = "DocumentModel.Wordprocessing")]
public partial class TablePropertyExceptions : CurrentTableProperties<DXW.TablePropertyExceptions>
{
  /// <summary>
  /// Revision information for table-level property exceptions, enabling tracking and management of property changes and historical settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePropertyExceptions.TablePropertyExceptionsChange))]
  public TablePropertyExceptionsChange? TablePropertyExceptionsChange
  {
    get => GetProperty(ref _TablePropertyExceptionsChange);
    set => SetProperty(ref _TablePropertyExceptionsChange, value);
  }
  private TablePropertyExceptionsChange? _TablePropertyExceptionsChange;
}
