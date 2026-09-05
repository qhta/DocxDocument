namespace DocumentModel.Drawings;

/// <summary>
///   Represents a 2D point with X and Y coordinates.
/// </summary>
[OpenXmlType(typeof(DXD.Point2DType))]
[DataContract]
[XmlRoot("Point2DType", Namespace = "DocumentModel.Drawings")]
public partial class Point2DType: ModelElement<DXD.Point2DType>
{
  /// <summary>
  ///   X-axis coordinate of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Point2DType.X))]
  public Int64? X
  {
    get => GetValueProperty<Int64>(ref _X, GetBackstageElement()?.X);
    set => UpdateField(ref _X, value);
  }

  private Int64? _X;

  /// <summary>
  ///   Y-axis coordinate of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Point2DType.Y))]
  public Int64? Y
  {
    get => GetValueProperty<Int64>(ref _Y, GetBackstageElement()?.Y);
    set => UpdateField(ref _Y, value);
  }

  private Int64? _Y;
}