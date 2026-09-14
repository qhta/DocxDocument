namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the StringLevel Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ChartStringValue</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.StringLevel))]
[DataContract]
[XmlRoot("StringLevel", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(StringDimension))]
public partial class StringLevel: ModelElement<DXO16DCD.StringLevel>
{
  /// <summary>
  /// Specifies the pt count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringLevel.PtCount))]
  public UInt32? PtCount
  {
    get => GetProperty<uint>(ref _PtCount, GetBackstageObject()?.PtCount);
    set => SetProperty(ref _PtCount, value);
  }
  private UInt32? _PtCount;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringLevel.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Specifies the chart string values.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.ChartStringValue))]
  public ChartStringValues? ChartStringValues
  {
    get => _ChartStringValues;
    set => SetProperty(ref _ChartStringValues, value);
  }
  private ChartStringValues? _ChartStringValues;
}
