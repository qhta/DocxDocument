namespace DocumentModel.Drawings;
/// <summary>
/// Represents a list of shape adjust handles, providing access to both XY and polar adjustment handles for shape manipulation.
/// </summary>
[OpenXmlType(typeof(DXD.AdjustHandleList))]
[DataContract]
[XmlRoot("AdjustHandleList", Namespace = "DocumentModel.Drawings")]
public partial class AdjustHandleList : ModelElement<DXD.AdjustHandleList>
{
  /// <summary>
  /// XY adjust handle, which provides guides and limits for horizontal and vertical adjustments.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AdjustHandleXY))]
  public AdjustHandleXY? AdjustHandleXY
  {
    get => GetElement<AdjustHandleXY, DXD.AdjustHandleXY>(ref _AdjustHandleXY, GetBackstageElement());
    set => UpdateField(ref _AdjustHandleXY, value);
  }
  private AdjustHandleXY? _AdjustHandleXY;

  /// <summary>
  /// Polar adjust handle, which provides guides and limits for radial and angular adjustments.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AdjustHandlePolar))]
  public AdjustHandlePolar? AdjustHandlePolar
  {
    get => GetElement<AdjustHandlePolar, DXD.AdjustHandlePolar>(ref _AdjustHandlePolar, GetBackstageElement());
    set => UpdateField(ref _AdjustHandlePolar, value);
  }
  private AdjustHandlePolar? _AdjustHandlePolar;
}