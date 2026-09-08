namespace DocumentModel.Drawings;
/// <summary>
///   Represents a relative offset effect, specifying X and Y offset values for positioning.
/// </summary>
[OpenXmlType(typeof(DXD.RelativeOffset))]
[DataContract]
[XmlRoot("RelativeOffset", Namespace = "DocumentModel.Drawings")]
public partial class RelativeOffset : ModelElement<DXD.RelativeOffset>
{
  /// <summary>
  ///   X offset value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeOffset.OffsetX))]
  public Int32? OffsetX
  {
    get => GetProperty(ref _OffsetX, GetBackstageElement()?.OffsetX);
    set => UpdateField(ref _OffsetX, value);
  }
  private Int32? _OffsetX;

  /// <summary>
  ///   Y offset value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeOffset.OffsetY))]
  public Int32? OffsetY
  {
    get => GetProperty(ref _OffsetY, GetBackstageElement()?.OffsetY);
    set => UpdateField(ref _OffsetY, value);
  }
  private Int32? _OffsetY;
}