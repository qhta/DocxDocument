namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the previous version of paragraph mark run properties, used in <see cref = "ParagraphMarkRunPropertiesChange"/>.
/// This class extends <see cref = "BaseParagraphMarkRunProperties"/> and is used to store the state of paragraph mark formatting before a tracked change, enabling comparison and revision management in WordprocessingML documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.ConflictDeletion</description></item>
/// <item><description>DocumentModel.Wordprocessing.ConflictInsertion</description></item>
/// <item><description>DocumentModel.Wordprocessing.Deleted</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.FillTextEffect</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Glow</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Reflection</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Scene3D</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Shadow</description></item>
/// <item><description>DocumentModel.Wordprocessing.EastAsianLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.FitText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Inserted</description></item>
/// <item><description>DocumentModel.Wordprocessing.Languages</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFrom</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveTo</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunFonts</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.StylisticSets</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousParagraphMarkRunProperties))]
[DataContract]
[XmlRoot("PreviousParagraphMarkRunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(ParagraphMarkRunPropertiesChange))]
public partial class PreviousParagraphMarkRunProperties : BaseParagraphMarkRunProperties<DXW.PreviousParagraphMarkRunProperties>
{
}
