namespace DocumentModel.Wordprocessing.VBA;
/// <summary>
/// Represents a collection of macro data structures (Mcd) for VBA in a Wordprocessing document.
/// This class provides access to and management of <see cref = "Mcd"/> elements, enabling the storage and organization of supplementary macro-related data for VBA-enabled documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.VBA.Mcd</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOW.Mcds))]
[DataContract]
[XmlRoot("Mcds", Namespace = "DocumentModel.Wordprocessing.VBA")]
[ChildOf(typeof(VbaSuppData))]
public partial class Mcds : ModelElementCollection<Mcd, DXOW.Mcds, DXOW.Mcd>
{
}
