using DocumentModel.Drawings.Office;

namespace DocumentModel.Drawings;
/// <summary>
///   Defines the DataModelExtension class.
/// </summary>
[OpenXmlType(typeof(DXD.DataModelExtension))]
[DataContract]
[XmlRoot("DataModelExtension", Namespace = "DocumentModel.Drawings")]
public partial class DataModelExtension : Extension<DXD.DataModelExtension>
{
  /// <summary>
  /// Data Model Extension Block.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.DataModelExtensionBlock))]
  public DataModelExtensionBlock? DataModelExtensionBlock
  {
    get => GetElement<DataModelExtensionBlock?, DXOD.DataModelExtensionBlock>(ref _DataModelExtensionBlock, GetBackstageElement());
    set => UpdateField(ref _DataModelExtensionBlock, value);
  }
  private DataModelExtensionBlock? _DataModelExtensionBlock;

  /// <summary>
  /// Recolor Images.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.RecolorImages))]
  public bool? RecolorImages
  {
    get => GetElement<bool?, DocumentFormat.OpenXml.Office2010.Drawing.Diagram.RecolorImages>(ref _RecolorImages, GetBackstageElement());
    set => UpdateField(ref _RecolorImages, value);
  }
  private bool? _RecolorImages;
}