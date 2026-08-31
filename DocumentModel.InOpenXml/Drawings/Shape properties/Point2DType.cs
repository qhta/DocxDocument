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
    get => _X ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.X);
    set => UpdateField(ref _X, value, nameof(X));
  }

  private Int64? _X;

  /// <summary>
  ///   Y-axis coordinate of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Point2DType.Y))]
  public Int64? Y
  {
    get => _Y ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Y);
    set => UpdateField(ref _Y, value, nameof(Y));
  }

  private Int64? _Y;
}