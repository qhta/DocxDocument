namespace DocumentModel.Drawings;

/// <summary>
/// Collection of color transformations that can be applied to drawing elements.
/// </summary>
[LazyLoad]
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
}
