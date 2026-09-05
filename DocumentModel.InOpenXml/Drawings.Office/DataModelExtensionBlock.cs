namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the DataModelExtensionBlock Class.
/// </summary>
[OpenXmlType(typeof(DXOD.DataModelExtensionBlock))]
[DataContract]
[XmlRoot("DataModelExtensionBlock", Namespace = "DocumentModel.Drawings.Office")]
public partial class DataModelExtensionBlock: ModelElement<DXOD.DataModelExtensionBlock>
{
  /// <summary>
  ///   relId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.DataModelExtensionBlock.RelId))]
  public string? RelId
  {
    get => GetStringProperty(ref _RelId, GetBackstageElement()?.RelId);
    set => UpdateStringField(ref _RelId, value);
  }

  private string? _RelId;

  /// <summary>
  ///   minVer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.DataModelExtensionBlock.MinVer))]
  public string? MinVer
  {
    get => GetStringProperty(ref _MinVer, GetBackstageElement()?.MinVer);
    set => UpdateStringField(ref _MinVer, value);
  }

  private string? _MinVer;
}