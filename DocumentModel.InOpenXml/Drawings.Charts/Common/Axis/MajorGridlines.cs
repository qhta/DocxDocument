namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Major Gridlines.
/// </summary>
[OpenXmlType(typeof(DXDC.MajorGridlines))]
[DataContract]
[XmlRoot("MajorGridlines", Namespace = "DocumentModel.Drawings.Charts")]
public partial class MajorGridlines: ModelElement<DXDC.MajorGridlines>
{
  /// <summary>
  /// ChartShapeProperties of the major gridlines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetElement<ChartShapeProperties, DXDC.ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement());
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;
}