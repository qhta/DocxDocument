using DocumentModel.Generated;

using Qhta.OpenXmlTools;

namespace DocumentModel;
/// <summary>
///   Represents a model element that wraps an OpenXml element of the specified type, providing synchronization and data binding between the document model and OpenXml representation.
///   Supports loading, updating, and detaching data from WordprocessingML or other OpenXml-based elements.
/// </summary>
/// <typeparam name = "OpenXmlElementType">Specifies the type of the underlying OpenXml element being wrapped and synchronized.</typeparam>
public abstract partial class ModelElement<OpenXmlElementType> : ModelElement,
  IUpdatableElement, IDirectAccessElement
  where OpenXmlElementType: class
  //where OpenXmlElementTypes : DX.OpenXmlElement // this constraint can cause issue with PackageProperties
{

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ModelElement{Format}"/> class.
  /// </summary>
  protected ModelElement()
  {
    if (!typeof(OpenXmlElementType).IsAbstract)
    {
      var openXmlElement = Activator.CreateInstance<OpenXmlElementType>();
      SetBackstageObject(openXmlElement);
    }
  }

  /// <summary>
  /// Initializes a new instance of the ModelElement class with the specified parent element. 
  /// </summary>
  /// <param name="parent">The parent ModelElement that contains this element. Can be null if the element has no parent.</param>
  protected ModelElement(ModelElement parent) : base(parent)
  {
    if (!typeof(OpenXmlElementType).IsAbstract)
    {
      var openXmlElement = Activator.CreateInstance<OpenXmlElementType>();
      SetBackstageObject(openXmlElement);
    }
  }

  /// <summary>
  /// Initializes a new instance of the ModelElement class with the specified parent element and Open XML element.  
  /// </summary>
  /// <param name="parent">The parent ModelElement that contains this element. Can be null if this is a root element.</param>
  /// <param name="openXmlElement">The OpenXmlElement that provides the underlying Open XML data for this model element. Must not be null.</param>
  protected ModelElement(ModelElement parent, OpenXmlElementType? openXmlElement) : base(parent)
  {
    SetBackstageObject((OpenXmlElementType?)openXmlElement);
  }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ModelElement{Format}"/> class with the specified OpenXml element.
  /// </summary>
  /// <param name = "openXmlElement">The OpenXml element to wrap and synchronize with. It can't be null</param>
  protected ModelElement(OpenXmlElementType openXmlElement)
  {
    SetBackstageObject((OpenXmlElementType)openXmlElement);
  }


  /// <summary>
  /// Gets the target model item type corresponding to the specified OpenXml element type, based on the defined mapping between OpenXml element types and model element types.
  /// </summary>
  /// <param name="openXmlElement">The OpenXml element for which to get the corresponding model item type.</param>
  /// <returns>The target model item type corresponding to the specified OpenXml element.</returns>
  /// <exception cref="NotSupportedException"></exception>
  public virtual Type GetTargetModelItemType(DX.OpenXmlElement openXmlElement)
  {
    var modelItemType = OpenXmlElementMapper.GetModelElementType(openXmlElement.GetType());
    Debug.Assert(modelItemType != null, "modelItemType should not be null");
    return modelItemType!;
  }

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override OpenXmlElementType? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as OpenXmlElementType;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemTypes = OpenXmlElementMapper.GetOpenXmlElementTypes(modelItemType);
      if (openXmlItemTypes.Length > 1)
        throw new InvalidOperationException($"Multiple OpenXml element types found for model element type {modelItemType}.");
      var openXmlItemType = openXmlItemTypes.First();
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as OpenXmlElementType;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }

  /// <summary>
  /// Override of LoadData that loads data from the attached OpenXmlElement.
  /// </summary>
  public override bool LoadBackstageData(object? context)
  {
    var updatableObject = GetBackstageObject();
    if (updatableObject != null)
    {
      LoadData(updatableObject, context);
      return true;
    }
    return base.LoadBackstageData(context);
  }

  /// <summary>
  /// Tries to load data from the specified OpenXmlElement if direct access is enabled and the element is of the expected type.
  /// </summary>
  /// <param name="openXmlElement">The Open XML element to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  /// <returns>True if the data was successfully loaded or if direct access is enabled; otherwise, false.</returns>
  public override bool TryLoadData(object openXmlElement, object? context)
  {
    //if (openXmlElement is not OpenXmlType typedElement)
    // throw new ApplicationException("The provided object is not of the expected OpenXmlType.");
    if (HasDirectAccess)
    {
      SetBackstageObject(openXmlElement);
      return true;
    }
    return base.LoadData(openXmlElement, context);
  }

  /// <summary>
  /// Updates the attached OpenXmlElement with current data. 
  /// </summary>
  public override bool UpdateBackstageObject(object? context)
  {
    var updatableObject = GetBackstageObject();
    if (updatableObject != null)
    {
      UpdateData(updatableObject, context);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Checks if the current model element has direct access to its underlying OpenXmlElement, based on the presence of the DirectAccessAttribute and the non-null state of the _openXmlElement field.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool HasDirectAccess => true;//ModelTypeMapping.HasDirectAccess(this.GetType());

  /// <summary>
  /// Gets the next ModelElement in the collection or sequence, based on the current element's position within its parent collection or OpenXml structure. Returns null if there is no next element.
  /// </summary>
  public override ModelElement? GetNext()
  {
    if (Collection is IList list)
    {
      int index = list.IndexOf(this);
      if (index >= 0 && index < list.Count - 1)
        return list[index + 1] as ModelElement;
    }
    if (GetBackstageObject() is DX.OpenXmlCompositeElement sourceCompositeElement)
    {
      var nextElement = sourceCompositeElement.NextElement();
      if (nextElement != null)
      {
        var modelItemType = GetTargetModelItemType(nextElement);
        return (ModelElement?)OpenXmlElementConverter.ConvertFrom(nextElement, modelItemType);
      }
    }

    if (Parent is IDirectAccessElement directAccessElement && directAccessElement.HasDirectAccess)
    {
      var backstageObject = directAccessElement.GetBackstageObject();
      if (backstageObject is DX.OpenXmlCompositeElement compositeElement)
      {
        var nextElement = compositeElement.NextElement();
        if (nextElement != null)
        {
          var modelItemType = directAccessElement.GetTargetModelItemType(nextElement);
          Debug.Assert(modelItemType != null, "modelItemType should not be null");
          return (ModelElement?)OpenXmlElementConverter.ConvertFrom(nextElement, modelItemType);
        }
      }

    }
    return base.GetNext();
  }
}