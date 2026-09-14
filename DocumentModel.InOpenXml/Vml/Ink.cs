namespace DocumentModel.Vml;

/// <summary>
///   Ink.
/// </summary>
[OpenXmlType(typeof(DXVO.Ink))]
[DataContract]
[XmlRoot("Ink", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Shape))]
public partial class Ink: ModelElement<DXVO.Ink>
{
  /// <summary>
  ///   Ink Data
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Ink.InkData))]
  public Base64Binary? InkData
  {
    get => GetProperty<Base64Binary>(ref _InkData, GetBackstageObject()?.InkData);
    set => SetProperty(ref _InkData, value);
  }
  private Base64Binary? _InkData;

  /// <summary>
  ///   Annotation Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Ink.AnnotationFlag))]
  public bool? AnnotationFlag
  {
    get => GetProperty<bool>(ref _AnnotationFlag, GetBackstageObject()?.AnnotationFlag);
    set => SetProperty(ref _AnnotationFlag, value);
  }
  private bool? _AnnotationFlag;
}