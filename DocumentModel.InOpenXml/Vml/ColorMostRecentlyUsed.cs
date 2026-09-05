namespace DocumentModel.Vml;

/// <summary>
///   Most Recently Used Colors.
/// </summary>
[OpenXmlType(typeof(DXVO.ColorMostRecentlyUsed))]
[DataContract]
[XmlRoot("ColorMostRecentlyUsed", Namespace = "DocumentModel.Vml")]
public partial class ColorMostRecentlyUsed: ModelElement<DXVO.ColorMostRecentlyUsed>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMostRecentlyUsed.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Recent colors
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMostRecentlyUsed.Colors))]
  public string? Colors
  {
    get => GetStringProperty(ref _Colors, GetBackstageElement()?.Colors);
    set => UpdateStringField(ref _Colors, value);
  }

  private string? _Colors;
}