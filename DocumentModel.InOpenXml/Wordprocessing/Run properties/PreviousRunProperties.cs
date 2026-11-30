namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the previous version of run properties, used in <see cref = "RunPropertiesChange"/>.
/// This class extends <see cref = "ExtBaseRunProperties"/> and is used to store the state of run formatting before a tracked change, enabling comparison and revision management in WordprocessingML documents.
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
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.StylisticSets</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousRunProperties))]
[DataContract]
[XmlRoot("PreviousRunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(RunPropertiesChange))]
public partial class PreviousRunProperties : ExtBaseRunProperties<DXW.PreviousRunProperties>
{
}
