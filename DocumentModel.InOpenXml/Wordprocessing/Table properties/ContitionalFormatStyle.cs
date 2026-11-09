namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the set of conditional table style formatting properties applied to a table row,
/// used to apply specific properties to first row, last row, first column, last column, odd/even vertical/horizontal bands, and corner cells of a table.
/// </summary>
[OpenXmlType(typeof(DXW.ConditionalFormatStyle))]
[DataContract]
[XmlRoot(ElementName = "ConditionalFormatStyle", Namespace = "DocumentModel.Wordprocessing")]
public class ConditionalFormatStyle : ModelElement<DXW.ConditionalFormatStyle>
{
  /// <summary>
  /// FormatFlags property represents the set of conditional formatting flags applied to a table row,
  /// indicating which specific properties are active for first row, last row, first column, last column,
  /// odd/even vertical/horizontal bands, and corner cells of a table.
  /// THis property is redundant with boolean properties like FirstRow, LastRow, FirstColumn, LastColumn,
  /// OddVerticalBand, EvenVerticalBand, etc., but provides a compact representation of the formatting state.
  /// </summary>
  [DataMember]
  public ConditionalFormatFlags? FormatFlags
  {
    get => EnumTypeConverter.ConvertFromBinaryString<ConditionalFormatFlags>(Value);
    set
    {
      Value = EnumTypeConverter.ConvertToBinaryString(value, 12);
      UpdateBooleanFlags();
    }
  }

  /// <summary>
  /// Binary string with "1" and "0" values representing the conditional formatting flags applied to a table row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.Val))]
  public string? Value { get => GetProperty(ref _Value); set => SetProperty(ref _Value, value); }

