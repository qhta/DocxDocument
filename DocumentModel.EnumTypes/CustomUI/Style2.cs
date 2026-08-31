namespace DocumentModel.CustomUI;

/// <summary>
/// Defines the ButtonStyle enumeration.
/// Used in types such as BackstageGroupButton, ChartSpaceConverter.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DocumentFormat.OpenXml.Office2010.CustomUI.Style2Values))]
public enum ButtonStyle
{
  /// <summary>
  /// Specifies the normal Ioption.
  /// </summary>
  [OpenXmlEnumValue("Normal")]
  Normal,
  /// <summary>
  /// Specifies the borderless Ioption.
  /// </summary>
  [OpenXmlEnumValue("Borderless")]
  Borderless,
  /// <summary>
  /// Specifies the large Ioption.
  /// </summary>
  [OpenXmlEnumValue("Large")]
  Large
}

