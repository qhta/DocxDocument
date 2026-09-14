namespace DocumentModel.Drawings;

/// <summary>
///   Represents properties for an embedded object, including its identifier, ActiveX status, and link type.
/// </summary>
[OpenXmlType(typeof(DXO13D.ObjectProperties))]
[DataContract]
[XmlRoot("ObjectProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualPicturePropertiesExtension))]
public partial class ObjectProperties: ModelElement<DXO13D.ObjectProperties>
{
  /// <summary>
  ///   Identifier for the embedded object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.ObjectProperties.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Indicates whether the object is an ActiveX control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.ObjectProperties.IsActiveX))]
  public bool? IsActiveX
  {
    get => GetProperty<bool>(ref _IsActiveX, GetBackstageObject()?.IsActiveX);
    set => SetProperty(ref _IsActiveX, value);
  }
  private bool? _IsActiveX;

  /// <summary>
  ///   Type of link associated with the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.ObjectProperties.LinkType))]
  public string? LinkType
  {
    get => GetProperty(ref _LinkType, GetBackstageObject()?.LinkType);
    set => SetProperty(ref _LinkType, value);
  }
  private string? _LinkType;
}