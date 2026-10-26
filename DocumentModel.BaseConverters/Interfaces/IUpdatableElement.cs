using System.Runtime.CompilerServices;

namespace DocumentModel.OpenXml;

/// <summary>
/// Interface for types that can provide an Open XML element for updating purposes.
/// Implementing this interface allows a type to specify how it can be represented as an Open XML element,
/// which can be used for synchronization or updating operations in the context of Open XML document manipulation.
/// </summary>
public interface IUpdatableElement
{
  /// <summary>
  /// Specifies whether the element is updating.
  /// </summary>
  public bool IsUpdating { get; }

  /// <summary>
  /// Specifies whether the element is updated.
  /// </summary>
  public bool IsUpdated { get; }

  /// <summary>
  /// Gets a backstage object that can be used for updating the state of the implementing object.
  /// The returned object may be null if there is no relevant object to provide.
  /// </summary>
  /// <param name="createIfNotExists">Specifies whether to create the backstage object if it does not exist.</param>
  /// <param name="context">The context in which to retrieve the backstage object.</param>
  public object? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "");

  /// <summary>
  /// Sets a backstage object that can be used for updating the state of the implementing object.
  /// </summary>
  /// <param name="element">The object to set as the backstage object. Can be null to clear the current backstage object.</param>
  /// <param name="context">The context in which to set the backstage object.</param>
  public void SetBackstageObject(object? element, [CallerMemberName] string context = "");

  /// <summary>
  /// Updates the backstage object (if exists or can be created)
  /// </summary>
  /// <returns></returns>
  public bool UpdateBackstageObject(object? context = null);

  /// <summary>
  /// Updates the specified backstage object with new data or changes.
  /// </summary>
  /// <param name="updatableObject">The backstage object to update. Cannot be null.</param>
  /// <param name="context">The context in which to perform the update.</param>
  /// <returns>True if the update was successful; otherwise, false.</returns>
  public bool UpdateData(object updatableObject, object? context);
}

/// <summary>
/// Extension methods for IUpdatable interface.
/// </summary>
public static class UpdatableExtensions
{
  /// <summary>
  /// Updates the updatable element with new data or changes.
  /// </summary>
  /// <param name="updatable">The updatable element to update.</param>
  /// <param name="context">The context in which to perform the update.</param>
  public static void UpdateData(this IUpdatableElement updatable, object? context)
  {
    var updatableObject = updatable.GetBackstageObject(true);
    if (updatableObject != null)
      updatable.UpdateData(updatableObject, context);
  }
}
