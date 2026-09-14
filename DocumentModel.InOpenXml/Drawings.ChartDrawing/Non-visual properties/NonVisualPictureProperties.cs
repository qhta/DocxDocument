namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a picture in chart drawings, including general drawing properties and picture-specific drawing settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualPictureDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.NonVisualPictureProperties))]
[DataContract]
[XmlRoot("NonVisualPictureProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(Picture))]
public partial class NonVisualPictureProperties: ModelElement<DXDCD.NonVisualPictureProperties>
{
  /// <summary>
  /// General non-visual properties for the picture, such as identifier, name, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualPictureProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual drawing properties specific to the picture, including resizing preferences, locking options, and extension data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualPictureProperties.NonVisualPictureDrawingProperties))]
  public NonVisualPictureDrawingProperties? NonVisualPictureDrawingProperties
  {
    get => GetProperty<NonVisualPictureDrawingProperties>(ref _NonVisualPictureDrawingProperties, GetBackstageObject()?.NonVisualPictureDrawingProperties);
    set => SetProperty(ref _NonVisualPictureDrawingProperties, value);
  }
  private NonVisualPictureDrawingProperties? _NonVisualPictureDrawingProperties;
}
