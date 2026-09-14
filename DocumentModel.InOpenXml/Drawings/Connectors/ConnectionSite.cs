namespace DocumentModel.Drawings;

/// <summary>
/// Represents a shape connection site, defining the angle and position where a connector attaches to a shape.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Position</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ConnectionSite))]
[DataContract]
[XmlRoot("ConnectionSite", Namespace = "DocumentModel.Drawings")]
public partial class ConnectionSite: ModelElement<DXD.ConnectionSite>
{
  /// <summary>
  /// Angle of the connection site.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionSite.Angle))]
  public string? Angle
  {
    get => GetProperty(ref _Angle, GetBackstageObject()?.Angle);
    set => SetProperty(ref _Angle, value);
  }
  private string? _Angle;

  /// <summary>
  /// Position of the connection site as a two-dimensional adjustment point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionSite.Position))]
  public Position? Position
  {
    get => GetProperty(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private Position? _Position;
}
