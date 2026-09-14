namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents application-specific non-visual drawing properties for chart drawing elements.
/// </summary>
/// <remarks>
///   This class defines application-level properties
///   that affect the behavior and interaction of chart drawing objects but do not impact their visual
///   appearance. These properties include macro associations for interactive behavior and publication
///   status for content management. Non-visual properties are essential for defining the functional
///   characteristics of drawing elements beyond their graphical representation, enabling features such
///   as scripted interactions and document workflow management.
/// </remarks>
[OpenXmlType(typeof(DXO10DCD.ApplicationNonVisualDrawingProperties))]
[DataContract]
[XmlRoot("ApplicationNonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ContentPart))]
public partial class ApplicationNonVisualDrawingProperties : ModelElement<DXO10DCD.ApplicationNonVisualDrawingProperties>
{
  /// <summary>
  /// Specifies the macro.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ApplicationNonVisualDrawingProperties.Macro))]
  public string? Macro
  {
    get => GetProperty(ref _Macro, GetBackstageObject()?.Macro);
    set => SetProperty(ref _Macro, value);
  }
  private string? _Macro;

  /// <summary>
  /// Specifies the published.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ApplicationNonVisualDrawingProperties.Published))]
  public bool? Published
  {
    get => GetProperty<bool>(ref _Published, GetBackstageObject()?.Published);
    set => SetProperty(ref _Published, value);
  }
  private bool? _Published;
}