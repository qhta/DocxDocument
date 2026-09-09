namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic element with transparency, providing a base class for artistic effects that support adjustable transparency levels.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class ArtisticEEffectWithTransparency<T> : ModelElement<T> where T : DX.OpenXmlElement
{
  /// <summary>
  /// Transparency level of the artistic effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Transparancy")]
  public Int32? Transparency
  {
    get => GetProperty(ref _Transparency, GetBackstageElement(), "Transparancy");
    set => SetProperty(ref _Transparency, value);
  }
  private Int32? _Transparency;
}