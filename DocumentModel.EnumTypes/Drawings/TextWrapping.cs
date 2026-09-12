namespace DocumentModel.Drawings;
/// <summary>
///   Defines the TextWrappingValues enumeration.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DocumentFormat.OpenXml.Drawing.TextWrappingValues))]
public enum TextWrapping
{
  /// <summary>
  ///   Default Text Wrapping Around Frame.
  /// </summary>
  Square,
  /// <summary>
  ///   No Text Wrapping Around Frame.
  /// </summary>
  None
}