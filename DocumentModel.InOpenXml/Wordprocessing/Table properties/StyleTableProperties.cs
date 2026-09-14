namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents style table properties for a table in a Wordprocessing document.
/// This class provides properties for row and column band sizes, enabling advanced table styling and formatting options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableBorders</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.StyleTableProperties))]
[DataContract]
[XmlRoot("StyleTableProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Style))]
[ChildOf(typeof(StyleDefinitions))]
public partial class StyleTableProperties : BaseTableProperties<DXW.StyleTableProperties>
{
  /// <summary>
  /// Table style row band size, specifying the number of rows in each band for table styling.
  /// </summary>
  public Int32? TableStyleRowBandSize { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Table style column band size, specifying the number of columns in each band for table styling.
  /// </summary>
  public Int32? TableStyleColumnBandSize { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
