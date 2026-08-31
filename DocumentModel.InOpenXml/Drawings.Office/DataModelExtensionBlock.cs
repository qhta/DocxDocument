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
    get => _RelId ??= (string?)GetProperty<string?>(GetBackstageElement()?.RelId);
    set => UpdateField(ref _RelId, value, nameof(RelId));
  }

  private string? _RelId;

  /// <summary>
  ///   minVer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.DataModelExtensionBlock.MinVer))]
  public string? MinVer
  {
    get => _MinVer ??= (string?)GetProperty<string?>(GetBackstageElement()?.MinVer);
    set => UpdateField(ref _MinVer, value, nameof(MinVer));
  }

  private string? _MinVer;
}