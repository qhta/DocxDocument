namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a reference to numeric values for a chart, including formula, numbering cache, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberingCache</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.NumberReference))]
[DataContract]
[XmlRoot("NumberReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AxisDataSourceType))]
[ChildOf(typeof(BubbleSize))]
[ChildOf(typeof(CategoryAxisData))]
[ChildOf(typeof(Minus))]
[ChildOf(typeof(NumberDataSourceType))]
[ChildOf(typeof(Plus))]
[ChildOf(typeof(Values))]
[ChildOf(typeof(XValues))]
[ChildOf(typeof(YValues))]
public partial class NumberReference: ModelElement<DXDC.NumberReference>
{
  /// <summary>
  ///   Formula used to reference the numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberReference.Formula))]
  public string? Formula
  {
    get => GetProperty(ref _Formula, GetBackstageObject()?.Formula);
    set => SetProperty(ref _Formula, value);
  }
  private string? _Formula;

  /// <summary>
  ///   Numbering cache containing the referenced numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberReference.NumberingCache))]
  public NumberingCache? NumberingCache
  {
    get => GetProperty<NumberingCache>(ref _NumberingCache, GetBackstageObject()?.NumberingCache);
    set => SetProperty(ref _NumberingCache, value);
  }
  private NumberingCache? _NumberingCache;

  /// <summary>
  ///   Extension list for additional number reference properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumRefExtensionList))]
  public NumRefExtension? NumRefExtension
  {
    get => GetElement<NumRefExtension, DXDC.NumRefExtensionList>(ref _NumRefExtension, GetBackstageObject());
    set => SetProperty(ref _NumRefExtension, value);
  }
  private NumRefExtension? _NumRefExtension;
}
