namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the table look settings for a table in a Wordprocessing document.
/// This class provides properties for configuring visual appearance flags, such as row and column banding, header and footer rows, and other style options, enabling advanced table styling and formatting.
/// </summary>
[OpenXmlType(typeof(DXW.TableLook))]
[DataContract]
[XmlRoot("TableLook", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableLook: ModelElement<DXW.TableLook>
{
  /// <summary>
  /// Hexadecimal value representing the table look settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.Val))]
  public HexChar? Val
  {
    get => GetValueProperty<HexChar>(ref _Val, GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value);
  }

  private HexChar? _Val;

  /// <summary>
  /// Indicates whether the first row is styled as a header row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.FirstRow))]
  public bool? FirstRow
  {
    get => GetValueProperty<bool>(ref _FirstRow, GetBackstageElement()?.FirstRow);
    set => UpdateField(ref _FirstRow, value);
  }

  private bool? _FirstRow;

  /// <summary>
  /// Indicates whether the last row is styled as a footer row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.LastRow))]
  public bool? LastRow
  {
    get => GetValueProperty<bool>(ref _LastRow, GetBackstageElement()?.LastRow);
    set => UpdateField(ref _LastRow, value);
  }

  private bool? _LastRow;

  /// <summary>
  /// Indicates whether the first column is styled as a header column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.FirstColumn))]
  public bool? FirstColumn
  {
    get => GetValueProperty<bool>(ref _FirstColumn, GetBackstageElement()?.FirstColumn);
    set => UpdateField(ref _FirstColumn, value);
  }

  private bool? _FirstColumn;

  /// <summary>
  /// Indicates whether the last column is styled as a footer column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.LastColumn))]
  public bool? LastColumn
  {
    get => GetValueProperty<bool>(ref _LastColumn, GetBackstageElement()?.LastColumn);
    set => UpdateField(ref _LastColumn, value);
  }

  private bool? _LastColumn;

  /// <summary>
  /// Indicates whether horizontal banding is disabled for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.NoHorizontalBand))]
  public bool? NoHorizontalBand
  {
    get => GetValueProperty<bool>(ref _NoHorizontalBand, GetBackstageElement()?.NoHorizontalBand);
    set => UpdateField(ref _NoHorizontalBand, value);
  }

  private bool? _NoHorizontalBand;

  /// <summary>
  /// Indicates whether vertical banding is disabled for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLook.NoVerticalBand))]
  public bool? NoVerticalBand
  {
    get => GetValueProperty<bool>(ref _NoVerticalBand, GetBackstageElement()?.NoVerticalBand);
    set => UpdateField(ref _NoVerticalBand, value);
  }

  private bool? _NoVerticalBand;
}