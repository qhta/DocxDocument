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
    get => GetStringProperty(ref _ModelId, GetBackstageElement()?.ModelId);
    set => UpdateStringField(ref _ModelId, value);
  }

  private string? _ModelId;

  /// <summary>
  ///   Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.Type))]
  public ConnectionType? Type
  {
    get => GetValueProperty<ConnectionType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private ConnectionType? _Type;

  /// <summary>
  ///   Source Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SourceId))]
  public string? SourceId
  {
    get => GetStringProperty(ref _SourceId, GetBackstageElement()?.SourceId);
    set => UpdateStringField(ref _SourceId, value);
  }

  private string? _SourceId;

  /// <summary>
  ///   Destination Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.DestinationId))]
  public string? DestinationId
  {
    get => GetStringProperty(ref _DestinationId, GetBackstageElement()?.DestinationId);
    set => UpdateStringField(ref _DestinationId, value);
  }

  private string? _DestinationId;

  /// <summary>
  ///   Source Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SourcePosition))]
  public UInt32? SourcePosition
  {
    get => GetValueProperty<uint>(ref _SourcePosition, GetBackstageElement()?.SourcePosition);
    set => UpdateField(ref _SourcePosition, value);
  }

  private UInt32? _SourcePosition;

  /// <summary>
  ///   Destination Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.DestinationPosition))]
  public UInt32? DestinationPosition
  {
    get => GetValueProperty<uint>(ref _DestinationPosition, GetBackstageElement()?.DestinationPosition);
    set => UpdateField(ref _DestinationPosition, value);
  }

  private UInt32? _DestinationPosition;

  /// <summary>
  ///   Parent Transition Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ParentTransitionId))]
  public string? ParentTransitionId
  {
    get => GetStringProperty(ref _ParentTransitionId, GetBackstageElement()?.ParentTransitionId);
    set => UpdateStringField(ref _ParentTransitionId, value);
  }

  private string? _ParentTransitionId;

  /// <summary>
  ///   Sibling Transition Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SiblingTransitionId))]
  public string? SiblingTransitionId
  {
    get => GetStringProperty(ref _SiblingTransitionId, GetBackstageElement()?.SiblingTransitionId);
    set => UpdateStringField(ref _SiblingTransitionId, value);
  }

  private string? _SiblingTransitionId;

  /// <summary>
  ///   Presentation Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.PresentationId))]
  public string? PresentationId
  {
    get => GetStringProperty(ref _PresentationId, GetBackstageElement()?.PresentationId);
    set => UpdateStringField(ref _PresentationId, value);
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
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}