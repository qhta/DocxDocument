namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the formatting for a specific band in a surface chart.
///   This class defines the index and visual properties of the band.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BandFormat))]
[DataContract]
[XmlRoot("BandFormat", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(BandFormats))]
public partial class BandFormat: ModelElement<DXDC.BandFormat>
{
  /// <summary>
  ///   Index of the band within the collection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BandFormat.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Visual and shape properties for the band.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BandFormat.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
