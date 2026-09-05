namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Category.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleDisplayCategory))]
[DataContract]
[XmlRoot("StyleDisplayCategory", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleDisplayCategory: ModelElement<DXDD.StyleDisplayCategory>
{
  /// <summary>
  ///   Category Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDisplayCategory.Type))]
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
  [OpenXmlProperty(nameof(DXDD.StyleDisplayCategory.Priority))]
  public UInt32? Priority
  {
    get => GetValueProperty<uint>(ref _Priority, GetBackstageElement()?.Priority);
    set => UpdateField(ref _Priority, value);
  }

  private UInt32? _Priority;
}