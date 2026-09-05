namespace DocumentModel.Drawings;

/// <summary>
///   Represents the extent (width and height) for 2D drawings, measured in English Metric Units (EMUs).
/// </summary>
[OpenXmlType(typeof(DXDW.Extent))]
[DataContract]
[XmlRoot("Extent", Namespace = "DocumentModel.Drawings")]
public partial class Extent: ModelElement<DXDW.Extent>
{
  /// <summary>
  ///   Width of the extent in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Extent.Cx))]
  public EMU? Cx
  {
    get => GetProperty<EMU>(ref _Cx, GetBackstageElement()?.Cx);
    set => UpdateField(ref _Cx, value, nameof(Cx));
  }

  private EMU? _Cx;

  /// <summary>
  ///   Height of the extent in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Extent.Cy))]
  public EMU? Cy
  {
    get => GetProperty<EMU>(ref _Cy, GetBackstageElement()?.Cy);
    set => UpdateField(ref _Cy, value, nameof(Cy));
  }

  private EMU? _Cy;
}