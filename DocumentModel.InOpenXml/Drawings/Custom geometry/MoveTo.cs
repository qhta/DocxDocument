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
  public Point? Point
  {
    get => GetProperty<Point>(ref _Point, GetBackstageElement()?.Point);
    set => SetProperty(ref _Point, value);
  }
  private Point? _Point;
}