namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a shape in chart drawings, including text box indication, locking options, and extension data.
/// </summary>
[OpenXmlType(typeof(DXDCD.NonVisualShapeDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualShapeDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(NonVisualShapeProperties))]
public partial class
  NonVisualShapeDrawingProperties: ModelElement<DXDCD.NonVisualShapeDrawingProperties> //: ExtendableElement
{
  /// <summary>
  /// Indicates whether the shape functions as a text box within the drawing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualShapeDrawingProperties.TextBox))]
  public bool? TextBox
  {
    get => GetProperty<bool>(ref _TextBox, GetBackstageObject()?.TextBox);
    set => SetProperty(ref _TextBox, value);
  }
  private bool? _TextBox;

  /// <summary>
  /// Specifies locking options that restrict editing or manipulation of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualShapeDrawingProperties.ShapeLocks))]
  public ShapeLocks? ShapeLocks
  {
    get => GetProperty<ShapeLocks>(ref _ShapeLocks, GetBackstageObject()?.ShapeLocks);
    set => SetProperty(ref _ShapeLocks, value);
  }
  private ShapeLocks? _ShapeLocks;
}