namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents non-visual properties for a content part shape in a Wordprocessing document.
/// This class provides access to drawing properties and ink content part properties, enabling configuration and management of non-visual aspects for content part shapes.
/// </summary>
[OpenXmlType(typeof(DXO10W.WordNonVisualContentPartShapeProperties))]
[DataContract]
[XmlRoot("WordNonVisualContentPartShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class WordNonVisualContentPartShapeProperties : ModelElement<DXO10W.WordNonVisualContentPartShapeProperties>
{
  /// <summary>
  /// Non-visual properties for the drawing element, including identifiers, names, and descriptive information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.WordNonVisualContentPartShapeProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty(ref _NonVisualDrawingProperties, GetBackstageElement()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual properties specific to ink content parts, such as comment status and content part locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.WordNonVisualContentPartShapeProperties.NonVisualInkContentPartProperties))]
  public NonVisualInkContentPartProperties? NonVisualInkContentPartProperties
  {
    get => GetProperty(ref _NonVisualInkContentPartProperties, GetBackstageElement()?.NonVisualInkContentPartProperties);
    set => SetProperty(ref _NonVisualInkContentPartProperties, value);
  }
  private NonVisualInkContentPartProperties? _NonVisualInkContentPartProperties;
}