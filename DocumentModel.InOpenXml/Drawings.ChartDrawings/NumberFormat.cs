namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the NumberFormat Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.NumberFormat))]
[DataContract]
[XmlRoot("NumberFormat", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NumberFormat : ModelElement<DXO16DCD.NumberFormat>
{
  /// <summary>
  /// Specifies the format code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumberFormat.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode, GetBackstageElement()?.FormatCode);
    set => UpdateField(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  /// Specifies the source linked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumberFormat.SourceLinked))]
  public bool? SourceLinked
  {
    get => GetProperty<bool>(ref _SourceLinked, GetBackstageElement()?.SourceLinked);
    set => UpdateField(ref _SourceLinked, value);
  }
  private bool? _SourceLinked;
}