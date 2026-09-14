namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a graphic frame in chart drawings, including general drawing properties and frame-specific drawing settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.NonVisualGraphicFrameProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(GraphicFrame))]
public partial class NonVisualGraphicFrameProperties: ModelElement<DXDCD.NonVisualGraphicFrameProperties>
{
  public NonVisualGraphicFrameProperties() { }

  /// <summary>
  /// General non-visual properties for the graphic frame, such as identifier, name, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualGraphicFrameProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual drawing properties specific to the graphic frame, including locking and editing restrictions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualGraphicFrameProperties.NonVisualGraphicFrameDrawingProperties))]
  public NonVisualGraphicFrameDrawingProperties? NonVisualGraphicFrameDrawingProperties
  {
    get => GetProperty<NonVisualGraphicFrameDrawingProperties>(ref _NonVisualGraphicFrameDrawingProperties, 
        GetBackstageObject()?.NonVisualGraphicFrameDrawingProperties);
    set => SetProperty(ref _NonVisualGraphicFrameDrawingProperties, value);
  }
  private NonVisualGraphicFrameDrawingProperties? _NonVisualGraphicFrameDrawingProperties;
}
