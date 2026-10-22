namespace DocumentModel.Vml;

/// <summary>
///   Rule Set.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Rule</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXVO.Rules))]
[OpenXmlItem(typeof(DXVO.Rule))]
[DataContract]
[XmlRoot("Rules", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(ShapeLayout))]
[DirectAccess(false)]
public partial class Rules : ModelElementCollection<Rule, DXVO.Rules, DXVO.Rule>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rules.Extension))]
  public ExtensionHandlingBehavior? Extension
  {

    get => GetProperty(ref _Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

}

