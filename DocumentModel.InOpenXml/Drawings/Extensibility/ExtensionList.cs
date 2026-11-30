namespace DocumentModel.Drawings;

/// <summary>
/// The <see cref="ExtensionList"/> class represents a collection of extensions that can be applied to various elements within the DocumentModel.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Extension</description></item>
/// <item><description>DocumentModel.OfficeArtExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ExtensionList))]
[DataContract]
[XmlRoot("ExtensionList", Namespace = "DocumentModel")]
[ChildOf(typeof(AudioFromCD))]
[ChildOf(typeof(AudioFromFile))]
[ChildOf(typeof(Backdrop))]
[ChildOf(typeof(BodyProperties))]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualConnectionShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualGraphicFrameDrawingProperties))]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualShapeDrawingProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ColorMappingType))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ColorMapOverride))]
[ChildOf(typeof(DMD.ChartsStyle.TextBodyProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(ColorMap))]
[ChildOf(typeof(ColorMappingType))]
[ChildOf(typeof(ColorScheme))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(DefaultShapeDefinitionType))]
[ChildOf(typeof(DMD.Diagrams.Scene3D))]
[ChildOf(typeof(DMD.Diagrams.Shape3D))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(FontScheme))]
[ChildOf(typeof(GraphicFrameLocks))]
[ChildOf(typeof(GroupShapeLocks))]
[ChildOf(typeof(HiddenScene3D))]
[ChildOf(typeof(HiddenShape3D))]
[ChildOf(typeof(LineDefault))]
[ChildOf(typeof(MajorFont))]
[ChildOf(typeof(MinorFont))]
[ChildOf(typeof(NonVisualDrawingShapeProperties<>))]
[ChildOf(typeof(ObjectDefaults))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.NonVisualDrawingShapeProperties))]
[ChildOf(typeof(OverrideColorMapping))]
[ChildOf(typeof(ParagraphProperties))]
[ChildOf(typeof(PictureLocks))]
[ChildOf(typeof(QuickTimeFromFile))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(Scene3DType))]
[ChildOf(typeof(Shape3DType))]
[ChildOf(typeof(ShapeDefault))]
[ChildOf(typeof(ShapeLocks))]
[ChildOf(typeof(SupplementalFonts))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(TextDefault))]
[ChildOf(typeof(ThemeElements))]
[ChildOf(typeof(VideoFromFile))]
[ChildOf(typeof(DMWD.GraphicFrame))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
[ChildOf(typeof(DMWD.NonVisualConnectorProperties))]
[ChildOf(typeof(DMWD.NonVisualDrawingShapeProperties))]
[ChildOf(typeof(DMWD.NonVisualGraphicFrameDrawingProperties))]
[ChildOf(typeof(DMWD.NonVisualGraphicFrameProperties))]
[ChildOf(typeof(DMWD.TextBodyProperties))]
public partial class ExtensionList : ExtensionList<Extension, DXD.ExtensionList, DXD.Extension>
{

}
