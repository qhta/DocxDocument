namespace DocumentModel.Drawings;

/// <summary>
/// Represents a position in a two-dimensional space, defined by X and Y coordinates,
/// which are more flexible than simple numeric values, allowing for various units and expressions.
/// </summary>
[OpenXmlType(typeof(DXD.Position))]
[DataContract]
[XmlRoot("Position", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(AdjustHandlePolar))]
[ChildOf(typeof(AdjustHandleXY))]
[ChildOf(typeof(ConnectionSite))]
[ChildOf(typeof(ConnectionSiteList))]
public partial class Position: ModelElement<DXD.Position>
{
  /// <summary>
  /// X-coordinate of the adjustment point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Position.X))]
  public string? X { get => GetProperty(ref _X, GetBackstageObject()?.X); set => SetProperty(ref _X, value); }

  private string? _X;

  /// <summary>
  /// Y-coordinate of the adjustment point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Position.Y))]
  public string? Y { get => GetProperty(ref _Y, GetBackstageObject()?.Y); set => SetProperty(ref _Y, value); }

  private string? _Y;
}