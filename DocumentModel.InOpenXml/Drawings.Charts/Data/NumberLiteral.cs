namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a set of literal numeric values for a chart.
/// </summary>
[OpenXmlType(typeof(DXDC.NumberLiteral))]
[DataContract]
[XmlRoot("NumberLiteral", Namespace = "DocumentModel.Drawings.Charts")]
public partial class NumberLiteral: ModelElement<DXDC.NumberLiteral>
{
  /// <summary>
  ///   Format code applied to the numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberLiteral.FormatCode))]
  public string? FormatCode
  {
    get => _FormatCode ??= (string?)GetProperty<string?>(GetBackstageElement()?.FormatCode);
    set => UpdateField(ref _FormatCode, value, nameof(FormatCode));
  }

  private string? _FormatCode;

  /// <summary>
  ///   Number of numeric points in the literal value set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberLiteral.PointCount))]
  public UInt32? PointCount
  {
    get => _PointCount ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value, nameof(PointCount));
  }

  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of numeric points containing the literal values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumericPoint))]
  public NumericPoints? NumericPoints
  {
    get => _NumericPoints ??= GetElement<NumericPoints, DXDC.NumericPoint>(GetBackstageElement());
    set => UpdateField(ref _NumericPoints, value, nameof(NumericPoints));
  }

  private NumericPoints? _NumericPoints;

  /// <summary>
  ///   Collection of extension elements for additional customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= GetElement<IExtensionList, DXDC.ExtensionList>(GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}