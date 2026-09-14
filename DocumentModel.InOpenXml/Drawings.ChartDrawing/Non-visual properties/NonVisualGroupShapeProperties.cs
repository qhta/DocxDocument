namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a group shape in chart drawings, including general drawing properties and group-specific drawing settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.NonVisualGroupShapeProperties))]
[DataContract]
[XmlRoot("NonVisualGroupShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(GroupShape))]
public partial class NonVisualGroupShapeProperties: ModelElement<DXDCD.NonVisualGroupShapeProperties>
{
  /// <summary>
  /// General non-visual properties for the group shape, such as identifier, name, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualGroupShapeProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual drawing properties specific to the group shape, including locking options and extension data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualGroupShapeProperties.NonVisualGroupShapeDrawingProperties))]
  public NonVisualGroupShapeDrawingProperties? NonVisualGroupShapeDrawingProperties
  {
    get => GetProperty<NonVisualGroupShapeDrawingProperties>(ref _NonVisualGroupShapeDrawingProperties, GetBackstageObject()?.NonVisualGroupShapeDrawingProperties);
    set => SetProperty(ref _NonVisualGroupShapeDrawingProperties, value);
  }
  private NonVisualGroupShapeDrawingProperties? _NonVisualGroupShapeDrawingProperties;
}
