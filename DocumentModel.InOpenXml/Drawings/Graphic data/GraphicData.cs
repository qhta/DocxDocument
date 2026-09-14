namespace DocumentModel.Drawings;
/// <summary>
///   Represents data for a graphic object, including its Uniform Resource Identifier.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomXml.SchemaLibrary</description></item>
/// <item><description>DocumentModel.Drawings.BackgroundProperties</description></item>
/// <item><description>DocumentModel.Drawings.Blip</description></item>
/// <item><description>DocumentModel.Drawings.CameraTool</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ContentPart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.CategoryFilterExceptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartSpace</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabelFieldTable</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabelsRange</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredAreaSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredBarSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredBubbleSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredCategoryTitle</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredLineSeriesExtension</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredPieSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredRadarSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredScatterSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredSeriesTitle</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredSurfaceSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FormulaReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FullReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.InvertSolidFillFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.LevelReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat3</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PivotOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SketchOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.UserShapes</description></item>
/// <item><description>DocumentModel.Drawings.ChartsStyle.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ClassificationOutcome</description></item>
/// <item><description>DocumentModel.Drawings.CompatExtension</description></item>
/// <item><description>DocumentModel.Drawings.CreationId</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ColorDefinition</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.DataModelRoot</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.LayoutDefinition</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.NumberDiagramInfoList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.RelationshipIds</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.StyleDefinition</description></item>
/// <item><description>DocumentModel.Drawings.Graphic</description></item>
/// <item><description>DocumentModel.Drawings.HiddenEffectsProperties</description></item>
/// <item><description>DocumentModel.Drawings.HiddenLineProperties</description></item>
/// <item><description>DocumentModel.Drawings.HiddenScene3D</description></item>
/// <item><description>DocumentModel.Drawings.HiddenShape3D</description></item>
/// <item><description>DocumentModel.Drawings.ImageProperties</description></item>
/// <item><description>DocumentModel.Drawings.LineSketchStyleProperties</description></item>
/// <item><description>DocumentModel.Drawings.LiveFeedProperties</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualGroupProperties</description></item>
/// <item><description>DocumentModel.Drawings.ObjectProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.DataModelExtensionBlock</description></item>
/// <item><description>DocumentModel.Drawings.Office.Drawing</description></item>
/// <item><description>DocumentModel.Drawings.Office.OEmbedShared</description></item>
/// <item><description>DocumentModel.Drawings.Office.ScriptLink</description></item>
/// <item><description>DocumentModel.Drawings.PictureAttributionSourceURL</description></item>
/// <item><description>DocumentModel.Drawings.Pictures.Picture</description></item>
/// <item><description>DocumentModel.Drawings.Pictures.ShapeStyle</description></item>
/// <item><description>DocumentModel.Drawings.PredecessorDrawingElementReference</description></item>
/// <item><description>DocumentModel.Drawings.SignatureLine</description></item>
/// <item><description>DocumentModel.Drawings.SVG.SVGBlip</description></item>
/// <item><description>DocumentModel.Drawings.Theme</description></item>
/// <item><description>DocumentModel.Drawings.ThemeOverride</description></item>
/// <item><description>DocumentModel.Drawings.WebVideoProperty</description></item>
/// <item><description>DocumentModel.Math.MathProperties</description></item>
/// <item><description>DocumentModel.Math.OfficeMath</description></item>
/// <item><description>DocumentModel.Math.Paragraph</description></item>
/// <item><description>DocumentModel.ThemeFamily</description></item>
/// <item><description>DocumentModel.Vml.Arc</description></item>
/// <item><description>DocumentModel.Vml.Background</description></item>
/// <item><description>DocumentModel.Vml.Callout</description></item>
/// <item><description>DocumentModel.Vml.ClipPath</description></item>
/// <item><description>DocumentModel.Vml.Complex</description></item>
/// <item><description>DocumentModel.Vml.Curve</description></item>
/// <item><description>DocumentModel.Vml.Diagram</description></item>
/// <item><description>DocumentModel.Vml.Extrusion</description></item>
/// <item><description>DocumentModel.Vml.Fill</description></item>
/// <item><description>DocumentModel.Vml.FillExtendedProperties</description></item>
/// <item><description>DocumentModel.Vml.Formulas</description></item>
/// <item><description>DocumentModel.Vml.Group</description></item>
/// <item><description>DocumentModel.Vml.ImageData</description></item>
/// <item><description>DocumentModel.Vml.ImageFile</description></item>
/// <item><description>DocumentModel.Vml.Ink</description></item>
/// <item><description>DocumentModel.Vml.Line</description></item>
/// <item><description>DocumentModel.Vml.Lock</description></item>
/// <item><description>DocumentModel.Vml.OleObject</description></item>
/// <item><description>DocumentModel.Vml.Oval</description></item>
/// <item><description>DocumentModel.Vml.Path</description></item>
/// <item><description>DocumentModel.Vml.PolyLine</description></item>
/// <item><description>DocumentModel.Vml.Rectangle</description></item>
/// <item><description>DocumentModel.Vml.RoundRectangle</description></item>
/// <item><description>DocumentModel.Vml.Shadow</description></item>
/// <item><description>DocumentModel.Vml.Shape</description></item>
/// <item><description>DocumentModel.Vml.ShapeDefaults</description></item>
/// <item><description>DocumentModel.Vml.ShapeHandles</description></item>
/// <item><description>DocumentModel.Vml.ShapeLayout</description></item>
/// <item><description>DocumentModel.Vml.ShapeType</description></item>
/// <item><description>DocumentModel.Vml.SignatureLine</description></item>
/// <item><description>DocumentModel.Vml.Skew</description></item>
/// <item><description>DocumentModel.Vml.Stroke</description></item>
/// <item><description>DocumentModel.Vml.TextBox</description></item>
/// <item><description>DocumentModel.Vml.TextPath</description></item>
/// <item><description>DocumentModel.WebExtensions.WebExtension</description></item>
/// <item><description>DocumentModel.Wordprocessing.Comments</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentsEx</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.DocumentSettings</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Anchor</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Inline</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.RelativeHeight</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.RelativeWidth</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingCanvas</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingGroup</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingShape</description></item>
/// <item><description>DocumentModel.Wordprocessing.Endnotes</description></item>
/// <item><description>DocumentModel.Wordprocessing.FontTable</description></item>
/// <item><description>DocumentModel.Wordprocessing.Footnotes</description></item>
/// <item><description>DocumentModel.Wordprocessing.GlossaryDocument</description></item>
/// <item><description>DocumentModel.Wordprocessing.Numbering</description></item>
/// <item><description>DocumentModel.Wordprocessing.OEmbed</description></item>
/// <item><description>DocumentModel.Wordprocessing.People</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtContentCheckBox</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtRepeatedSection</description></item>
/// <item><description>DocumentModel.Wordprocessing.Styles</description></item>
/// <item><description>DocumentModel.Wordprocessing.Vml.TextWrap</description></item>
/// <item><description>DocumentModel.Wordprocessing.WebSettings</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.GraphicData))]
[DataContract]
[XmlRoot("GraphicData", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Graphic))]
public partial class GraphicData : ModelElementWithItems<DXD.GraphicData>
{

  /// <summary>
  ///   Uniform Resource Identifier for the graphic object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicData.Uri))]
  public string? UriString
  {
    get => GetProperty(ref _UriString, GetBackstageObject()?.Uri);
    set => SetProperty(ref _UriString, value);
  }
  private string? _UriString;
}
