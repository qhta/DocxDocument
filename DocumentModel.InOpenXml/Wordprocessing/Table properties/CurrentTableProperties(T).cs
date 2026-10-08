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
  public TableMeasure? TableWidth { get => GetProperty(ref _TableWidth); set => SetProperty(ref _TableWidth, value); }

  private TableMeasure? _TableWidth;
  /// <summary>
  /// Table layout type, specifying the layout algorithm used for the table (e.g., fixed or auto).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableLayout))]
  public TableLayout? TableLayout { get => GetProperty(ref _TableLayout); set => SetProperty(ref _TableLayout, value); }

  private TableLayout? _TableLayout;
  /// <summary>
  /// Table style conditional formatting settings, controlling the appearance and behavior of table styles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableLook))]
  public TableLook? TableLook { get => GetProperty(ref _TableLook); set => SetProperty(ref _TableLook, value); }

  private TableLook? _TableLook;
}