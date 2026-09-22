using DocumentModel.Drawings.Office;

namespace DocumentModel.Drawings;
/// <summary>
///   Defines the DataModelExtension class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Office.DataModelExtensionBlock</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.DataModelExtension))]
[DataContract]
[XmlRoot("DataModelExtension", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.DataModelExtensionList))]
public partial class DataModelExtension : Extension<DXD.DataModelExtension>
{
  /// <summary>
  /// Data Model Extension Block.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.DataModelExtensionBlock))]
  public DataModelExtensionBlock? DataModelExtensionBlock
  {
    get => GetProperty(ref _DataModelExtensionBlock);
    set => SetProperty(ref _DataModelExtensionBlock, value);
  }
  private DataModelExtensionBlock? _DataModelExtensionBlock;

  /// <summary>
  /// Recolor Images.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.RecolorImages))]
  public bool? RecolorImages
  {
    get => GetProperty(ref _RecolorImages);
    set => SetProperty(ref _RecolorImages, value);
  }
  private bool? _RecolorImages;
}
