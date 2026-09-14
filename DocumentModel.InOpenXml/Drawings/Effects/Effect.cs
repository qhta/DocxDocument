namespace DocumentModel.Drawings;

/// <summary>
///   Represents a reference to a visual effect that can be applied to drawing objects.
/// </summary>
[OpenXmlType(typeof(DXD.Effect))]
[DataContract]
[XmlRoot("Effect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
public partial class Effect: ModelElement<DXD.Effect>
{
  /// <summary>
  ///   Reference identifier that links to a specific effect definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Effect.Reference))]
  public string? Reference
  {
    get => GetProperty(ref _Reference, GetBackstageObject()?.Reference);
    set => SetProperty(ref _Reference, value);
  }
  private string? _Reference;
}