namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Minor Gridlines.
/// </summary>
[OpenXmlType(typeof(DXDC.MinorGridlines))]
[DataContract]
[XmlRoot("MinorGridlines", Namespace = "DocumentModel.Drawings.Charts")]
public partial class MinorGridlines: ModelElement<DXDC.MinorGridlines>
{
  /// <summary>
  /// ChartShapeProperties of the minor gridlines.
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