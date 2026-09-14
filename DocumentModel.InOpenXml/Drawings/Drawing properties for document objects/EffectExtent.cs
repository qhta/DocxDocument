namespace DocumentModel.Drawings;


/// <summary>
///   Represents the extent (width and height) for 2D drawings, measured in English Metric Units (EMUs).
/// </summary>
[OpenXmlType(typeof(DXDW.EffectExtent))]
[DataContract]
[XmlRoot("EffectExtent", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMWD.Anchor))]
[ChildOf(typeof(DMWD.Inline))]
public partial class EffectExtent : ModelElement<DXDW.EffectExtent>
{
  /// <summary>
  ///   Distance from the bottom edge in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.EffectExtent.BottomEdge))]
  public EMU? BottomEdge
  {
    get => GetProperty<EMU>(ref _BottomEdge, GetBackstageObject()?.BottomEdge);
    set => SetProperty(ref _BottomEdge, value);
  }
  private EMU? _BottomEdge;

  /// <summary>
  ///   Distance from the top edge in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.EffectExtent.TopEdge))]
  public EMU? TopEdge
  {
    get => GetProperty<EMU>(ref _TopEdge, GetBackstageObject()?.TopEdge);
    set => SetProperty(ref _TopEdge, value);
  }
  private EMU? _TopEdge;

  /// <summary>
  ///  Distance from the left edge in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.EffectExtent.LeftEdge))]
  public EMU? LeftEdge
  {
    get => GetProperty<EMU>(ref _LeftEdge, GetBackstageObject()?.LeftEdge);
    set => SetProperty(ref _LeftEdge, value);
  }
  private EMU? _LeftEdge;

  /// <summary>
  ///  Distance from the right edge in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.EffectExtent.RightEdge))]
  public EMU? RightEdge
  {
    get => GetProperty<EMU>(ref _RightEdge, GetBackstageObject()?.RightEdge);
    set => SetProperty(ref _RightEdge, value);
  }
  private EMU? _RightEdge;
}