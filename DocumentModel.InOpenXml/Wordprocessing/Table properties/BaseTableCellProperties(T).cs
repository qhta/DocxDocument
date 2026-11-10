namespace DocumentModel.Wordprocessing;

/// <summary>
/// Base interface for all TableCellProperties classes.
/// Contains common properties for table cell formatting, including shading, text wrapping, margins, and vertical alignment.
/// </summary>
[OpenXmlType(typeof(DXW.TableCellProperties))]
public partial class BaseTableCellProperties<T>: ModelElement<T>
  where T: DX.OpenXmlCompositeElement
{
  static BaseTableCellProperties()
  {
    TableMeasureOpenXmlConverter.RegisterOpenXmlConversion();
  }

  public HexInt Id { get; set; } = Random.Shared.Next();

  /// <summary>
  /// Shading applied to the table cell, specifying background and pattern formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.Shading))]
  public Shading? Shading
  {
    get => GetProperty(ref _Shading);
    set
    {
      //Debug.WriteLine($"TableProperties {Id} setting shading -> {BackstageObject?.OuterXml}");
      SetProperty(ref _Shading, value);
      //Debug.WriteLine($"TableProperties {Id} shading set -> {BackstageObject?.OuterXml}");
    }
  }

  private Shading? _Shading;

  /// <summary>
  /// Indicates whether text wrapping is disabled for the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.NoWrap))]
  public bool? NoWrap { get => GetProperty(ref _NoWrap); set => SetProperty(ref _NoWrap, value); }
  private bool? _NoWrap;

  /// <summary>
  /// Margins for the table cell, specifying padding on each side.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.TableCellMargin))]
  public TableCellMargin? TableCellMargin
  {
    get => GetProperty(ref _TableCellMargin);
    set => SetProperty(ref _TableCellMargin, value);
  }
  private TableCellMargin? _TableCellMargin;

  /// <summary>
  /// Vertical alignment of content within the table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.TableCellVerticalAlignment))]
  public TableVerticalAlignment? TableCellVerticalAlignment
  {
    get => GetProperty(ref _TableCellVerticalAlignment);
    set => SetProperty(ref _TableCellVerticalAlignment, value);
  }
  private TableVerticalAlignment? _TableCellVerticalAlignment;
}

/// <summary>
/// Concrete implementation of BaseTableCellProperties for the default Open XML SDK TableCellProperties class.
/// </summary>
[DataContract]
[XmlRoot("BaseTableCellProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseTableCellProperties: BaseTableCellProperties<DXW.TableCellProperties> { }