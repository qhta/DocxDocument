namespace DocumentModel.DocumentProperties;

/// <summary>
/// Wrapper for BuiltInProperties to implement IDocumentProperties interface.
/// </summary>
public partial class BuiltInPropertiesWrapper : DMPr.IDocumentProperties
{

  private readonly BuiltInProperties _builtInProperties;

  /// <summary>
  /// Initializes a new instance of the <see cref="BuiltInPropertiesWrapper"/> class that wraps the specified <see cref="BuiltInProperties"/> instance.
  /// </summary>
  /// <param name="builtInProperties">The <see cref="BuiltInProperties"/> instance to wrap.</param>
  public BuiltInPropertiesWrapper(BuiltInProperties builtInProperties)
  {
    _builtInProperties = builtInProperties;
  }

  /// <summary>
  /// Returns an enumerator that iterates through the collection of built-in document properties.
  /// </summary>
  /// <returns></returns>
  public IEnumerator<DMPr.IDocumentProperty> GetEnumerator()
  {
    return _builtInProperties.GetEnumerator();
  }

  /// <summary>
  /// Returns an enumerator that iterates through the collection of built-in document properties.
  /// </summary>
  /// <returns></returns>
  IEnumerator IEnumerable.GetEnumerator()
  {
    return GetEnumerator();
  }

  /// <summary>
  /// This method is needed by XmlSerializer
  /// </summary>
  /// <param name="item"></param>
  public void Add(object item)
  {
    throw new NotSupportedException();
  }
  /// <summary>
  /// Gets or sets the document property with the specified name.
  /// </summary>
  /// <param name="Index">The name of the document property.</param>
  /// <returns>The document property with the specified name.</returns>
  public DMPr.IDocumentProperty this[object Index]
  {
    get => _builtInProperties[(string)Index];
    set => _builtInProperties[(string)Index] = (BuiltInProperty)value;
  }
}
