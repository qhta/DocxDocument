namespace DocumentModel.Wordprocessing;
/// <summary>
///   Defines the TableRowAlignmentValues enumeration.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DXW.TableRowAlignmentValues))]
public enum TableRowAlignment
{
  /// <summary>
  ///   Align Left.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableRowAlignmentValues),nameof(DXW.TableRowAlignmentValues.Left))]
  Left,
  /// <summary>
  ///   Align Center. 
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableRowAlignmentValues),nameof(DXW.TableRowAlignmentValues.Center))]
  Center,
  /// <summary>
  ///   Align Right.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableRowAlignmentValues),nameof(DXW.TableRowAlignmentValues.Right))]
  Right
}