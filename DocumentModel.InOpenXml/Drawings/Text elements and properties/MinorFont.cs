namespace DocumentModel.Drawings;
/// <summary>
///   Represents the minor font settings for a font scheme, including definitions for Latin, East Asian, complex scripts, and supplemental fonts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.SupplementalFont</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.MinorFont))]
[DataContract]
[XmlRoot("MinorFont", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(FontScheme))]
public partial class MinorFont : SchemeFont<DXD.MinorFont>
{
}
