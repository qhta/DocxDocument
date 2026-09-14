namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the table look settings for a table in a Wordprocessing document.
/// This class provides properties for configuring visual appearance flags, such as row and column banding, header and footer rows, and other style options, enabling advanced table styling and formatting.
/// </summary>
[OpenXmlType(typeof(DXW.TableLook))]
[DataContract]
[XmlRoot("TableLook", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableProperties<>))]
[ChildOf(typeof(CurrentTableProperties<>))]
[ChildOf(typeof(PreviousTableProperties))]
[ChildOf(typeof(PreviousTablePropertyExceptions))]
[ChildOf(typeof(TableProperties))]
[ChildOf(typeof(TablePropertyExceptions))]
public partial class TableLook: ModelElement<DXW.TableLook>
{
  /// <summary>
  /// Hexadecimal value representing the table look settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.Val))]
  public HexChar? Val
  {
    get => GetProperty<HexChar>(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private HexChar? _Val;

  /// <summary>
  /// Indicates whether the first row is styled as a header row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.FirstRow))]
  public bool? FirstRow
  {
    get => GetProperty<bool>(ref _FirstRow, GetBackstageObject()?.FirstRow);
    set => SetProperty(ref _FirstRow, value);
  }
  private bool? _FirstRow;

  /// <summary>
  /// Indicates whether the last row is styled as a footer row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.LastRow))]
  public bool? LastRow
  {
    get => GetProperty<bool>(ref _LastRow, GetBackstageObject()?.LastRow);
    set => SetProperty(ref _LastRow, value);
  }
  private bool? _LastRow;

  /// <summary>
  /// Indicates whether the first column is styled as a header column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.FirstColumn))]
  public bool? FirstColumn
  {
    get => GetProperty<bool>(ref _FirstColumn, GetBackstageObject()?.FirstColumn);
    set => SetProperty(ref _FirstColumn, value);
  }
  private bool? _FirstColumn;

  /// <summary>
  /// Indicates whether the last column is styled as a footer column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.LastColumn))]
  public bool? LastColumn
  {
    get => GetProperty<bool>(ref _LastColumn, GetBackstageObject()?.LastColumn);
    set => SetProperty(ref _LastColumn, value);
  }
  private bool? _LastColumn;

  /// <summary>
  /// Indicates whether horizontal banding is disabled for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.NoHorizontalBand))]
  public bool? NoHorizontalBand
  {
    get => GetProperty<bool>(ref _NoHorizontalBand, GetBackstageObject()?.NoHorizontalBand);
    set => SetProperty(ref _NoHorizontalBand, value);
  }
  private bool? _NoHorizontalBand;

  /// <summary>
  /// Indicates whether vertical banding is disabled for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.NoVerticalBand))]
  public bool? NoVerticalBand
  {
    get => GetProperty<bool>(ref _NoVerticalBand, GetBackstageObject()?.NoVerticalBand);
    set => SetProperty(ref _NoVerticalBand, value);
  }
  private bool? _NoVerticalBand;
}