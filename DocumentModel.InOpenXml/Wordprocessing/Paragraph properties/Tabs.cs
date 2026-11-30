namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of custom tab stop elements in a WordprocessingML document.
/// This class provides access to and management of <see cref = "TabStop"/> objects, enabling advanced control over tab alignment, leader characters, and tab stop positions within paragraphs.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.TabStop</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Tabs))]
[DataContract]
[XmlRoot("Tabs", Namespace= "urn:docmodel:wordprocessing")]
[ChildOf(typeof(ParagraphProperties))]
[ChildOf(typeof(PreviousParagraphProperties))]
public sealed partial class Tabs : ModelElementCollection<TabStop, DXW.Tabs, DXW.TabStop>
{
  /// <summary>
  /// Default constructor needed for serialization and deserialization.
  /// </summary>
  public Tabs() : base() { }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name="items"></param>
  public Tabs(IEnumerable<TabStop> items) : base(items) { }

}
