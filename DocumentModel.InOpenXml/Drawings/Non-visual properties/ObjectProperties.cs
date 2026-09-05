namespace DocumentModel.Drawings;

/// <summary>
///   Represents properties for an embedded object, including its identifier, ActiveX status, and link type.
/// </summary>
[OpenXmlType(typeof(DXO13D.ObjectProperties))]
[DataContract]
[XmlRoot("ObjectProperties", Namespace = "DocumentModel.Drawings")]
public partial class ObjectProperties: ModelElement<DXO13D.ObjectProperties>
{
  /// <summary>
  ///   Identifier for the embedded object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.ObjectProperties.Id))]
  public string? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Indicates whether the object is an ActiveX control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.ObjectProperties.IsActiveX))]
  public bool? IsActiveX
  {
    get => _IsActiveX ??= GetValueProperty<bool>(GetBackstageElement()?.IsActiveX);
    set => UpdateField(ref _IsActiveX, value);
  }

  private bool? _IsActiveX;

  /// <summary>
  ///   Type of link associated with the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.ObjectProperties.LinkType))]
  public string? LinkType
  {
    get => _LinkType ??= GetStringProperty(GetBackstageElement()?.LinkType);
    set => UpdateStringField(ref _LinkType, value);
  }

  private string? _LinkType;
}