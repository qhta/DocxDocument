namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents run properties for the paragraph mark, used in <see cref = "ParagraphProperties"/>.
/// This class extends <see cref = "BaseParagraphMarkRunProperties"/> and provides support for revision tracking of paragraph mark formatting changes.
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
/// <item><description>DocumentModel.Wordprocessing.ParagraphMarkRunPropertiesChange</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunFonts</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.StylisticSets</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.ParagraphMarkRunProperties))]
[DataContract]
[XmlRoot("ParagraphMarkRunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(ParagraphProperties))]
public partial class ParagraphMarkRunProperties: BaseParagraphMarkRunProperties<DXW.ParagraphMarkRunProperties>
{
  /// <summary>
  /// Set of run properties applied to the glyph representing the physical location of the paragraph mark, attributed to a revision by a specific author at a specific time. Contains the set of properties tracked as a specific set of revisions by one author.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphMarkRunPropertiesChange))]
  public ParagraphMarkRunPropertiesChange? ParagraphMarkRunPropertiesChange 
  {
    get => GetElement<ParagraphMarkRunPropertiesChange?, DXW.ParagraphMarkRunProperties>(ref _ParagraphMarkRunPropertiesChange, GetBackstageObject());
      set => SetProperty(ref _ParagraphMarkRunPropertiesChange, value);
    }
  private ParagraphMarkRunPropertiesChange? _ParagraphMarkRunPropertiesChange;
}
