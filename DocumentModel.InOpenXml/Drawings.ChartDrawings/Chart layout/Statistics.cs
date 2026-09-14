using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the Statistics Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.Statistics))]
[DataContract]
[XmlRoot("Statistics", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(SeriesLayoutProperties))]
public partial class Statistics: ModelElement<DXO16DCD.Statistics>
{
  /// <summary>
  /// Specifies the quartile method.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Statistics.QuartileMethod))]
  public QuartileMethod? QuartileMethod
  {
    get => GetProperty<QuartileMethod>(ref _QuartileMethod, GetBackstageObject()?.QuartileMethod);
    set => SetProperty(ref _QuartileMethod, value);
  }
  private QuartileMethod? _QuartileMethod;
}