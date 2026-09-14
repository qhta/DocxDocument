namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a reference to string data for a chart.
///   This class defines the formula used to retrieve the string data, the cache of string values, and any extension lists.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringCache</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.StringReference))]
[DataContract]
[XmlRoot("StringReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AxisDataSourceType))]
[ChildOf(typeof(CategoryAxisData))]
[ChildOf(typeof(ChartText))]
[ChildOf(typeof(SeriesText))]
[ChildOf(typeof(XValues))]
public partial class StringReference: ModelElement<DXDC.StringReference>
{
  /// <summary>
  ///   Formula used to reference the string data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringReference.Formula))]
  public string? Formula
  {
    get => GetProperty(ref _Formula, GetBackstageObject()?.Formula);
    set => SetProperty(ref _Formula, value);
  }
  private string? _Formula;

  /// <summary>
  ///   Cache of string values referenced by the formula.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringReference.StringCache))]
  public StringCache? StringCache
  {
    get => GetProperty<StringCache>(ref _StringCache, GetBackstageObject()?.StringCache);
    set => SetProperty(ref _StringCache, value);
  }
  private StringCache? _StringCache;

  /// <summary>
  ///   Extension element for additional string reference properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StrRefExtensionList))]
  public StrRefExtension? StrRefExtension
  {
    get => GetElement<StrRefExtension, DXDC.StrRefExtensionList>(ref _StrRefExtension, GetBackstageObject());
    set => SetProperty(ref _StrRefExtension, value);
  }
  private StrRefExtension? _StrRefExtension;
}
