namespace DocumentModel;

/// <summary>
///   Defines the TableWidthUnitValues enumeration.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DXW.TableWidthUnitValues))]
[OpenXmlEnumType(typeof(DXW.TableWidthValues))]
public enum TableMeasureType
{

  /// <summary>
  ///   No Width.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableWidthUnitValues), nameof(DXW.TableWidthUnitValues.Nil))]
  [OpenXmlEnumValue(typeof(DXW.TableWidthValues), nameof(DXW.TableWidthValues.Nil))]
  Nil,


  /// <summary>
  ///  Determined Width in Twips.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableWidthUnitValues), nameof(DXW.TableWidthUnitValues.Dxa))]
  [OpenXmlEnumValue(typeof(DXW.TableWidthValues), nameof(DXW.TableWidthValues.Dxa))]
  Absolute,


  /// <summary>
  ///   Width in Fiftieths of a Percent.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableWidthUnitValues), nameof(DXW.TableWidthUnitValues.Pct))]
  Relative,

  /// <summary>
  ///   Automatically Determined Width.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXW.TableWidthUnitValues), nameof(DXW.TableWidthUnitValues.Auto))]
  Auto,
}