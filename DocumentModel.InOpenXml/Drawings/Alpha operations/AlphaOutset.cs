namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha inset or outset effect, which modifies the transparency of an image or shape based on a specified radius.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaOutset))]
[DataContract]
[XmlRoot("AlphaOutset", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
public partial class AlphaOutset: ModelElement<DXD.AlphaOutset>
{
  /// <summary>
  /// Radius value that determines the extent of the alpha inset or outset effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaOutset.Radius))]
  public Int64? Radius
  {
    get => GetProperty<Int64>(ref _Radius, GetBackstageObject()?.Radius);
    set => SetProperty(ref _Radius, value);
  }
  private Int64? _Radius;
}