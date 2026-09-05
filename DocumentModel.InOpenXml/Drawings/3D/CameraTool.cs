namespace DocumentModel.Drawings;

/// <summary>
/// Camera tool settings for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXO10D.CameraTool))]
[DataContract]
[XmlRoot("CameraTool", Namespace = "DocumentModel.Drawings")]
public partial class CameraTool: ModelElement<DXO10D.CameraTool>
{
  /// <summary>
  /// Cell range.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.CameraTool.CellRange))]
  public string? CellRange
  {
    get => GetStringProperty(ref _CellRange, GetBackstageElement()?.CellRange);
    set => UpdateStringField(ref _CellRange, value);
  }

  private string? _CellRange;

  /// <summary>
  /// Shape ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.CameraTool.ShapeId))]
  public string? ShapeId
  {
    get => GetStringProperty(ref _ShapeId, GetBackstageElement()?.ShapeId);
    set => UpdateStringField(ref _ShapeId, value);
  }

  private string? _ShapeId;
}