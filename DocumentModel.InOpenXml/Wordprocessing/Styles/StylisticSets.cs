namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of stylistic sets in a Wordprocessing document.
/// This class provides access to and management of <see cref = "StyleSet"/> elements, enabling advanced configuration and organization of stylistic sets for document formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.StyleSet</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.StylisticSets))]
[DataContract]
[XmlRoot("StylisticSets", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(ParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousRunProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(TableStyleRunProperties))]
public class StylisticSets : ModelElementCollection<StyleSet, DXO10W.StylisticSets, DXO10W.StyleSet>
{
  public override bool IsEmpty()
  {
    return base.IsEmpty();
  }
}
