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
    get => GetValueProperty<uint>(ref _PtCount, GetBackstageElement()?.PtCount);
    set => UpdateField(ref _PtCount, value);
  }

  private UInt32? _PtCount;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringLevel.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  /// Specifies the chart string values.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.ChartStringValue))]
  public ChartStringValues? ChartStringValues
  {
    get => _ChartStringValues;
    set => UpdateField(ref _ChartStringValues, value);
  }

  private ChartStringValues? _ChartStringValues;
}