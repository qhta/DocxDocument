namespace DocumentModel.Drawings;

/// <summary>
///   Represents a command to move the current path to a specified point without drawing a line.
/// </summary>
[OpenXmlType(typeof(DXD.MoveTo))]
[DataContract]
[XmlRoot("MoveTo", Namespace = "DocumentModel.Drawings")]
public partial class MoveTo: ModelElement<DXD.MoveTo>
{
  /// <summary>
  ///   Destination point for the move operation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.MoveTo.Point))]
  public AdjustPoint2DType? Point
  {
    get => _Point ??= (AdjustPoint2DType?)GetProperty<AdjustPoint2DType?>(GetBackstageElement()?.Point);
    set => UpdateField(ref _Point, value, nameof(Point));
  }

  private AdjustPoint2DType? _Point;
}