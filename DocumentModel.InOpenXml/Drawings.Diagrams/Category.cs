namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Category.
/// </summary>
[OpenXmlType(typeof(DXDD.Category))]
[DataContract]
[XmlRoot("Category", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Category : ModelElement<DXDD.Category>
{
  /// <summary>
  ///   Category Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Category.Type))]
  public string? Type
  {
    get => GetStringProperty(ref _Type, GetBackstageElement()?.Type);
    set => UpdateStringField(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  ///   Priority
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Category.Priority))]
  public UInt32? Priority
  {
    get => GetValueProperty<uint>(ref _Priority, GetBackstageElement()?.Priority);
    set => UpdateField(ref _Priority, value);
  }
  private UInt32? _Priority;
}