namespace DocumentModel.Drawings;

/// <summary>
///   Represents a 2D point with X and Y coordinates.
/// </summary>
[OpenXmlType(typeof(DXD.Point2DType))]
public partial class Point2DType<T>: ModelElement<T> where T: DXD.Point2DType
{
  /// <summary>
  ///   X-axis coordinate of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Point2DType.X))]
  public Int64? X
  {
    get => GetProperty<Int64>(ref _X, GetBackstageObject()?.X);
    set => SetProperty(ref _X, value);
  }
  private Int64? _X;

  /// <summary>
  ///   Y-axis coordinate of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Point2DType.Y))]
  public Int64? Y
  {
    get => GetProperty<Int64>(ref _Y, GetBackstageObject()?.Y);
    set => SetProperty(ref _Y, value);
  }
  private Int64? _Y;
}

///// <summary>
///// Concrete class of Point2DType for use in the DocumentModel.Drawings namespace.
///// </summary>
//[OpenXmlType(typeof(DXD.Point2DType))]
//[DataContract]
//[XmlRoot("Point2DType", Namespace = "DocumentModel.Drawings")]
//public partial class Point2DType : Point2DType<DXD.Point2DType>
//{}
