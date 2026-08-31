namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the StringLevel Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.StringLevel))]
[DataContract]
[XmlRoot("StringLevel", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class StringLevel: ModelElement<DXO16DCD.StringLevel>
{
  /// <summary>
  /// Specifies the pt count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringLevel.PtCount))]
  public UInt32? PtCount
  {
    get => _PtCount ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PtCount);
    set => UpdateField(ref _PtCount, value, nameof(PtCount));
  }

  private UInt32? _PtCount;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringLevel.Name))]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  /// Specifies the chart string values.
  /// </summary>
  public List<UInt32>? ChartStringValues
  {
    get => _ChartStringValues;
    set => UpdateField(ref _ChartStringValues, value, nameof(ChartStringValues));
  }

  private List<UInt32>? _ChartStringValues;
}