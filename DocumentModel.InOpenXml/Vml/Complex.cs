namespace DocumentModel.Vml;

/// <summary>
///   Complex.
/// </summary>
[OpenXmlType(typeof(DXVO.Complex))]
[DataContract]
[XmlRoot("Complex", Namespace = "DocumentModel.Vml")]
public partial class Complex: ModelElement<DXVO.Complex>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Complex.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;
}