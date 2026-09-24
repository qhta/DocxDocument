namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents data about a single data source record for mail merge in a WordprocessingML document.
/// This class provides properties for record inclusion, unique column index, and unique value, enabling advanced configuration and management of recipient data for mail merge operations.
/// </summary>
public class RecipientData : ModelElement
{
  /// <summary>
  /// Indicates whether the record is included in the mail merge.
  /// </summary>
  public bool? Active
  {
    get => GetProperty(ref _Active);
    set => SetProperty(ref _Active, value);
  }
  private bool? _Active;
  /// <summary>
  /// Index of the column containing unique values for the record, specified as a zero-based index.
  /// </summary>
  public UInt32? ColumnIndex
  {
    get => GetProperty(ref _ColumnIndex);
    set => SetProperty(ref _ColumnIndex, value);
  }
  private UInt32? _ColumnIndex;
  /// <summary>
  /// Unique value for the record, specified as a hexadecimal binary value.
  /// </summary>
  public HexBinary? UniqueTag
  {
    get => GetProperty(ref _UniqueTag);
    set => SetProperty(ref _UniqueTag, value);
  }
  private HexBinary? _UniqueTag;
}