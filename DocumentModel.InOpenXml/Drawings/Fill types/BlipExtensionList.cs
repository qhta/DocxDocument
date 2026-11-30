namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of extensions specific to BLIP (Binary Large Image or Picture) elements
/// in DrawingML. These extensions enable enhanced image features, modern image formats, and advanced
/// image processing capabilities while maintaining backward compatibility with older Office versions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.BlipExtensionList))]
[DataContract]
[XmlRoot("BlipExtensionList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class BlipExtensionList : ExtensionList<BlipExtension, DXD.BlipExtensionList, DXD.BlipExtension>
{
  /// <summary>
  /// Initializes a new instance of the <see cref="BlipExtensionList"/> class.
  /// </summary>
  public BlipExtensionList(): base() { }
}
