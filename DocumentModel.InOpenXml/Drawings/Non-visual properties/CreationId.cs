namespace DocumentModel.Drawings;

/// <summary>
///   Represents a unique creation identifier for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXO16D.CreationId))]
[DataContract]
[XmlRoot("CreationId", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension<>))]
public partial class CreationId: ModelElement<DXO16D.CreationId>
{
  /// <summary>
  ///   Unique identifier value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16D.CreationId.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}