namespace DocumentModel.Drawings;
/// <summary>
///   Represents a relative offset effect, specifying X and Y offset values for positioning.
/// </summary>
[OpenXmlType(typeof(DXD.RelativeOffset))]
[DataContract]
[XmlRoot("RelativeOffset", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
public partial class RelativeOffset : ModelElement<DXD.RelativeOffset>
{
  /// <summary>
  ///   X offset value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeOffset.OffsetX))]
  public Int32? OffsetX
  {
    get => GetProperty(ref _OffsetX, GetBackstageObject()?.OffsetX);
    set => SetProperty(ref _OffsetX, value);
  }
  private Int32? _OffsetX;

  /// <summary>
  ///   Y offset value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeOffset.OffsetY))]
  public Int32? OffsetY
  {
    get => GetProperty(ref _OffsetY, GetBackstageObject()?.OffsetY);
    set => SetProperty(ref _OffsetY, value);
  }
  private Int32? _OffsetY;
}