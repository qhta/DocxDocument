namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents picture formatting options for chart elements.
///   This class allows configuration of how pictures are applied to different parts of a chart, as well as the format and stacking behavior of the images.
/// </summary>
[OpenXmlType(typeof(DXDC.PictureOptions))]
[DataContract]
[XmlRoot("PictureOptions", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BackWall))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(DataPoint))]
[ChildOf(typeof(Floor))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(SideWall))]
[ChildOf(typeof(SurfaceChartSeries))]
[ChildOf(typeof(SurfaceType))]
public partial class PictureOptions: ModelElement<DXDC.PictureOptions>
{
  /// <summary>
  ///   Indicates whether the picture is applied to the front faces of the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PictureOptions.ApplyToFront))]
  public bool? ApplyToFront
  {
    get => GetProperty<bool>(ref _ApplyToFront, GetBackstageObject()?.ApplyToFront);
    set => SetProperty(ref _ApplyToFront, value);
  }
  private bool? _ApplyToFront;

  /// <summary>
  ///   Indicates whether the picture is applied to the side faces of the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PictureOptions.ApplyToSides))]
  public bool? ApplyToSides
  {
    get => GetProperty<bool>(ref _ApplyToSides, GetBackstageObject()?.ApplyToSides);
    set => SetProperty(ref _ApplyToSides, value);
  }
  private bool? _ApplyToSides;

  /// <summary>
  ///   Indicates whether the picture is applied to the end faces of the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PictureOptions.ApplyToEnd))]
  public bool? ApplyToEnd
  {
    get => GetProperty<bool>(ref _ApplyToEnd, GetBackstageObject()?.ApplyToEnd);
    set => SetProperty(ref _ApplyToEnd, value);
  }
  private bool? _ApplyToEnd;

  /// <summary>
  ///   Specifies the format in which the picture is rendered on the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PictureOptions.PictureFormat))]
  public PictureFormat? PictureFormat
  {
    get => GetProperty<PictureFormat>(ref _PictureFormat, GetBackstageObject()?.PictureFormat);
    set => SetProperty(ref _PictureFormat, value);
  }
  private PictureFormat? _PictureFormat;

  /// <summary>
  ///   Defines the unit value for stacking pictures, controlling how images are repeated or stretched along the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PictureOptions.PictureStackUnit))]
  public Double? PictureStackUnit
  {
    get => GetProperty<Double>(ref _PictureStackUnit, GetBackstageObject()?.PictureStackUnit);
    set => SetProperty(ref _PictureStackUnit, value);
  }
  private Double? _PictureStackUnit;
}