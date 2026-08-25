namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents an abstract base class for defining a strongly-typed relationship element within a document model.
/// </summary>
/// <remarks>This class provides common properties for relationship elements, such as the relationship identifier
/// and target URI. It is intended to be inherited by concrete relationship types that map to specific document
/// relationships.</remarks>
/// <typeparam name = "T">The type of the underlying relationship element represented by this class. Must be a type derived from
/// DXW.RelationshipType.</typeparam>
[OpenXmlType(typeof(DXW.RelationshipType))]
[DataContract]
[XmlRoot("RelationshipType", Namespace = "DocumentModel.Wordprocessing")]
public abstract partial class RelationshipType<T> : ModelElement<T>, IRelationshipType where T : DXW.RelationshipType
{
  /// <summary>
  /// Identifier of the relationship, corresponding to the 'r:id' attribute in the Open XML schema.
  /// This property is used to link the relationship to a specific part or resource within the document.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.RelationshipType.Id))]
  public string? Id { get => _Id; set => UpdateField(ref _Id, value, nameof(Id)); }
  private string? _Id;

  /// <summary>
  /// Attaches the specified WordprocessingDocument and loads its data into the current instance.
  /// </summary>
  /// <param name = "wordprocessingDocument">The WordprocessingDocument to attach and load.</param>
  public override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndLoad(wordprocessingDocument);
  }

  /// <summary>
  /// Attaches the specified WordprocessingDocument and updates the associated data.
  /// </summary>
  /// <param name = "wordprocessingDocument">The WordprocessingDocument to attach and use for updating data.</param>
  public override void AttachAndUpdate(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndUpdate(wordprocessingDocument);
  }

  /// <summary>
  /// Updates the backstage data in the WordprocessingDocument.
  /// </summary>
  /// <remarks>If the associated Document is not available, the method does not perform any
  /// update.</remarks>
  /// <param name="context">An optional context object that can be used to pass additional information for the update operation.</param>
  public override bool UpdateBackstageObject(object? context)
  {
    var document = WordprocessingDocument;
    if (document == null)
      return false;
    return UpdateData(document, context);
  }

  /// <summary>
  /// Loads data from the specified Document into the current instance.
  /// </summary>
  /// <remarks>This method updates the Id and Uri properties based on the relationship information found in the
  /// provided document, if available. If the relevant relationship is not present, the properties remain
  /// unchanged.</remarks>
  /// <param name = "document">The Document from which to load data.</param>
  public virtual bool LoadData(DXPP.WordprocessingDocument document)
  {
    DXW.RelationshipType? updatedElement = (DXW.RelationshipType?)GetBackstageElement();
    if (updatedElement != null)
    {
      Id = updatedElement.Id;
      return true;
    }
    return false;
  }

  /// <summary>
  /// Updates the specified Document with the current Id and Uri values.
  /// </summary>
  /// <remarks>This method sets the Id property and, if specified, the Uri property on the relationship element
  /// within the provided document. The document must contain a relationship element compatible with the update
  /// operation.</remarks>
  /// <param name = "document">The Document to update with new relationship data. Cannot be null.</param>
  public virtual bool UpdateData(DXPP.WordprocessingDocument document)
  {
    DXW.RelationshipType? updatedElement = (DXW.RelationshipType?)GetBackstageElement();
    if (updatedElement != null)
    {
      updatedElement.Id = Id;
      return true;
    }
    return false;
  }
}