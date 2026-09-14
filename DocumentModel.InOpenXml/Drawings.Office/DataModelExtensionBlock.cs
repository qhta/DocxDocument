namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the DataModelExtensionBlock Class.
/// </summary>
[OpenXmlType(typeof(DXOD.DataModelExtensionBlock))]
[DataContract]
[XmlRoot("DataModelExtensionBlock", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(DMD.DataModelExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class DataModelExtensionBlock: ModelElement<DXOD.DataModelExtensionBlock>
{
  /// <summary>
  ///   relId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.DataModelExtensionBlock.RelId))]
  public string? RelId
  {
    get => GetProperty(ref _RelId, GetBackstageObject()?.RelId);
    set => SetProperty(ref _RelId, value);
  }
  private string? _RelId;

  /// <summary>
  ///   minVer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.DataModelExtensionBlock.MinVer))]
  public string? MinVer
  {
    get => GetProperty(ref _MinVer, GetBackstageObject()?.MinVer);
    set => SetProperty(ref _MinVer, value);
  }
  private string? _MinVer;
}