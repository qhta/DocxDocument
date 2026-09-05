namespace DocumentModel.Drawings;

/// <summary>
///   Defines the NonVisualGroupProperties class.
/// </summary>
[OpenXmlType(typeof(DXO13D.NonVisualGroupProperties))]
[DataContract]
[XmlRoot("NonVisualGroupProperties", Namespace = "DocumentModel.Drawings")]
public partial class NonVisualGroupProperties: ModelElement<DXO13D.NonVisualGroupProperties>
{
  /// <summary>
  ///   isLegacyGroup
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.NonVisualGroupProperties.IsLegacyGroup))]
  public bool? IsLegacyGroup
  {
    get => GetValueProperty<bool>(ref _IsLegacyGroup, GetBackstageElement()?.IsLegacyGroup);
    set => UpdateField(ref _IsLegacyGroup, value);
  }

  private bool? _IsLegacyGroup;
}