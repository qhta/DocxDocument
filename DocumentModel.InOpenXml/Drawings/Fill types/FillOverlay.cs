namespace DocumentModel.Drawings;

/// <summary>
///   Fill Overlay Effect.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.FillOverlay))]
[DataContract]
[XmlRoot("FillOverlay", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(EffectList))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class FillOverlay: ModelElement<DXD.FillOverlay>
{
  /// <summary>
  ///   Blend
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FillOverlay.Blend))]
  public BlendMode? Blend
  {
    get => GetProperty(ref _Blend, GetBackstageObject()?.Blend);
    set => SetProperty(ref _Blend, value);
  }
  private BlendMode? _Blend;

  /// <summary>
  ///   NoFill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.BlipFill),
      typeof(DXD.GradientFill),
      typeof(DXD.GroupFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;
}

