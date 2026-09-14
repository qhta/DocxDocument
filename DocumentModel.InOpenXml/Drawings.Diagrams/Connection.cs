namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Connection.
/// </summary>
[OpenXmlType(typeof(DXDD.Connection))]
[DataContract]
[XmlRoot("Connection", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ConnectionList))]
public partial class Connection: ModelElement<DXDD.Connection>
{
  /// <summary>
  ///   Model Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ModelId))]
  public string? ModelId
  {
    get => GetProperty(ref _ModelId, GetBackstageObject()?.ModelId);
    set => SetProperty(ref _ModelId, value);
  }
  private string? _ModelId;

  /// <summary>
  ///   Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.Type))]
  public ConnectionType? Type
  {
    get => GetProperty<ConnectionType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private ConnectionType? _Type;

  /// <summary>
  ///   Source Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SourceId))]
  public string? SourceId
  {
    get => GetProperty(ref _SourceId, GetBackstageObject()?.SourceId);
    set => SetProperty(ref _SourceId, value);
  }
  private string? _SourceId;

  /// <summary>
  ///   Destination Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.DestinationId))]
  public string? DestinationId
  {
    get => GetProperty(ref _DestinationId, GetBackstageObject()?.DestinationId);
    set => SetProperty(ref _DestinationId, value);
  }
  private string? _DestinationId;

  /// <summary>
  ///   Source Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SourcePosition))]
  public UInt32? SourcePosition
  {
    get => GetProperty<uint>(ref _SourcePosition, GetBackstageObject()?.SourcePosition);
    set => SetProperty(ref _SourcePosition, value);
  }
  private UInt32? _SourcePosition;

  /// <summary>
  ///   Destination Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.DestinationPosition))]
  public UInt32? DestinationPosition
  {
    get => GetProperty<uint>(ref _DestinationPosition, GetBackstageObject()?.DestinationPosition);
    set => SetProperty(ref _DestinationPosition, value);
  }
  private UInt32? _DestinationPosition;

  /// <summary>
  ///   Parent Transition Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ParentTransitionId))]
  public string? ParentTransitionId
  {
    get => GetProperty(ref _ParentTransitionId, GetBackstageObject()?.ParentTransitionId);
    set => SetProperty(ref _ParentTransitionId, value);
  }
  private string? _ParentTransitionId;

  /// <summary>
  ///   Sibling Transition Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.SiblingTransitionId))]
  public string? SiblingTransitionId
  {
    get => GetProperty(ref _SiblingTransitionId, GetBackstageObject()?.SiblingTransitionId);
    set => SetProperty(ref _SiblingTransitionId, value);
  }
  private string? _SiblingTransitionId;

  /// <summary>
  ///   Presentation Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.PresentationId))]
  public string? PresentationId
  {
    get => GetProperty(ref _PresentationId, GetBackstageObject()?.PresentationId);
    set => SetProperty(ref _PresentationId, value);
  }
  private string? _PresentationId;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Connection.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}