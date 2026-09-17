namespace DocumentModel.Drawings;
/// <summary>
///   Indicates that no fill is applied to the parent element.
/// </summary>
[OpenXmlType(typeof(DXD.NoFill))]
[DataContract]
[XmlRoot("NoFill", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(DMD.Diagrams.Background))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(FillOverlay))]
[ChildOf(typeof(FillStyleList))]
[ChildOf(typeof(HiddenLineProperties))]
[ChildOf(typeof(Outline))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.BackgroundFormatting))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
public class NoFill : Fill
{
  /// <summary>
  /// Defines the OpenXmlElementTypes for this fill type, which is DXD.NoFill.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(DXD.NoFill);

  /// <summary>
  /// Indicates that this fill type is not empty, as it does not need any attributes.
  /// </summary>
  /// <returns>Always returns false, indicating that the fill is not empty.</returns>
  public override bool IsEmpty() => false;
}