namespace DocumentModel.Vml;

/// <summary>
///   Ink.
/// </summary>
[OpenXmlType(typeof(DXVO.Ink))]
[DataContract]
[XmlRoot("Ink", Namespace = "DocumentModel.Vml")]
public partial class Ink: ModelElement<DXVO.Ink>
{
  /// <summary>
  ///   Ink Data
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Ink.InkData))]
  public Base64Binary? InkData
  {
    get => _InkData ??= (Base64Binary?)GetProperty<Base64Binary?>(GetBackstageElement()?.InkData);
    set => UpdateField(ref _InkData, value, nameof(InkData));
  }

  private Base64Binary? _InkData;

  /// <summary>
  ///   Annotation Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Ink.AnnotationFlag))]
  public bool? AnnotationFlag
  {
    get => _AnnotationFlag ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AnnotationFlag);
    set => UpdateField(ref _AnnotationFlag, value, nameof(AnnotationFlag));
  }

  private bool? _AnnotationFlag;
}