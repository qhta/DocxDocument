using Qhta.Conversion;

namespace DocumentModel.Drawings;

/// <summary>
/// Collection of color transformations that can be applied to drawing elements.
/// </summary>
public class ColorTransformations : ContentItemsCollection<ColorTransformation>, IEnumerable<ColorTransformation>
{
  /// <summary>
  /// Default constructor for the <see cref="ColorTransformations"/> class
  /// </summary>
  public ColorTransformations() : base() { }

  /// <summary>
  /// Constructor for the <see cref="ColorTransformations"/> class that takes a parent <see cref="ModelElement"/>.
  /// </summary>
  /// <param name="parent">The parent <see cref="ModelElement"/> for this collection.</param>
  /// <param name="dataSource">The underlying OpenXmlCompositeElement that provides the XML structure for the collection. Can be null.</param>
  public ColorTransformations(ModelElement parent, DX.OpenXmlCompositeElement? dataSource) : base(parent, dataSource)
  {
  }

  /// <summary>
  /// Returns an enumerator that iterates through the collection.
  /// </summary>
  /// <returns>An enumerator for <see cref="ColorTransformation"/> items.</returns>
  public new IEnumerator<ColorTransformation> GetEnumerator()
  {
    return base.GetEnumerator();
  }

  /// <summary>
  /// Finds a color transformation of the specified type (generic method).
  /// </summary>
  /// <typeparam name="TTrans"></typeparam>
  /// <returns></returns>

  public TTrans? Find<TTrans>() where TTrans: ColorTransformation
  {
    foreach (var transformation in this)
    {
      if (transformation is TTrans found)
      {
        return found;
      }
    }
    return null;
  }

  /// <summary>
  /// Finds a color transformation of the specified type (non-generic method).
  /// </summary>
  /// <param name="transType"></param>
  /// <returns></returns>
  public ColorTransformation? Find(Type transType)
  {
    foreach (var transformation in this)
    {
      if (transformation.GetType().IsEqualOrSubclassOf(transType))
      {
        return transformation;
      }
    }
    return null;
  }

  /// <summary>
  /// Overrides the Add method to prevent adding items directly to the collection. Instead, use the AddModelElement method to add model elements to the collection.
  /// </summary>
  /// <param name="modelItem"></param>
  public override void Add(ModelElement modelItem)
  {
    if (!IsLoading)
      AddModelElement(modelItem);// Disable adding items directly to the collection. Use AddModelElement instead.
  }

  /// <summary>
  /// Adds a model Item to the collection.
  /// </summary>
  /// <param name = "modelItem">The modelItem to add.</param>
  public override void AddModelElement(ModelElement modelItem)
  {
    var backstageElement = GetBackstageObject(true);
    if (backstageElement is not DX.OpenXmlCompositeElement openXmlCompositeElement)
      throw new InvalidOperationException("Backstage element of content modelItem collection must be a OpenXmlCompositeElement");

    var openXmlElement = (modelItem as IUpdatableElement).GetBackstageObject(true) as DX.OpenXmlElement;
    if (openXmlElement is null)
    {
      openXmlElement = modelItem.GetBackstageObject(true) as DX.OpenXmlElement;
      if (openXmlElement is null)
        throw new InvalidOperationException("Backstage element of modelItem must be a OpenXmlElement");
      //Debug.WriteLine($"Created {openXmlElement.GetType().FullName} for modelItem of type {modelItem.GetType().FullName}");
    }
    if (openXmlElement is not DXW.TextType)
      modelItem.UpdateData(openXmlElement);

    openXmlCompositeElement.AppendChild(openXmlElement);

  }
}
