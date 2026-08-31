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
  public string? FormatCode { get => _FormatCode ??= (string?)GetProperty<string?>(GetBackstageElement()?.FormatCode); set => UpdateField(ref _FormatCode, value, nameof(FormatCode)); }

  private string? _FormatCode;
  /// <summary>
  /// Specifies the source linked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumberFormat.SourceLinked))]
  public bool? SourceLinked { get => _SourceLinked ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.SourceLinked); set => UpdateField(ref _SourceLinked, value, nameof(SourceLinked)); }

  private bool? _SourceLinked;
}