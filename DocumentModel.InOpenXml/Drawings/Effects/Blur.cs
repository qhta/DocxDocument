namespace DocumentModel.Drawings;

/// <summary>
/// Represents a blur effect, allowing the application of a blur with a specified radius and optional bounds growth.
/// </summary>
[OpenXmlType(typeof(DXD.Blur))]
[DataContract]
[XmlRoot("Blur", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(EffectList))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class Blur: ModelElement<DXD.Blur>
{
  /// <summary>
  /// Radius of the blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blur.Radius))]
  public Int64? Radius
  {
    get => GetProperty<Int64>(ref _Radius, GetBackstageObject()?.Radius);
    set => SetProperty(ref _Radius, value);
  }
  private Int64? _Radius;

  /// <summary>
  /// Gets or sets a value indicating whether the bounds should grow to accommodate the blur.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blur.Grow))]
  public bool? Grow
  {
    get => GetProperty<bool>(ref _Grow, GetBackstageObject()?.Grow);
    set => SetProperty(ref _Grow, value);
  }
  private bool? _Grow;
}