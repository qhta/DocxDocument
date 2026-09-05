namespace DocumentModel.Wordprocessing.VBA;

/// <summary>
///   Defines the DocEvents Class.
/// </summary>
[OpenXmlType(typeof(DXOW.DocEvents))]
[DataContract]
[XmlRoot("DocEvents", Namespace = "DocumentModel.Wordprocessing.VBA")]
public class DocEvents: ModelElement<DXOW.DocEvents>
{
  /// <summary>
  ///   EventDocNewXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocNewXsdString))]
  public string? EventDocNewXsdString
  {
    get => _EventDocNewXsdString ??= GetStringProperty(GetBackstageElement()?.EventDocNewXsdString);
    set => UpdateStringField(ref _EventDocNewXsdString, value, nameof(EventDocNewXsdString));
  }

  private string? _EventDocNewXsdString;

  /// <summary>
  ///   EventDocOpenXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocOpenXsdString))]
  public string? EventDocOpenXsdString
  {
    get => _EventDocOpenXsdString ??= GetStringProperty(GetBackstageElement()?.EventDocOpenXsdString);
    set => UpdateStringField(ref _EventDocOpenXsdString, value, nameof(EventDocOpenXsdString));
  }

  private string? _EventDocOpenXsdString;

  /// <summary>
  ///   EventDocCloseXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocCloseXsdString))]
  public string? EventDocCloseXsdString
  {
    get => _EventDocCloseXsdString ??= GetStringProperty(GetBackstageElement()?.EventDocCloseXsdString);
    set => UpdateStringField(ref _EventDocCloseXsdString, value, nameof(EventDocCloseXsdString));
  }

  private string? _EventDocCloseXsdString;

  /// <summary>
  ///   EventDocSyncXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocSyncXsdString))]
  public string? EventDocSyncXsdString
  {
    get => _EventDocSyncXsdString ??= GetStringProperty(GetBackstageElement()?.EventDocSyncXsdString);
    set => UpdateStringField(ref _EventDocSyncXsdString, value, nameof(EventDocSyncXsdString));
  }

  private string? _EventDocSyncXsdString;

  /// <summary>
  ///   EventDocXmlAfterInsertXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocXmlAfterInsertXsdString))]
  public string? EventDocXmlAfterInsertXsdString
  {
    get => _EventDocXmlAfterInsertXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocXmlAfterInsertXsdString);
    set => UpdateStringField(ref _EventDocXmlAfterInsertXsdString, value, nameof(EventDocXmlAfterInsertXsdString));
  }

  private string? _EventDocXmlAfterInsertXsdString;

  /// <summary>
  ///   EventDocXmlBeforeDeleteXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocXmlBeforeDeleteXsdString))]
  public string? EventDocXmlBeforeDeleteXsdString
  {
    get => _EventDocXmlBeforeDeleteXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocXmlBeforeDeleteXsdString);
    set => UpdateStringField(ref _EventDocXmlBeforeDeleteXsdString, value, nameof(EventDocXmlBeforeDeleteXsdString));
  }

  private string? _EventDocXmlBeforeDeleteXsdString;

  /// <summary>
  ///   EventDocContentControlAfterInsertXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlAfterInsertXsdString))]
  public string? EventDocContentControlAfterInsertXsdString
  {
    get => _EventDocContentControlAfterInsertXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocContentControlAfterInsertXsdString);
    set => UpdateStringField(ref _EventDocContentControlAfterInsertXsdString, value,
      nameof(EventDocContentControlAfterInsertXsdString));
  }

  private string? _EventDocContentControlAfterInsertXsdString;

  /// <summary>
  ///   EventDocContentControlBeforeDeleteXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlBeforeDeleteXsdString))]
  public string? EventDocContentControlBeforeDeleteXsdString
  {
    get => _EventDocContentControlBeforeDeleteXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocContentControlBeforeDeleteXsdString);
    set => UpdateStringField(ref _EventDocContentControlBeforeDeleteXsdString, value,
      nameof(EventDocContentControlBeforeDeleteXsdString));
  }

  private string? _EventDocContentControlBeforeDeleteXsdString;

  /// <summary>
  ///   EventDocContentControlOnExistXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlOnExistXsdString))]
  public string? EventDocContentControlOnExistXsdString
  {
    get => _EventDocContentControlOnExistXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocContentControlOnExistXsdString);
    set => UpdateStringField(ref _EventDocContentControlOnExistXsdString, value,
      nameof(EventDocContentControlOnExistXsdString));
  }

  private string? _EventDocContentControlOnExistXsdString;

  /// <summary>
  ///   EventDocContentControlOnEnterXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlOnEnterXsdString))]
  public string? EventDocContentControlOnEnterXsdString
  {
    get => _EventDocContentControlOnEnterXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocContentControlOnEnterXsdString);
    set => UpdateStringField(ref _EventDocContentControlOnEnterXsdString, value,
      nameof(EventDocContentControlOnEnterXsdString));
  }

  private string? _EventDocContentControlOnEnterXsdString;

  /// <summary>
  ///   EventDocStoreUpdateXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocStoreUpdateXsdString))]
  public string? EventDocStoreUpdateXsdString
  {
    get => _EventDocStoreUpdateXsdString ??= GetStringProperty(GetBackstageElement()?.EventDocStoreUpdateXsdString);
    set => UpdateStringField(ref _EventDocStoreUpdateXsdString, value, nameof(EventDocStoreUpdateXsdString));
  }

  private string? _EventDocStoreUpdateXsdString;

  /// <summary>
  ///   EventDocContentControlUpdateXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocContentControlUpdateXsdString))]
  public string? EventDocContentControlUpdateXsdString
  {
    get => _EventDocContentControlUpdateXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocContentControlUpdateXsdString);
    set => UpdateStringField(ref _EventDocContentControlUpdateXsdString, value,
      nameof(EventDocContentControlUpdateXsdString));
  }

  private string? _EventDocContentControlUpdateXsdString;

  /// <summary>
  ///   EventDocBuildingBlockAfterInsertXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocBuildingBlockAfterInsertXsdString))]
  public string? EventDocBuildingBlockAfterInsertXsdString
  {
    get => _EventDocBuildingBlockAfterInsertXsdString ??=
      GetStringProperty(GetBackstageElement()?.EventDocBuildingBlockAfterInsertXsdString);
    set => UpdateStringField(ref _EventDocBuildingBlockAfterInsertXsdString, value,
      nameof(EventDocBuildingBlockAfterInsertXsdString));
  }

  private string? _EventDocBuildingBlockAfterInsertXsdString;
}