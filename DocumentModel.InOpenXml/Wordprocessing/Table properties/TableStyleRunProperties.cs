namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents run properties declared in a table style for a Wordprocessing document.
/// This class provides formatting options for text runs within tables, such as font, size, color, and effects, enabling advanced styling and conditional formatting for table content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Drawings.FillTextEffect</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Glow</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Reflection</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Scene3D</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Shadow</description></item>
/// <item><description>DocumentModel.Wordprocessing.EastAsianLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.FitText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Languages</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunFonts</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunPropertiesChange</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.StylisticSets</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.RunProperties))]
[DataContract]
[XmlRoot("TableStyleRunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.ControlProperties))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(DeletedMathControl))]
[ChildOf(typeof(InsertedMathControl))]
[ChildOf(typeof(MathControlMoveType))]
[ChildOf(typeof(MoveFromMathControl))]
[ChildOf(typeof(MoveToMathControl))]
[ChildOf(typeof(Run))]
[ChildOf(typeof(SdtEndCharProperties))]
[ChildOf(typeof(SdtProperties))]
public partial class TableStyleRunProperties : ExtBaseRunProperties<DXW.RunProperties>
{
}
