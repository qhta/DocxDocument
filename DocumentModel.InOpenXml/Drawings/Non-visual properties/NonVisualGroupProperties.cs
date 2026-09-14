namespace DocumentModel.Drawings;

/// <summary>
///   Defines the NonVisualGroupProperties class.
/// </summary>
[OpenXmlType(typeof(DXO13D.NonVisualGroupProperties))]
[DataContract]
[XmlRoot("NonVisualGroupProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualGroupDrawingShapePropsExtension))]
public partial class NonVisualGroupProperties: ModelElement<DXO13D.NonVisualGroupProperties>
{
  /// <summary>
  ///   isLegacyGroup
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.NonVisualGroupProperties.IsLegacyGroup))]
  public bool? IsLegacyGroup
  {
    get => GetProperty<bool>(ref _IsLegacyGroup, GetBackstageObject()?.IsLegacyGroup);
    set => SetProperty(ref _IsLegacyGroup, value);
  }
  private bool? _IsLegacyGroup;
}