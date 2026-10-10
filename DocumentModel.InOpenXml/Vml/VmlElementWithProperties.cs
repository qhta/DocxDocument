namespace DocumentModel.Vml;

/// <summary>
/// Base class for VML drawing elements that can contain properties as child elements.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class VmlElementWithProperties<T> : ModelElementWithItems<T> where T : DX.OpenXmlCompositeElement
{
  
}