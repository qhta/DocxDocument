namespace DocumentModel.Wordprocessing;
/// <summary>
/// Collection of active writing styles applied to the document.
/// </summary>
[OpenXmlType(typeof(DXW.ActiveWritingStyle))]
[DataContract]
[XmlRoot("ActiveWritingStyles", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
[DirectAccess(false)]
public partial class ActiveWritingStyles : ModelElementCollection<ActiveWritingStyle, DXW.Settings, DXW.ActiveWritingStyle>
{
  /// <summary>
  /// Default constructor. Initializes an empty collection of active writing styles.
  /// </summary>
  public ActiveWritingStyles() : base()
  {
  }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "parent">The parent document settings element.</param>
  /// <param name = "openXmlCollection">The underlying OpenXml collection element.</param>
  public ActiveWritingStyles(DocumentSettings parent, DXW.Settings? openXmlCollection) : base(parent, openXmlCollection)
  {
  }

}