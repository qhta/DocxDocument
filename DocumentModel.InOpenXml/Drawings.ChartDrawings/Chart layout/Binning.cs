using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the binning configuration for histogram charts that groups continuous data into discrete intervals.
/// </summary>
/// <remarks>
///   This class defines the parameters for organizing continuous
///   numeric data into bins (intervals or buckets) for histogram visualization. Binning is essential for creating
///   histograms that display the distribution and frequency of data values across ranges. The configuration
///   includes settings for how interval boundaries are handled (whether intervals are closed on the left or right),
///   overflow and underflow thresholds for values outside the normal range, and the method for determining bin
///   divisions (either by specifying bin width or bin count). This enables flexible histogram creation that can
///   accommodate various data distributions and analysis requirements.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Binning))]
[DataContract]
[XmlRoot("Binning", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(SeriesLayoutProperties))]
public partial class Binning: ModelElement<DXO16DCD.Binning>
{
  /// <summary>
  /// Specifies the interval closed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Binning.IntervalClosed))]
  public IntervalClosedSide? IntervalClosed
  {
    get => GetProperty<IntervalClosedSide>(ref _IntervalClosed, GetBackstageObject()?.IntervalClosed);
    set => SetProperty(ref _IntervalClosed, value);
  }
  private IntervalClosedSide? _IntervalClosed;

  /// <summary>
  /// Specifies the underflow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Binning.Underflow))]
  public string? Underflow
  {
    get => GetProperty(ref _Underflow, GetBackstageObject()?.Underflow);
    set => SetProperty(ref _Underflow, value);
  }
  private string? _Underflow;

  /// <summary>
  /// Specifies the overflow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Binning.Overflow))]
  public string? Overflow
  {
    get => GetProperty(ref _Overflow, GetBackstageObject()?.Overflow);
    set => SetProperty(ref _Overflow, value);
  }
  private string? _Overflow;

  /// <summary>
  /// Specifies the xsddouble.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Binning.Xsddouble))]
  public string? Xsddouble
  {
    get => GetProperty(ref _Xsddouble, GetBackstageObject()?.Xsddouble);
    set => SetProperty(ref _Xsddouble, value);
  }
  private string? _Xsddouble;

  /// <summary>
  /// Specifies the bin count xsdunsigned int.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Binning.BinCountXsdunsignedInt))]
  public string? BinCountXsdunsignedInt
  {
    get => GetProperty(ref _BinCountXsdunsignedInt, GetBackstageObject()?.BinCountXsdunsignedInt);
    set => SetProperty(ref _BinCountXsdunsignedInt, value);
  }
  private string? _BinCountXsdunsignedInt;
}