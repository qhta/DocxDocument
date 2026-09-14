namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ValueAxisScaling Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ValueAxisScaling))]
[DataContract]
[XmlRoot("ValueAxisScaling", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
public partial class ValueAxisScaling: ModelElement<DXO16DCD.ValueAxisScaling>
{
  /// <summary>
  /// Specifies the max.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.Max))]
  public string? Max
  {
    get => GetProperty(ref _Max, GetBackstageObject()?.Max);
    set => SetProperty(ref _Max, value);
  }
  private string? _Max;

  /// <summary>
  /// Specifies the min.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.Min))]
  public string? Min
  {
    get => GetProperty(ref _Min, GetBackstageObject()?.Min);
    set => SetProperty(ref _Min, value);
  }
  private string? _Min;

  /// <summary>
  /// Specifies the major unit.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.MajorUnit))]
  public string? MajorUnit
  {
    get => GetProperty(ref _MajorUnit, GetBackstageObject()?.MajorUnit);
    set => SetProperty(ref _MajorUnit, value);
  }
  private string? _MajorUnit;

  /// <summary>
  /// Specifies the minor unit.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueAxisScaling.MinorUnit))]
  public string? MinorUnit
  {
    get => GetProperty(ref _MinorUnit, GetBackstageObject()?.MinorUnit);
    set => SetProperty(ref _MinorUnit, value);
  }
  private string? _MinorUnit;
}