namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ValueAxisScaling Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ValueAxisScaling))]
[DataContract]
[XmlRoot("ValueAxisScaling", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ValueAxisScaling: ModelElement<DXO16DCD.ValueAxisScaling>
{
  /// <summary>
  /// Specifies the max.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.Max))]
  public string? Max
  {
    get => GetStringProperty(ref _Max, GetBackstageElement()?.Max);
    set => UpdateStringField(ref _Max, value);
  }

  private string? _Max;

  /// <summary>
  /// Specifies the min.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.Min))]
  public string? Min
  {
    get => GetStringProperty(ref _Min, GetBackstageElement()?.Min);
    set => UpdateStringField(ref _Min, value);
  }

  private string? _Min;

  /// <summary>
  /// Specifies the major unit.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.MajorUnit))]
  public string? MajorUnit
  {
    get => GetStringProperty(ref _MajorUnit, GetBackstageElement()?.MajorUnit);
    set => UpdateStringField(ref _MajorUnit, value);
  }

  private string? _MajorUnit;

  /// <summary>
  /// Specifies the minor unit.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.MinorUnit))]
  public string? MinorUnit
  {
    get => GetStringProperty(ref _MinorUnit, GetBackstageElement()?.MinorUnit);
    set => UpdateStringField(ref _MinorUnit, value);
  }

  private string? _MinorUnit;
}