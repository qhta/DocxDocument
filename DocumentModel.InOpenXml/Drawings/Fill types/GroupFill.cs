namespace DocumentModel.Drawings;
/// <summary>
///   Specifies that the parent element is part of a group and should inherit the fill properties of the group.
/// </summary>
[OpenXmlType(typeof(DXD.GroupFill))]
[DataContract]
[XmlRoot("GroupFill", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(DMD.Diagrams.Background))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(FillOverlay))]
[ChildOf(typeof(FillStyleList))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.BackgroundFormatting))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
public class GroupFill : Fill
{
  /// <summary>
  ///  Specifies the OpenXmlElement type for this GroupFill class.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(DXD.GroupFill);
}