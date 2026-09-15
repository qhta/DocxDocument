namespace DocumentModel;

/// <summary>
/// Interface used to classify model elements that are child items of a parent object, with a specific type constraint on the parent.
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IChildItem<T>: IChildItem where T: ModelElement
{
  
}