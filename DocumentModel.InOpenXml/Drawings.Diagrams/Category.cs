namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Category.
/// </summary>
[OpenXmlType(typeof(DXDD.Category))]
[DataContract]
[XmlRoot("Category", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(CategoryList))]
public partial class Category : ModelElement<DXDD.Category>
{
  /// <summary>
  ///   Category Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Category.Type))]
  public string? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  ///   Priority
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Category.Priority))]
  public UInt32? Priority
  {
    get => GetProperty<uint>(ref _Priority, GetBackstageObject()?.Priority);
    set => SetProperty(ref _Priority, value);
  }
  private UInt32? _Priority;
}