namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NumericLevel Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.NumericLevel))]
[DataContract]
[XmlRoot("NumericLevel", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NumericLevel: ModelElement<DXO16DCD.NumericLevel>
{
  /// <summary>
  /// Specifies the pt count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericLevel.PtCount))]
  public UInt32? PtCount
  {
    get => GetValueProperty<uint>(ref _PtCount, GetBackstageElement()?.PtCount);
    set => UpdateField(ref _PtCount, value);
  }

  private UInt32? _PtCount;

  /// <summary>
  /// Specifies the format code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericLevel.FormatCode))]
  public string? FormatCode
  {
    get => GetStringProperty(ref _FormatCode, GetBackstageElement()?.FormatCode);
    set => UpdateStringField(ref _FormatCode, value);
  }

  private string? _FormatCode;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericLevel.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;
}