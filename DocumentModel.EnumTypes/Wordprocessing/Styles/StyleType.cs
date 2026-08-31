namespace DocumentModel.Wordprocessing;
/// <summary>
///   Defines the StyleValues enumeration.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DocumentFormat.OpenXml.Math.StyleValues))]
public enum StyleType
{
  /// <summary>
  ///   Paragraph GroupStyle.
  /// </summary>
  Paragraph,
  /// <summary>
  ///   Character GroupStyle.
  /// </summary>
  Character,
  /// <summary>
  ///   Table GroupStyle.
  /// </summary>
  Table,
  /// <summary>
  ///   Numbering GroupStyle.
  /// </summary>
  Numbering,
  ///// <summary>
  ///// Reserved for internal use.
  ///// </summary>
  //ParagraphOnly = 5,
  ///// <summary>
  ///// Reserved for internal use.
  ///// </summary>
  //Linked = 6
}