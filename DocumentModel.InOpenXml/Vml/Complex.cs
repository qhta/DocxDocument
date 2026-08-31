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
    get => _Extension ??= GetObjectProperty<ExtensionHandlingBehavior>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;
}