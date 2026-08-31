namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Drop Chars.
/// </summary>
[OpenXmlType(typeof(DXDC.DropLines))]
[DataContract]
[XmlRoot("DropLines", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DropLines: ModelElement<DXDC.DropLines>
{
  /// <summary>
  /// Chart shape properties for the drop lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DropLines.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => _ChartShapeProperties ??= (ChartShapeProperties?)GetProperty<ChartShapeProperties?>(GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;
}