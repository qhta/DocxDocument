namespace DocumentModel.Drawings;

/// <summary>
/// The <see cref="ExtensionList"/> class represents a collection of extensions that can be applied to various elements within the DocumentModel.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Extension<T></description></item>
/// <item><description>DocumentModel.OfficeArtExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ExtensionList))]
[DataContract]
[XmlRoot("ExtensionList", Namespace = "DocumentModel")]
public class ExtensionList : ExtensionList<Extension, DXD.ExtensionList, DXD.Extension>
{

}
