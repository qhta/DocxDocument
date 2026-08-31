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
    get => _Type ??= (string?)GetProperty<string?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private string? _Type;

  /// <summary>
  ///   Priority
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformCategory.Priority))]
  public UInt32? Priority
  {
    get => _Priority ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Priority);
    set => UpdateField(ref _Priority, value, nameof(Priority));
  }

  private UInt32? _Priority;
}