  private string? _Value;

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first row of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstRow))]
  public bool? FirstRow
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.FirstRow)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.FirstRow, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the last row of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastRow))]
  public bool? LastRow
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.LastRow)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.LastRow, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first column of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstColumn))]
  public bool? FirstColumn
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.FirstColumn)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.FirstColumn, value);
  }

  /// <summary>
  /// Boolean property indicating whether the table column formatting is applied to the last column of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastColumn))]
  public bool? LastColumn
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.LastColumn)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.LastColumn, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the odd vertical bands of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.OddVerticalBand))]
  public bool? OddVerticalBand
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.OddVBand)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.OddVBand, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the even vertical bands of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.EvenVerticalBand))]
  public bool? EvenVerticalBand
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.EvenVBand)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.EvenVBand, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the odd horizontal bands of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.OddHorizontalBand))]
  public bool? OddHorizontalBand
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.OddHBand)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.OddHBand, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the even horizontal bands of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.EvenHorizontalBand))]
  public bool? EvenHorizontalBand
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.EvenHBand)) ? true : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.EvenHBand, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first row and first column cell of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstRowFirstColumn))]
  public bool? FirstRowFirstColumn
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.FirstRowFirstColumn))
      ? true
      : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.FirstRowFirstColumn, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first row and last column cell of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.FirstRowLastColumn))]
  public bool? FirstRowLastColumn
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.FirstRowLastColumn))
      ? true
      : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.FirstRowLastColumn, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the first row and first column cell of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastRowFirstColumn))]
  public bool? LastRowFirstColumn
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.LastRowFirstColumn))
      ? true
      : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.LastRowFirstColumn, value);
  }

  /// <summary>
  /// Boolean property indicating whether the current table formatting is applied to the last row and last column cell of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ConditionalFormatStyle.LastRowLastColumn))]
  public bool? LastRowLastColumn
  {
    get => (FormatFlags.HasValue && FormatFlags.Value.HasFlag(ConditionalFormatFlags.LastRowLastColumn))
      ? true
      : (bool?)null;
    set => SetBooleanFlag(ConditionalFormatFlags.LastRowLastColumn, value);
  }

  /// <summary>
  /// Sets or clears the specified conditional formatting boolean flag for the table row based on the provided boolean value.
  /// Updates the according boolean property (e.g., FirstRow, LastRow, etc.) basing on the caller member property Name.
  /// </summary>
  /// <param name="flag">The enumerated conditional format flag to set or clear.</param>
  /// <param name="value">The boolean value indicating whether to set or clear the flag.</param>
  /// <param name="propertyName">The name of the caller member property.</param>
  private void SetBooleanFlag(ConditionalFormatFlags flag, bool? value, [CallerMemberName] string propertyName = "")
  {
    if (!IsLoading)
    {
      var backstageObject = GetBackstageObject(true);
      if (backstageObject != null)
      {
        var modelPropertyInfo = this.GetType().GetModelPropertyInfo(propertyName);
        if (modelPropertyInfo == null)
          throw new InvalidOperationException($"Model property '{propertyName}' not found in {this.GetType().FullName} type.");

        OpenXmlModelConverter.TryUpdateModelProperty(this, modelPropertyInfo, backstageObject,
          backstageObject.GetType(), value);

        var newFlags = FormatFlags ?? 0;
        if (value == true)
          newFlags = newFlags | flag;
        else if (value == false)
          newFlags = newFlags & ~flag;

        modelPropertyInfo = this.GetType().GetModelPropertyInfo(nameof(Value));
        if (modelPropertyInfo == null)
          throw new InvalidOperationException($"Model property '{nameof(Value)}' not found in {this.GetType().FullName} type.");

        OpenXmlModelConverter.TryUpdateModelProperty(this, modelPropertyInfo, backstageObject,
          backstageObject.GetType(), newFlags);
      }
    }
  }

  /// <summary>
  /// Do not update backstage object.
  /// </summary>
  /// <param name="context"></param>
  /// <returns></returns>
  public override bool UpdateBackstageObject(object? context = null)
  {
    UpdateBooleanFlags();
    //Debug.WriteLine($"UpdateBackstageObject {this.BackstageObject?.OuterXml}");
    return false;
  }

  /// <summary>
  /// Updates all boolean flags (FirstRow, LastRow, FirstColumn, LastColumn, OddVerticalBand, EvenVerticalBand, OddHorizontalBand, EvenHorizontalBand, FirstRowFirstColumn, FirstRowLastColumn, LastRowFirstColumn, LastRowLastColumn)
  /// </summary>
  private void UpdateBooleanFlags()
  {
    if (!IsLoading)
    {
      if (!IsUpdating)
      {
        SetIsUpdating(true);
        var backstageObject = GetBackstageObject(true);
        if (backstageObject != null)
        {
          foreach (ConditionalFormatFlags flag in Enum.GetValues(typeof(ConditionalFormatFlags)))
          {
            var propertyName = FlagPropertyMap[flag];

            var value = FormatFlags!.Value.HasFlag(flag);

            var modelPropertyInfo = this.GetType().GetModelPropertyInfo(propertyName);
            if (modelPropertyInfo == null)
              throw new InvalidOperationException(
                $"Model property '{propertyName}' not found in {this.GetType().FullName} type.");

            OpenXmlModelConverter.TryUpdateModelProperty(this, modelPropertyInfo, backstageObject,
              backstageObject.GetType(), value);
          }

          //Debug.WriteLine(backstageObject.OuterXml);
        }
        SetIsUpdating(false);
      }
    }
  }

  private static readonly Dictionary<ConditionalFormatFlags, string> FlagPropertyMap = new Dictionary<ConditionalFormatFlags, string>
  {
    { ConditionalFormatFlags.FirstRow, nameof(FirstRow) },
    { ConditionalFormatFlags.LastRow, nameof(LastRow) },
    { ConditionalFormatFlags.FirstColumn, nameof(FirstColumn) },
    { ConditionalFormatFlags.LastColumn, nameof(LastColumn) },
    { ConditionalFormatFlags.OddHBand, nameof(OddHorizontalBand) },
    { ConditionalFormatFlags.EvenHBand, nameof(EvenHorizontalBand) },
    { ConditionalFormatFlags.OddVBand, nameof(OddVerticalBand) },
    { ConditionalFormatFlags.EvenVBand, nameof(EvenVerticalBand) },
    { ConditionalFormatFlags.FirstRowFirstColumn, nameof(FirstRowFirstColumn) },
    { ConditionalFormatFlags.FirstRowLastColumn, nameof(FirstRowLastColumn) },
    { ConditionalFormatFlags.LastRowFirstColumn, nameof(LastRowFirstColumn) },
    { ConditionalFormatFlags.LastRowLastColumn, nameof(LastRowLastColumn) },
  };
}