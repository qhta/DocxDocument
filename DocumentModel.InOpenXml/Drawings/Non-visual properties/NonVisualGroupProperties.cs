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
    get => _IsLegacyGroup ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.IsLegacyGroup);
    set => UpdateField(ref _IsLegacyGroup, value, nameof(IsLegacyGroup));
  }

  private bool? _IsLegacyGroup;
}