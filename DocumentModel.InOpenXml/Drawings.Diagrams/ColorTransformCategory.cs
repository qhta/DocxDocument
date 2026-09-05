namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Color Transform Category.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorTransformCategory))]
[DataContract]
[XmlRoot("ColorTransformCategory", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorTransformCategory: ModelElement<DXDD.ColorTransformCategory>
{
  /// <summary>
  ///   Category Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformCategory.Type))]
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
  [OpenXmlProperty(nameof(DXDD.ColorTransformCategory.Priority))]
  public UInt32? Priority
  {
    get => GetValueProperty<uint>(ref _Priority, GetBackstageElement()?.Priority);
    set => UpdateField(ref _Priority, value);
  }

  private UInt32? _Priority;
}