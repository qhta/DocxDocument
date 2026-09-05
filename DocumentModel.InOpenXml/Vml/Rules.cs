namespace DocumentModel.Vml;

/// <summary>
///   Rule Set.
/// </summary>
[OpenXmlType(typeof(DXVO.Rules))]
[OpenXmlItem(typeof(DXVO.Rule))]
[DataContract]
[XmlRoot("Rules", Namespace = "DocumentModel.Vml")]
public partial class Rules : ModelElementCollection<Rule, DXVO.Rules, DXVO.Rule>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rules.Extension))]
  public ExtensionHandlingBehavior? Extension
  {

    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;
}
