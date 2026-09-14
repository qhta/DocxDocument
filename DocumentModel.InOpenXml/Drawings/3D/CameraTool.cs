namespace DocumentModel.Drawings;

/// <summary>
/// Camera tool settings for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXO10D.CameraTool))]
[DataContract]
[XmlRoot("CameraTool", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualPicturePropertiesExtension))]
public partial class CameraTool: ModelElement<DXO10D.CameraTool>
{
  /// <summary>
  /// Cell range.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.CameraTool.CellRange))]
  public string? CellRange
  {
    get => GetProperty(ref _CellRange, GetBackstageObject()?.CellRange);
    set => SetProperty(ref _CellRange, value);
  }
  private string? _CellRange;

  /// <summary>
  /// Shape ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.CameraTool.ShapeId))]
  public string? ShapeId
  {
    get => GetProperty(ref _ShapeId, GetBackstageObject()?.ShapeId);
    set => SetProperty(ref _ShapeId, value);
  }
  private string? _ShapeId;
}