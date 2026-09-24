using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Describes the layout properties for chart markers, including symbol type and size settings.
/// </summary>
[DataContract]
[XmlRoot("MarkerLayoutProperties", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class MarkerLayoutProperties: ModelElement<DXO13DCS.MarkerLayoutProperties>
{
  /// <summary>
  /// Marker symbol type used for data points in the chart.
  /// </summary>
  public MarkerStyle? Symbol
  {
    get => GetProperty(ref _Symbol);
    set => SetProperty(ref _Symbol, value);
  }
  private MarkerStyle? _Symbol;
  /// <summary>
  /// Size value for the marker symbols.
  /// </summary>
  public Byte? Size
  {
    get => GetProperty(ref _Size);
    set => SetProperty(ref _Size, value);
  }
  private Byte? _Size;
}