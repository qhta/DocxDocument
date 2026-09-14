namespace DocumentModel.Drawings;

/// <summary>
///   Represents a command to draw a straight line to a specified point.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Point</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.LineTo))]
[DataContract]
[XmlRoot("LineTo", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Path))]
public partial class LineTo: ModelElement<DXD.LineTo>
{
  /// <summary>
  ///   End point of the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LineTo.Point))]
  public Point? Point
  {
    get => GetProperty<Point>(ref _Point, GetBackstageObject()?.Point);
    set => SetProperty(ref _Point, value);
  }
  private Point? _Point;
}
