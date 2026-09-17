namespace DocumentModel.Drawings;

/// <summary>
///   Generic abstract base class for fill formatting in DrawingML, parameterized by the specific OpenXml fill element type.
///   Enables type-safe modeling and manipulation of fill properties for shapes and graphical elements in Office Open XML documents.
/// </summary>
public abstract class Fill<T> : ModelElement<T>, IDrawingProperty where T : DX.OpenXmlElement
{
}

/// <summary>
///  Represents an abstract non-generic fill formatting element in DrawingML.
/// </summary>
public abstract class Fill : ModelElement
{
  /// <summary>
  ///  Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  protected abstract Type OpenXmlElementType { get; }

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override DX.OpenXmlElement? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as DX.OpenXmlElement;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as DX.OpenXmlElement;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }
}

