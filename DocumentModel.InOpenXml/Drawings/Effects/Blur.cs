namespace DocumentModel.Drawings;

/// <summary>
/// Represents a blur effect, allowing the application of a blur with a specified radius and optional bounds growth.
/// </summary>
[OpenXmlType(typeof(DXD.Blur))]
[DataContract]
[XmlRoot("Blur", Namespace = "DocumentModel.Drawings")]
public partial class Blur: ModelElement<DXD.Blur>
{
  /// <summary>
  /// Radius of the blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blur.Radius))]
  public Int64? Radius
  {
    get => GetValueProperty<Int64>(ref _Radius, GetBackstageElement()?.Radius);
    set => UpdateField(ref _Radius, value);
  }

  private Int64? _Radius;

  /// <summary>
  /// Gets or sets a value indicating whether the bounds should grow to accommodate the blur.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blur.Grow))]
  public bool? Grow
  {
    get => GetValueProperty<bool>(ref _Grow, GetBackstageElement()?.Grow);
    set => UpdateField(ref _Grow, value);
  }

  private bool? _Grow;
}