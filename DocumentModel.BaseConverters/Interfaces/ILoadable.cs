using System.Runtime.CompilerServices;

namespace DocumentModel;

/// <summary>
/// Interface for types that can be loaded, allowing clients to check if the object has been Loaded and to set its Loaded state.
/// </summary>
public interface ILoadable
{
  /// <summary>
  /// Gets a value indicating whether the element has direct access to its underlying OpenXml representation.
  /// </summary>
  public bool HasDirectAccess { [DebuggerStepThrough] get; }

  /// <summary>
  /// Gets or sets a value indicating whether lazy loading is enabled.
  /// </summary>
  public bool IsLazyLoadEnabled { [DebuggerStepThrough] get; }

  /// <summary>
  /// If LazyLoad is enabled, this method loads the related data from the data source and disables lazy loading.
  /// </summary>
  public bool TryLazyLoad();

  /// <summary>
  /// Checks if the object has been Loaded since it was last saved or loaded.
  /// This method should return true if any changes have been made to the object's state that would require saving.
  /// </summary>
  /// <returns></returns>
  public bool IsLoading { [DebuggerStepThrough] get; }

  /// <summary>
  /// Sets the loading state of the component.
  /// </summary>
  /// <param name="isLoading">true to indicate that the component is loading; otherwise, false.</param>
  public void SetIsLoading(bool isLoading);

  /// <summary>
  /// Sets the backstage object associated with this loadable component.
  /// </summary>
  /// <param name="element">The backstage object to associate with this loadable component.</param>
  /// <param name="context">The name of the calling member.</param>
  public void SetBackstageObject(object? element, [CallerMemberName] string context = "");

  /// <summary>
  /// Loads backstage data into the current object, updating its state accordingly.
  /// </summary>
  /// <param name="context">An optional context object that can be used to pass additional information for the load operation.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public bool LoadBackstageData(object? context);

  /// <summary>
  /// Loads data from the specified Open XML element (or value) into the current object, updating its state accordingly.
  /// </summary>
  /// <param name="openXmlElement">The Open XML element (or value) to load data from.</param>
  /// <param name="context">An optional context object that can be used to pass additional information for the load operation.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public bool LoadData(object openXmlElement, object? context);

}
