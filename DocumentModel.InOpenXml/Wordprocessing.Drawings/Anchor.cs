namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents an anchor element used to position and manage drawing objects within a WordprocessingML document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualGraphicFrameDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.EffectExtent</description></item>
/// <item><description>DocumentModel.Drawings.Extent</description></item>
/// <item><description>DocumentModel.Drawings.Graphic</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.DocProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.NonVisualGraphicFrameDrawingProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.RelativeHeight</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.RelativeWidth</description></item>
/// </list>
/// </remarks>
[DataContract]
[XmlRoot("Anchor", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[OpenXmlType(typeof(DXDW.Anchor))]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMW.Drawing))]
public partial class Anchor : ModelElement<DXDW.Anchor>
{

}
