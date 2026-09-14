namespace DocumentModel.Vml;

/// <summary>
///   Complex.
/// </summary>
[OpenXmlType(typeof(DXVO.Complex))]
[DataContract]
[XmlRoot("Complex", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(ShapeType))]
public partial class Complex: ModelElement<DXVO.Complex>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Complex.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;
}