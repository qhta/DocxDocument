namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a set of literal string values for a chart.
///   This class allows defining string data directly within the chart definition, rather than referencing an external source.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringPoint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.StringLiteral))]
[DataContract]
[XmlRoot("StringLiteral", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AxisDataSourceType))]
[ChildOf(typeof(CategoryAxisData))]
[ChildOf(typeof(ChartText))]
[ChildOf(typeof(XValues))]
public partial class StringLiteral: ModelElement<DXDC.StringLiteral>
{
  /// <summary>
  ///   Number of string points in the literal value set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringLiteral.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of string points containing the literal values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringPoint))]
  public StringPoints? StringPoints
  {
    get => GetElement<StringPoints, DXDC.StringPoint>(ref _StringPoints, GetBackstageObject());
    set => SetProperty(ref _StringPoints, value);
  }
  private StringPoints? _StringPoints;

  /// <summary>
  ///   Extension element for additional customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StrDataExtensionList))]
  public StrDataExtension? StrDataExtension
  {
    get => GetElement<StrDataExtension, DXDC.StrDataExtensionList>(ref _StrDataExtension, GetBackstageObject());
    set => SetProperty(ref _StrDataExtension, value);
  }
  private StrDataExtension? _StrDataExtension;
}
