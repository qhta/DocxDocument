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
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY))]
  public AdjustHandleXY? AdjustHandleXY { get => _AdjustHandleXY; set => UpdateField(ref _AdjustHandleXY, value); }
  private AdjustHandleXY? _AdjustHandleXY;

  /// <summary>
  /// Polar adjust handle, which provides guides and limits for radial and angular adjustments.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar))]
  public AdjustHandlePolar? AdjustHandlePolar { get => _AdjustHandlePolar; set => UpdateField(ref _AdjustHandlePolar, value); }
  private AdjustHandlePolar? _AdjustHandlePolar;
}