namespace DocumentModel.Wordprocessing.VBA;

/// <summary>
///   Defines the DocEvents Class.
/// </summary>
[OpenXmlType(typeof(DXOW.DocEvents))]
[DataContract]
[XmlRoot("DocEvents", Namespace = "DocumentModel.Wordprocessing.VBA")]
[ChildOf(typeof(VbaSuppData))]
public class DocEvents: ModelElement<DXOW.DocEvents>
{
  /// <summary>
  ///   EventDocNewXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocNewXsdString))]
  public string? EventDocNewXsdString
  {
    get => GetProperty(ref _EventDocNewXsdString, GetBackstageObject()?.EventDocNewXsdString);
    set => SetProperty(ref _EventDocNewXsdString, value);
  }
  private string? _EventDocNewXsdString;

  /// <summary>
  ///   EventDocOpenXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocOpenXsdString))]
  public string? EventDocOpenXsdString
  {
    get => GetProperty(ref _EventDocOpenXsdString, GetBackstageObject()?.EventDocOpenXsdString);
    set => SetProperty(ref _EventDocOpenXsdString, value);
  }
  private string? _EventDocOpenXsdString;

  /// <summary>
  ///   EventDocCloseXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocCloseXsdString))]
  public string? EventDocCloseXsdString
  {
    get => GetProperty(ref _EventDocCloseXsdString, GetBackstageObject()?.EventDocCloseXsdString);
    set => SetProperty(ref _EventDocCloseXsdString, value);
  }
  private string? _EventDocCloseXsdString;

  /// <summary>
  ///   EventDocSyncXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocSyncXsdString))]
  public string? EventDocSyncXsdString
  {
    get => GetProperty(ref _EventDocSyncXsdString, GetBackstageObject()?.EventDocSyncXsdString);
    set => SetProperty(ref _EventDocSyncXsdString, value);
  }
  private string? _EventDocSyncXsdString;

  /// <summary>
  ///   EventDocXmlAfterInsertXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocXmlAfterInsertXsdString))]
  public string? EventDocXmlAfterInsertXsdString
  {
    get => GetProperty(ref _EventDocXmlAfterInsertXsdString, GetBackstageObject()?.EventDocXmlAfterInsertXsdString);
    set => SetProperty(ref _EventDocXmlAfterInsertXsdString, value);
  }
  private string? _EventDocXmlAfterInsertXsdString;

  /// <summary>
  ///   EventDocXmlBeforeDeleteXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocXmlBeforeDeleteXsdString))]
  public string? EventDocXmlBeforeDeleteXsdString
  {
    get => GetProperty(ref _EventDocXmlBeforeDeleteXsdString, GetBackstageObject()?.EventDocXmlBeforeDeleteXsdString);
    set => SetProperty(ref _EventDocXmlBeforeDeleteXsdString, value);
  }
  private string? _EventDocXmlBeforeDeleteXsdString;

  /// <summary>
  ///   EventDocContentControlAfterInsertXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlAfterInsertXsdString))]
  public string? EventDocContentControlAfterInsertXsdString
  {
    get => GetProperty(ref _EventDocContentControlAfterInsertXsdString, GetBackstageObject()?.EventDocContentControlAfterInsertXsdString);
    set => SetProperty(ref _EventDocContentControlAfterInsertXsdString, value);
  }
  private string? _EventDocContentControlAfterInsertXsdString;

  /// <summary>
  ///   EventDocContentControlBeforeDeleteXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlBeforeDeleteXsdString))]
  public string? EventDocContentControlBeforeDeleteXsdString
  {
    get => GetProperty(ref _EventDocContentControlBeforeDeleteXsdString, GetBackstageObject()?.EventDocContentControlBeforeDeleteXsdString);
    set => SetProperty(ref _EventDocContentControlBeforeDeleteXsdString, value);
  }
  private string? _EventDocContentControlBeforeDeleteXsdString;

  /// <summary>
  ///   EventDocContentControlOnExistXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlOnExistXsdString))]
  public string? EventDocContentControlOnExistXsdString
  {
    get => GetProperty(ref _EventDocContentControlOnExistXsdString, GetBackstageObject()?.EventDocContentControlOnExistXsdString);
    set => SetProperty(ref _EventDocContentControlOnExistXsdString, value);
  }
  private string? _EventDocContentControlOnExistXsdString;

  /// <summary>
  ///   EventDocContentControlOnEnterXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlOnEnterXsdString))]
  public string? EventDocContentControlOnEnterXsdString
  {
    get => GetProperty(ref _EventDocContentControlOnEnterXsdString, GetBackstageObject()?.EventDocContentControlOnEnterXsdString);
    set => SetProperty(ref _EventDocContentControlOnEnterXsdString, value);
  }
  private string? _EventDocContentControlOnEnterXsdString;

  /// <summary>
  ///   EventDocStoreUpdateXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocStoreUpdateXsdString))]
  public string? EventDocStoreUpdateXsdString
  {
    get => GetProperty(ref _EventDocStoreUpdateXsdString, GetBackstageObject()?.EventDocStoreUpdateXsdString);
    set => SetProperty(ref _EventDocStoreUpdateXsdString, value);
  }
  private string? _EventDocStoreUpdateXsdString;

  /// <summary>
  ///   EventDocContentControlUpdateXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlUpdateXsdString))]
  public string? EventDocContentControlUpdateXsdString
  {
    get => GetProperty(ref _EventDocContentControlUpdateXsdString, GetBackstageObject()?.EventDocContentControlUpdateXsdString);
    set => SetProperty(ref _EventDocContentControlUpdateXsdString, value);
  }
  private string? _EventDocContentControlUpdateXsdString;

  /// <summary>
  ///   EventDocBuildingBlockAfterInsertXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocBuildingBlockAfterInsertXsdString))]
  public string? EventDocBuildingBlockAfterInsertXsdString
  {
    get => GetProperty(ref _EventDocBuildingBlockAfterInsertXsdString, GetBackstageObject()?.EventDocBuildingBlockAfterInsertXsdString);
    set => SetProperty(ref _EventDocBuildingBlockAfterInsertXsdString, value);
  }
  private string? _EventDocBuildingBlockAfterInsertXsdString;
}