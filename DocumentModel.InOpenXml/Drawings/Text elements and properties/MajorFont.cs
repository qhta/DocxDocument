namespace DocumentModel.Drawings;
/// <summary>
///   Represents the major font settings for a font scheme, including definitions for Latin, East Asian, complex scripts, and supplemental fonts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.SupplementalFont</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.MajorFont))]
[DataContract]
[XmlRoot("MajorFont", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(FontScheme))]
public partial class MajorFont : SchemeFont<DXD.MajorFont>
{
}
