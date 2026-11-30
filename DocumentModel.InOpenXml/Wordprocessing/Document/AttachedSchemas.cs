using DocumentFormat.OpenXml.EMMA;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of additional schemas attached to a WordprocessingML document.
/// This class provides access to and management of <see cref = "Schema"/> objects, enabling advanced integration and validation of custom XML data using external or supplementary XML schemas.
/// </summary>
[OpenXmlType(typeof(DXW.AttachedSchema))]
[DataContract]
[XmlRoot("AttachedSchemas", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
[DirectAccess(false)]
public partial class AttachedSchemas : ModelElementCollection<AttachedSchema, DXW.Settings, DXW.AttachedSchema>
{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public AttachedSchemas()
  {
  }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "parent">The parent document settings element.</param>
  /// <param name = "openXmlCollection">The underlying OpenXml collection element.</param>
  public AttachedSchemas(DocumentSettings parent, DXW.Settings openXmlCollection) : base(parent, openXmlCollection)
  {
  }
}