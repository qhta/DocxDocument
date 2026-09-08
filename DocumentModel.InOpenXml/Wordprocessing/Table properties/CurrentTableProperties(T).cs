namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base interface for current table properties.
/// Contains properties for preferred table width, layout, and conditional formatting settings, enabling advanced configuration and management of table appearance and behavior.
/// </summary>
[OpenXmlType(typeof(DXW.TableProperties))]
public partial class CurrentTableProperties<T> : BaseTableProperties<T> where T : DX.OpenXmlCompositeElement
{
 /// <summary>
 /// Preferred table width, used in table layout algorithms to determine the optimal width of the table.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableWidth))]
 public TableMeasure? TableWidth { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

 /// <summary>
 /// Table layout type, specifying the layout algorithm used for the table (e.g., fixed or auto).
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableLayout))]
 public TableLayout? TableLayout { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

 /// <summary>
 /// Table style conditional formatting settings, controlling the appearance and behavior of table styles.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableLook))]
 public TableLook? TableLook { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}