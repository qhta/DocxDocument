namespace DocumentModel.Drawings.Diagrams;

/// <summary>
/// Represents a collection of relationship identifiers for diagram parts,
/// including explicit relationships to the diagram data part, layout definition part, style definition part, and colors part.
/// </summary>
[OpenXmlType(typeof(DXDD.RelationshipIds))]
[DataContract]
[XmlRoot("RelationshipIds", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DMD.GraphicData))]
public class RelationshipIds: ModelElement<DXDD.RelationshipIds>
{
  /// <summary>
  /// Explicit Relationship to Diagram Data Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.RelationshipIds.DataPart))]
  public string? DataPart 
  {
    get => GetProperty(ref _DataPart, GetBackstageObject()?.DataPart);
    set => SetProperty(ref _DataPart, value);
  }
  private string? _DataPart;

  /// <summary>
  /// Explicit Relationship to Diagram Layout Definition Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.RelationshipIds.LayoutPart))]
  public string? LayoutPart 
  {
    get => GetProperty(ref _LayoutPart, GetBackstageObject()?.LayoutPart);
    set => SetProperty(ref _LayoutPart, value);
  }
  private string? _LayoutPart;

  /// <summary>
  /// Explicit Relationship to Style Definition Part
  /// </summary>
  /// <remarks>
  /// xmlns:r=http://schemas.openxmlformats.org/officeDocument/2006/relationships
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.RelationshipIds.StylePart))]
  public string? StylePart 
  {
    get => GetProperty(ref _StylePart, GetBackstageObject()?.StylePart);
    set => SetProperty(ref _StylePart, value);
  }
  private string? _StylePart;

  /// <summary>
  /// Explicit Relationship to Diagram Colors Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.RelationshipIds.ColorPart))]
  public string? ColorPart 
  {
    get => GetProperty(ref _ColorPart, GetBackstageObject()?.ColorPart);
    set => SetProperty(ref _ColorPart, value);
  }
  private string? _ColorPart;
}