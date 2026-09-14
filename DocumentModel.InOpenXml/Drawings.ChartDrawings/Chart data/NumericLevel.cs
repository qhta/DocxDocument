namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NumericLevel Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.NumericValue</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.NumericLevel))]
[DataContract]
[XmlRoot("NumericLevel", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(NumericDimension))]
public partial class NumericLevel: ModelElement<DXO16DCD.NumericLevel>
{
  /// <summary>
  /// Specifies the pt count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericLevel.PtCount))]
  public UInt32? PtCount
  {
    get => GetProperty<uint>(ref _PtCount, GetBackstageObject()?.PtCount);
    set => SetProperty(ref _PtCount, value);
  }
  private UInt32? _PtCount;

  /// <summary>
  /// Specifies the format code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericLevel.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode, GetBackstageObject()?.FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericLevel.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;
}
