namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a set of literal numeric values for a chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumericPoints</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.NumberLiteral))]
[DataContract]
[XmlRoot("NumberLiteral", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AxisDataSourceType))]
[ChildOf(typeof(BubbleSize))]
[ChildOf(typeof(CategoryAxisData))]
[ChildOf(typeof(Minus))]
[ChildOf(typeof(NumberDataSourceType))]
[ChildOf(typeof(Plus))]
[ChildOf(typeof(Values))]
[ChildOf(typeof(XValues))]
[ChildOf(typeof(YValues))]
public partial class NumberLiteral: ModelElement<DXDC.NumberLiteral>
{
  /// <summary>
  ///   Format code applied to the numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberLiteral.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode, GetBackstageObject()?.FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  ///   Number of numeric points in the literal value set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberLiteral.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of numeric points containing the literal values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumericPoint))]
  public NumericPoints? NumericPoints
  {
    get => GetElement<NumericPoints, DXDC.NumericPoint>(ref _NumericPoints, GetBackstageObject());
    set => SetProperty(ref _NumericPoints, value);
  }
  private NumericPoints? _NumericPoints;

  /// <summary>
  ///   Collection of extension elements for additional customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
