namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Category.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleDisplayCategory))]
[DataContract]
[XmlRoot("StyleDisplayCategory", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleDisplayCategories))]
public partial class StyleDisplayCategory: ModelElement<DXDD.StyleDisplayCategory>
{
  /// <summary>
  ///   Category Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDisplayCategory.Type))]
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
  [OpenXmlProperty(nameof(DXDD.StyleDisplayCategory.Priority))]
  public UInt32? Priority
  {
    get => GetProperty<uint>(ref _Priority, GetBackstageObject()?.Priority);
    set => SetProperty(ref _Priority, value);
  }
  private UInt32? _Priority;
}