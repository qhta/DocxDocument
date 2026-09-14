namespace DocumentModel.Drawings;
/// <summary>
///   Represents sketch type properties for a line, indicating the presence of various sketch styles.
/// </summary>
[OpenXmlType(typeof(DXO21DSS.LineSketchTypeProperties))]
[DataContract]
[XmlRoot("LineSketchTypeProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(LineSketchStyleProperties))]
public partial class LineSketchTypeProperties : ModelElement<DXO21DSS.LineSketchTypeProperties>
{
  /// <summary>
  ///   Indicates whether the "None" sketch style is present.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DSS.LineSketchTypeProperties.LineSketchNoneEmpty))]
  public bool? LineSketchNoneEmpty
  {
    get => GetProperty(ref _LineSketchNoneEmpty, GetBackstageObject()?.LineSketchNoneEmpty);
    set => SetProperty(ref _LineSketchNoneEmpty, value);
  }
  private bool? _LineSketchNoneEmpty;

  /// <summary>
  ///   Indicates whether the "Curved" sketch style is present.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DSS.LineSketchTypeProperties.LineSketchCurvedEmpty))]
  public bool? LineSketchCurvedEmpty
  {
    get => GetProperty(ref _LineSketchCurvedEmpty, GetBackstageObject()?.LineSketchCurvedEmpty);
    set => SetProperty(ref _LineSketchCurvedEmpty, value);
  }
  private bool? _LineSketchCurvedEmpty;

  /// <summary>
  ///   Indicates whether the "Freehand" sketch style is present.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DSS.LineSketchTypeProperties.LineSketchFreehandEmpty))]
  public bool? LineSketchFreehandEmpty
  {
    get => GetProperty(ref _LineSketchFreehandEmpty, GetBackstageObject()?.LineSketchFreehandEmpty);
    set => SetProperty(ref _LineSketchFreehandEmpty, value);
  }
  private bool? _LineSketchFreehandEmpty;

  /// <summary>
  ///   Indicates whether the "Scribble" sketch style is present.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DSS.LineSketchTypeProperties.LineSketchScribbleEmpty))]
  public bool? LineSketchScribbleEmpty
  {
    get => GetProperty(ref _LineSketchScribbleEmpty, GetBackstageObject()?.LineSketchScribbleEmpty);
    set => SetProperty(ref _LineSketchScribbleEmpty, value);
  }
  private bool? _LineSketchScribbleEmpty;
}