namespace DocumentModel.Math;

/// <summary>
/// Specific collection of OfficeMath items in a Math object, extending the generic ContentItemsCollection to handle ModelElement types. This collection is designed to accept any item and provides a mapping between OpenXml element types and model element types for proper data loading and synchronization within the document model.
/// </summary>
public class OpenMathItemsCollection : ContentItemsCollection
{
  /// <summary>
  /// Default constructor needed for XML serialization. Initializes a new instance of the OpenMathItemsCollection class.
  /// </summary>
  public OpenMathItemsCollection() { }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name="parent">Model element that owns this collection. Cannot be null.</param>
  /// <param name="openXmlOfficeMath">The OpenXml OfficeMath element to be wrapped by the collection. Can be null.</param>

  public OpenMathItemsCollection(DMM.OfficeMath parent, DXM.OfficeMath? openXmlOfficeMath) : base(parent, openXmlOfficeMath)
  {
  }

  /// <summary>
  /// Accepts source items. ParagraphProperties are not accepted.
  /// </summary>
  /// <param name="item"></param>
  /// <returns></returns>
  public override bool AcceptSourceItem(DX.OpenXmlElement item)
  {
    return item.GetType() != typeof(DXM.ParagraphProperties);
  }
}
