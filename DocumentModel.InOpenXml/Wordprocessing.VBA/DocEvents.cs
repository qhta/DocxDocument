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
    get => _EventDocNewXsdString ??= GetObjectProperty<string>(GetBackstageElement()?.EventDocNewXsdString);
    set => UpdateField(ref _EventDocNewXsdString, value, nameof(EventDocNewXsdString));
  }

  private string? _EventDocNewXsdString;

  /// <summary>
  ///   EventDocOpenXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocOpenXsdString))]
  public string? EventDocOpenXsdString
  {
    get => _EventDocOpenXsdString ??= GetObjectProperty<string>(GetBackstageElement()?.EventDocOpenXsdString);
    set => UpdateField(ref _EventDocOpenXsdString, value, nameof(EventDocOpenXsdString));
  }

  private string? _EventDocOpenXsdString;

  /// <summary>
  ///   EventDocCloseXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocCloseXsdString))]
  public string? EventDocCloseXsdString
  {
    get => _EventDocCloseXsdString ??= GetObjectProperty<string>(GetBackstageElement()?.EventDocCloseXsdString);
    set => UpdateField(ref _EventDocCloseXsdString, value, nameof(EventDocCloseXsdString));
  }

  private string? _EventDocCloseXsdString;

  /// <summary>
  ///   EventDocSyncXsdString.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.DocEvents.EventDocSyncXsdString))]
  public string? EventDocSyncXsdString
  {
    get => _EventDocSyncXsdString ??= GetObjectProperty<string>(GetBackstageElement()?.EventDocSyncXsdString);
    set => UpdateField(ref _EventDocSyncXsdString, value, nameof(EventDocSyncXsdString));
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocXmlAfterInsertXsdString);
    set => UpdateField(ref _EventDocXmlAfterInsertXsdString, value, nameof(EventDocXmlAfterInsertXsdString));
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocXmlBeforeDeleteXsdString);
    set => UpdateField(ref _EventDocXmlBeforeDeleteXsdString, value, nameof(EventDocXmlBeforeDeleteXsdString));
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocContentControlAfterInsertXsdString);
    set => UpdateField(ref _EventDocContentControlAfterInsertXsdString, value,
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocContentControlBeforeDeleteXsdString);
    set => UpdateField(ref _EventDocContentControlBeforeDeleteXsdString, value,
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocContentControlOnExistXsdString);
    set => UpdateField(ref _EventDocContentControlOnExistXsdString, value,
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocContentControlOnEnterXsdString);
    set => UpdateField(ref _EventDocContentControlOnEnterXsdString, value,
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
    get => _EventDocStoreUpdateXsdString ??= GetObjectProperty<string>(GetBackstageElement()?.EventDocStoreUpdateXsdString);
    set => UpdateField(ref _EventDocStoreUpdateXsdString, value, nameof(EventDocStoreUpdateXsdString));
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocContentControlUpdateXsdString);
    set => UpdateField(ref _EventDocContentControlUpdateXsdString, value,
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
      GetObjectProperty<string>(GetBackstageElement()?.EventDocBuildingBlockAfterInsertXsdString);
    set => UpdateField(ref _EventDocBuildingBlockAfterInsertXsdString, value,
      nameof(EventDocBuildingBlockAfterInsertXsdString));
  }

  private string? _EventDocBuildingBlockAfterInsertXsdString;
}