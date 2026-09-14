namespace DocumentModel.Drawings;

/// <summary>
///   Represents a command to move the current path to a specified point without drawing a line.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Point</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.MoveTo))]
[DataContract]
[XmlRoot("MoveTo", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Path))]
public partial class MoveTo: ModelElement<DXD.MoveTo>
{
  /// <summary>
  ///   Destination point for the move operation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.MoveTo.Point))]
  public Point? Point
  {
    get => GetProperty<Point>(ref _Point, GetBackstageObject()?.Point);
    set => SetProperty(ref _Point, value);
  }
  private Point? _Point;
}
