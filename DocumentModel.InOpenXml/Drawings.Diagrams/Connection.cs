namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Connection.
/// </summary>
[OpenXmlType(typeof(DXDD.Connection))]
[DataContract]
[XmlRoot("Connection", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Connection: ModelElement<DXDD.Connection>
{
  /// <summary>
  ///   Model Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ModelId))]
  public string? ModelId
  {
    get => _ModelId ??= GetStringProperty(GetBackstageElement()?.ModelId);
    set => UpdateStringField(ref _ModelId, value, nameof(ModelId));
  }

  private string? _ModelId;

  /// <summary>
  ///   Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.Type))]
  public ConnectionType? Type
  {
    get => _Type ??= GetValueProperty<ConnectionType>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private ConnectionType? _Type;

  /// <summary>
  ///   Source Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SourceId))]
  public string? SourceId
  {
    get => _SourceId ??= GetStringProperty(GetBackstageElement()?.SourceId);
    set => UpdateStringField(ref _SourceId, value, nameof(SourceId));
  }

  private string? _SourceId;

  /// <summary>
  ///   Destination Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.DestinationId))]
  public string? DestinationId
  {
    get => _DestinationId ??= GetStringProperty(GetBackstageElement()?.DestinationId);
    set => UpdateStringField(ref _DestinationId, value, nameof(DestinationId));
  }

  private string? _DestinationId;

  /// <summary>
  ///   Source Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SourcePosition))]
  public UInt32? SourcePosition
  {
    get => _SourcePosition ??= GetValueProperty<uint>(GetBackstageElement()?.SourcePosition);
    set => UpdateField(ref _SourcePosition, value, nameof(SourcePosition));
  }

  private UInt32? _SourcePosition;

  /// <summary>
  ///   Destination Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.DestinationPosition))]
  public UInt32? DestinationPosition
  {
    get => _DestinationPosition ??= GetValueProperty<uint>(GetBackstageElement()?.DestinationPosition);
    set => UpdateField(ref _DestinationPosition, value, nameof(DestinationPosition));
  }

  private UInt32? _DestinationPosition;

  /// <summary>
  ///   Parent Transition Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ParentTransitionId))]
  public string? ParentTransitionId
  {
    get => _ParentTransitionId ??= GetStringProperty(GetBackstageElement()?.ParentTransitionId);
    set => UpdateStringField(ref _ParentTransitionId, value, nameof(ParentTransitionId));
  }

  private string? _ParentTransitionId;

  /// <summary>
  ///   Sibling Transition Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SiblingTransitionId))]
  public string? SiblingTransitionId
  {
    get => _SiblingTransitionId ??= GetStringProperty(GetBackstageElement()?.SiblingTransitionId);
    set => UpdateStringField(ref _SiblingTransitionId, value, nameof(SiblingTransitionId));
  }

  private string? _SiblingTransitionId;

  /// <summary>
  ///   Presentation Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.PresentationId))]
  public string? PresentationId
  {
    get => _PresentationId ??= GetStringProperty(GetBackstageElement()?.PresentationId);
    set => UpdateStringField(ref _PresentationId, value, nameof(PresentationId));
  }

  private string? _PresentationId;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}