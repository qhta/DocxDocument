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
    get => GetStringProperty(ref _FormatCode, GetBackstageElement()?.FormatCode);
    set => UpdateStringField(ref _FormatCode, value);
  }

  private string? _FormatCode;

  /// <summary>
  ///   Number of numeric points in the literal value set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberLiteral.PointCount))]
  public UInt32? PointCount
  {
    get => GetValueProperty<uint>(ref _PointCount, GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value);
  }

  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of numeric points containing the literal values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumericPoint))]
  public NumericPoints? NumericPoints
  {
    get => GetElement<NumericPoints, DXDC.NumericPoint>(ref _NumericPoints, GetBackstageElement());
    set => UpdateField(ref _NumericPoints, value);
  }

  private NumericPoints? _NumericPoints;

  /// <summary>
  ///   Collection of extension elements for additional customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}