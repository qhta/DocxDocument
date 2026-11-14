namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents table conditional formatting flags (<c>w:cnfStyle</c>).
/// </summary>
[OpenXmlType(typeof(DXW.ConditionalFormatStyle))]
[DataContract]
[XmlRoot("ConditionalFormatStyle", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TableStyleConditionalRowProperties))]
[ChildOf(typeof(TableStyleConditionalCellProperties))]
public partial class ConditionalFormatStyle : ModelElement<DXW.ConditionalFormatStyle>
{
  /// <summary>
  /// Combined conditional-format flags view over <c>w:cnfStyle</c> booleans and <c>w:val</c>.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlNotMapped]
  public ConditionalFormatFlags? FormatFlags
  {
    get
    {
      var flags = ParseFlagsFromVal(Val);

      if (FirstRow.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.FirstRow, FirstRow.Value);
      if (LastRow.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.LastRow, LastRow.Value);
      if (FirstColumn.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.FirstColumn, FirstColumn.Value);
      if (LastColumn.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.LastColumn, LastColumn.Value);
      if (OddVBand.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.OddVBand, OddVBand.Value);
      if (EvenVBand.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.EvenVBand, EvenVBand.Value);
      if (OddHBand.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.OddHBand, OddHBand.Value);
      if (EvenHBand.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.EvenHBand, EvenHBand.Value);
      if (FirstRowLastColumn.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.FirstRowLastColumn, FirstRowLastColumn.Value);
      if (FirstRowFirstColumn.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.FirstRowFirstColumn, FirstRowFirstColumn.Value);
      if (LastRowFirstColumn.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.LastRowFirstColumn, LastRowFirstColumn.Value);
      if (LastRowLastColumn.HasValue) flags = SetFlag(flags, ConditionalFormatFlags.LastRowLastColumn, LastRowLastColumn.Value);

      return flags;
    }
    set
    {
      if (!value.HasValue)
      {
        Val = null;
        FirstRow = LastRow = FirstColumn = LastColumn = null;
        OddVBand = EvenVBand = OddHBand = EvenHBand = null;
        FirstRowFirstColumn = FirstRowLastColumn = LastRowFirstColumn = LastRowLastColumn = null;
        return;
      }

      var flags = value.Value;
      FirstRow = flags.HasFlag(ConditionalFormatFlags.FirstRow);
      LastRow = flags.HasFlag(ConditionalFormatFlags.LastRow);
      FirstColumn = flags.HasFlag(ConditionalFormatFlags.FirstColumn);
      LastColumn = flags.HasFlag(ConditionalFormatFlags.LastColumn);
      OddVBand = flags.HasFlag(ConditionalFormatFlags.OddVBand);
      EvenVBand = flags.HasFlag(ConditionalFormatFlags.EvenVBand);
      OddHBand = flags.HasFlag(ConditionalFormatFlags.OddHBand);
      EvenHBand = flags.HasFlag(ConditionalFormatFlags.EvenHBand);
      FirstRowLastColumn = flags.HasFlag(ConditionalFormatFlags.FirstRowLastColumn);
      FirstRowFirstColumn = flags.HasFlag(ConditionalFormatFlags.FirstRowFirstColumn);
      LastRowFirstColumn = flags.HasFlag(ConditionalFormatFlags.LastRowFirstColumn);
      LastRowLastColumn = flags.HasFlag(ConditionalFormatFlags.LastRowLastColumn);

      // Keep canonical 12-bit binary representation used by Word for cnfStyle.
      Val = Convert.ToString((int)flags, 2).PadLeft(12, '0');
    }
  }

  private static ConditionalFormatFlags SetFlag(ConditionalFormatFlags? source, ConditionalFormatFlags flag, bool enabled)
  {
    var value = source ?? 0;
    value = enabled ? (value | flag) : (value & ~flag);
    return value;
  }

  private static ConditionalFormatFlags? ParseFlagsFromVal(string? val)
  {
    if (string.IsNullOrWhiteSpace(val))
      return null;

    var text = val.Trim();
    if (text.All(ch => ch == '0' || ch == '1'))
      return (ConditionalFormatFlags)Convert.ToInt32(text, 2);

    if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
      text = text[2..];

    if (int.TryParse(text, System.Globalization.NumberStyles.HexNumber, null, out var hex))
      return (ConditionalFormatFlags)hex;

    if (int.TryParse(text, out var dec))
      return (ConditionalFormatFlags)dec;

    return null;
  }


  /// <summary>
  /// Binary string with "1" and "0" values representing the conditional formatting flags applied to a table row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first row of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstRow))]
  public bool? FirstRow
  {
    get => GetProperty(ref _FirstRow);
    set => SetProperty(ref _FirstRow, value);
  }
  private bool? _FirstRow;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the last row of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastRow))]
  public bool? LastRow
  {
    get => GetProperty(ref _LastRow);
    set => SetProperty(ref _LastRow, value);
  }
  private bool? _LastRow;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first column of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstColumn))]
  public bool? FirstColumn
  {
    get => GetProperty(ref _FirstColumn);
    set => SetProperty(ref _FirstColumn, value);
  }
  private bool? _FirstColumn;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the last column of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastColumn))]
  public bool? LastColumn
  {
    get => GetProperty(ref _LastColumn);
    set => SetProperty(ref _LastColumn, value);
  }
  private bool? _LastColumn;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the odd vertical band of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.OddVerticalBand))]
  public bool? OddVBand
  {
    get => GetProperty(ref _OddVBand);
    set => SetProperty(ref _OddVBand, value);
  }
  private bool? _OddVBand;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the even vertical band of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.EvenVerticalBand))]
  public bool? EvenVBand
  {
    get => GetProperty(ref _EvenVBand);
    set => SetProperty(ref _EvenVBand, value);
  }
  private bool? _EvenVBand;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the odd horizontal band of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.OddHorizontalBand))]
  public bool? OddHBand
  {
    get => GetProperty(ref _OddHBand);
    set => SetProperty(ref _OddHBand, value);
  }
  private bool? _OddHBand;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the even horizontal band of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.EvenHorizontalBand))]
  public bool? EvenHBand
  {
    get => GetProperty(ref _EvenHBand);
    set => SetProperty(ref _EvenHBand, value);
  }
  private bool? _EvenHBand;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the cell in the first row and first column of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstRowFirstColumn))]
  public bool? FirstRowFirstColumn
  {
    get => GetProperty(ref _FirstRowFirstColumn);
    set => SetProperty(ref _FirstRowFirstColumn, value);
  }
  private bool? _FirstRowFirstColumn;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the cell in the first row and last column of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstRowLastColumn))]
  public bool? FirstRowLastColumn
  {
    get => GetProperty(ref _FirstRowLastColumn);
    set => SetProperty(ref _FirstRowLastColumn, value);
  }
  private bool? _FirstRowLastColumn;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the cell in the last row and first column of the table.
  /// </summary>

  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastRowFirstColumn))]
  public bool? LastRowFirstColumn
  {
    get => GetProperty(ref _LastRowFirstColumn);
    set => SetProperty(ref _LastRowFirstColumn, value);
  }
  private bool? _LastRowFirstColumn;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the cell in the last row and last column of the table.
  /// </summary>

  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastRowLastColumn))]
  public bool? LastRowLastColumn
  {
    get => GetProperty(ref _LastRowLastColumn);
    set => SetProperty(ref _LastRowLastColumn, value);
  }
  private bool? _LastRowLastColumn;
}
