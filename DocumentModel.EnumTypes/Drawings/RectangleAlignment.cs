namespace DocumentModel.Drawings;
/// <summary>
///   Rectangle Alignments
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues))]
public enum RectangleAlignment
{
  /// <summary>
  ///   Rectangle Alignment Enum ( Top Left ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.TopLeft))]
  TopLeft,
  /// <summary>
  ///   Rectangle Alignment Enum ( Top ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.Top))]
  Top,
  /// <summary>
  ///   Rectangle Alignment Enum ( Top Right ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.TopRight))]
  TopRight,
  /// <summary>
  ///   Rectangle Alignment Enum ( Left ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.Left))]
  Left,
  /// <summary>
  ///   Rectangle Alignment Enum ( Center ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.Center))]
  Center,
  /// <summary>
  ///   Rectangle Alignment Enum ( Right ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.Right))]
  Right,
  /// <summary>
  ///   Rectangle Alignment Enum ( Bottom Left ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.BottomLeft))]
  BottomLeft,
  /// <summary>
  ///   Rectangle Alignment Enum ( Bottom ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.Bottom))]
  Bottom,
  /// <summary>
  ///   Rectangle Alignment Enum ( Bottom Right ).
  /// </summary>
  [OpenXmlEnumValue(nameof(DocumentFormat.OpenXml.Drawing.RectangleAlignmentValues.BottomRight))]
  BottomRight
}
