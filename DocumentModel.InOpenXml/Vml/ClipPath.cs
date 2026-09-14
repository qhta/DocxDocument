namespace DocumentModel.Vml;

/// <summary>
///   Shape Clipping Path.
/// </summary>
[OpenXmlType(typeof(DXVO.ClipPath))]
[DataContract]
[XmlRoot("ClipPath", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(Group))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeType))]
public partial class ClipPath: ModelElement<DXVO.ClipPath>
{
  /// <summary>
  ///   Path Definition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ClipPath.Value))]
  public string? Value
  {
    get => GetProperty(ref _Value, GetBackstageObject()?.Value);
    set => SetProperty(ref _Value, value);
  }
  private string? _Value;
}