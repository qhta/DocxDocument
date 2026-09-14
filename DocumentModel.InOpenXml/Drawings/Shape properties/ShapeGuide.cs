namespace DocumentModel.Drawings;

/// <summary>
///   Represents a shape guide, defining a named formula used for shape geometry calculations.
/// </summary>
[OpenXmlType(typeof(DXD.ShapeGuide))]
[DataContract]
[XmlRoot("ShapeGuide", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(AdjustValueList))]
[ChildOf(typeof(ShapeGuideList))]
public partial class ShapeGuide: ModelElement<DXD.ShapeGuide>
{
  /// <summary>
  ///   Name of the shape guide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeGuide.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Formula used by the shape guide for geometry calculations.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeGuide.Formula))]
  public string? Formula
  {
    get => GetProperty(ref _Formula, GetBackstageObject()?.Formula);
    set => SetProperty(ref _Formula, value);
  }
  private string? _Formula;
}