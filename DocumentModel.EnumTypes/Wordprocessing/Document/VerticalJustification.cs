namespace DocumentModel.Wordprocessing;
/// <summary>
///   Defines the VerticalJustificationValues enumeration.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DocumentFormat.OpenXml.Wordprocessing.VerticalJustificationValues))]
public enum VerticalJustification
{
  /// <summary>
  ///   Align Top.
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Wordprocessing.VerticalJustificationValues.Top))]
  Top,
  /// <summary>
  ///   Align Center.
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Wordprocessing.VerticalJustificationValues.Center))]
  Center,
  /// <summary>
  ///   Vertical Justification.
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Wordprocessing.VerticalJustificationValues.Both))]
  Both,
  /// <summary>
  ///   Align Bottom.
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Wordprocessing.VerticalJustificationValues.Bottom))]
  Bottom
}