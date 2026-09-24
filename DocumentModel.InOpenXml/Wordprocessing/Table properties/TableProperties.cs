namespace DocumentModel.Wordprocessing;
/// <summary>
///   Specifies the set of table-wide properties applied to the current table.
///   These properties affect the appearance of all rows and cells within the parent table, 
///   but can be overridden by individual table-level exception, row, and cell level properties as defined by each property.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLook</description></item>
/// <item><description>DocumentModel.Wordprocessing.TablePositionProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TablePropertiesChange</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TableProperties))]
[DataContract]
[XmlRoot("TableProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Table))]
public partial class TableProperties : ExtBaseTableProperties<DXW.TableProperties>
{

  /// <summary>
  ///   Revision information for table properties, enabling tracking and management of property changes and historical settings.
  /// </summary>
  public TablePropertiesChange? TablePropertiesChange
  {
    get => GetProperty(ref _TablePropertiesChange);
    set => SetProperty(ref _TablePropertiesChange, value);
  }
  private TablePropertiesChange? _TablePropertiesChange;
}
