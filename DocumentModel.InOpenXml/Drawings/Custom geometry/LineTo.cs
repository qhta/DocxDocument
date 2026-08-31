namespace DocumentModel.Drawings;

/// <summary>
///   Represents a command to draw a straight line to a specified point.
/// </summary>
[OpenXmlType(typeof(DXD.LineTo))]
[DataContract]
[XmlRoot("LineTo", Namespace = "DocumentModel.Drawings")]
public partial class LineTo: ModelElement<DXD.LineTo>
{
  /// <summary>
  ///   End point of the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineTo.Point))]
  public AdjustPoint2DType? Point
  {
    get => _Point ??= (AdjustPoint2DType?)GetProperty<AdjustPoint2DType?>(GetBackstageElement()?.Point);
    set => UpdateField(ref _Point, value, nameof(Point));
  }

  private AdjustPoint2DType? _Point;
}