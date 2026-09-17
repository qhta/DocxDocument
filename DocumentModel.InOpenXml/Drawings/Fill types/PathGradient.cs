namespace DocumentModel.Drawings;
/// <summary>
///   Represents a path gradient fill, which uses a gradient that follows a specified path and can be limited to a rectangle.
/// </summary>
[OpenXmlType(typeof(DXD.PathGradientFill))]
[DataContract]
[XmlRoot("PathGradientFill", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.GradientFill))]
public partial class PathGradient : ModelElement<DXD.PathGradientFill>
{
  /// <summary>
  ///   Type of path used for the gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PathGradientFill.Path))]
  public PathShade? Path
  {
    get => GetProperty(ref _Path, GetBackstageObject()?.Path);
    set => SetProperty(ref _Path, value);
  }
  private PathShade? _Path;

  /// <summary>
  ///   Rectangle that limits the area affected by the gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PathGradientFill.FillToRectangle))]
  public FillToRectangle? FillToRectangle
  {
    get => GetProperty(ref _FillToRectangle, (GetBackstageObject() as DXD.PathGradientFill)?.FillToRectangle);
    set => SetProperty(ref _FillToRectangle, value);
  }
  private FillToRectangle? _FillToRectangle;
}
