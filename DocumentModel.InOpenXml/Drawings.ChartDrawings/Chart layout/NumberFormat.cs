namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the NumberFormat Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.NumberFormat))]
[DataContract]
[XmlRoot("NumberFormat", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DataLabels))]
public partial class NumberFormat : ModelElement<DXO16DCD.NumberFormat>
{
  /// <summary>
  /// Specifies the format code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumberFormat.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode, GetBackstageObject()?.FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  /// Specifies the source linked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumberFormat.SourceLinked))]
  public bool? SourceLinked
  {
    get => GetProperty<bool>(ref _SourceLinked, GetBackstageObject()?.SourceLinked);
    set => SetProperty(ref _SourceLinked, value);
  }
  private bool? _SourceLinked;
}