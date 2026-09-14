namespace DocumentModel.Vml;

/// <summary>
///   Most Recently Used Colors.
/// </summary>
[OpenXmlType(typeof(DXVO.ColorMostRecentlyUsed))]
[DataContract]
[XmlRoot("ColorMostRecentlyUsed", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(ShapeDefaults))]
public partial class ColorMostRecentlyUsed: ModelElement<DXVO.ColorMostRecentlyUsed>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMostRecentlyUsed.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Recent colors
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMostRecentlyUsed.Colors))]
  public string? Colors
  {
    get => GetProperty(ref _Colors, GetBackstageObject()?.Colors);
    set => SetProperty(ref _Colors, value);
  }
  private string? _Colors;
}