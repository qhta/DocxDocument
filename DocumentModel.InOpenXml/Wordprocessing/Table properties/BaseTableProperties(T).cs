namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base class for all TableProperties classes.
/// Contains common properties for table formatting, including alignment, indentation, cell margins, cell spacing, borders, and shading.
/// </summary>
[OpenXmlType(typeof(DXW.TableProperties))]
public partial class BaseTableProperties<T> : ModelElement<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Table alignment, specifying horizontal justification of the table within the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableJustification))]
  public TableRowAlignment? TableJustification
  {
    get => GetProperty(ref _TableJustification, GetBackstageElement(),"TableJustification");
    set => UpdateField(ref _TableJustification, value);
  }
  private TableRowAlignment? _TableJustification;

  /// <summary>
  /// Table indent from leading margin, specifying the distance from the document margin to the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableIndentation))]
  public TableMeasure? TableIndentation
  {
    get => GetProperty(ref _TableIndentation, GetBackstageElement(),"TableIndentation");
    set => UpdateField(ref _TableIndentation, value);
  }
  private TableMeasure? _TableIndentation;

  /// <summary>
  /// Default cell margin for the table, specifying padding for all table cells.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellSpacing))]
  public TableCellMargin? DefaultTableCellMargin
  {
    get => GetElement<TableCellMargin?, DXW.TableCellSpacing>(ref _DefaultTableCellMargin, GetBackstageElement());
    set => UpdateField(ref _DefaultTableCellMargin, value);
  }
  private TableCellMargin? _DefaultTableCellMargin;

  /// <summary>
  /// Cell spacing for the table, specifying the space between adjacent cells.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableCellSpacing))]
  public TableMeasure? TableCellSpacing
  {
    get => GetProperty(ref _TableCellSpacing, GetBackstageElement(),"TableCellSpacing");
    set => UpdateField(ref _TableCellSpacing, value);
  }
  private TableMeasure? _TableCellSpacing;

  /// <summary>
  /// Borders for the table, specifying line style, color, and width for table edges.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableBorders))]
  public TableBorders? TableBorders
  {
    get => GetProperty(ref _TableBorders, GetBackstageElement(),"TableBorders");
    set => UpdateField(ref _TableBorders, value);
  }
  private TableBorders? _TableBorders;

  /// <summary>
  /// Shading applied to the table, specifying background and pattern formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.Shading))]
  public Shading? Shading
  {
    get => GetProperty(ref _Shading, GetBackstageElement(),"Shading");
    set => UpdateField(ref _Shading, value);
  }
  private Shading? _Shading;
}

/// <summary>
/// Concrete class of BaseTableProperties for the Open XML SDK TableProperties element.
/// </summary>
[DataContract]
[XmlRoot("BaseTableProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseTableProperties : BaseTableProperties<DXW.TableProperties>
{
  /// <summary>
  /// Initializes a new instance of the BaseTableProperties class.
  /// </summary>
  public BaseTableProperties() : base()
  {
  }
}