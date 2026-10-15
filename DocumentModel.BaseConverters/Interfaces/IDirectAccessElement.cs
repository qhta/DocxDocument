using System.Runtime.CompilerServices;

namespace DocumentModel;

/// <summary>
/// Interface for elements that support direct access to their underlying OpenXml representation, allowing for efficient manipulation and retrieval of OpenXml data without the need for full model element instantiation.
/// </summary>
public interface IDirectAccessElement
{
  /// <summary>
  /// Gets a value indicating whether the element has direct access to its underlying OpenXml representation.
  /// </summary>
  public bool HasDirectAccess { [DebuggerStepThrough] get; }

  /// <summary>
  /// Gets a backstage object that can be used for updating the state of the implementing object.
  /// The returned object may be null if there is no relevant object to provide.
  /// </summary>
  /// <param name="context">The context in which to retrieve the backstage object.</param>
  public object? GetBackstageObject([CallerMemberName] string context = "");

  /// <summary>
  /// Sets a backstage object that can be used for updating the state of the implementing object.
  /// </summary>
  /// <param name="element">The object to set as the backstage object. Can be null to clear the current backstage object.</param>
  /// <param name="context">The context in which to set the backstage object.</param>
  public void SetBackstageObject(object? element, [CallerMemberName] string context = "");

  /// <summary>
  /// Gets the target model item type corresponding to the specified OpenXml element, allowing for dynamic mapping between OpenXml elements and their associated model types.
  /// </summary>
  /// <param name="openXmlElement">The OpenXml element for which to get the corresponding model item type.</param>
  /// <returns>The target model item type corresponding to the specified OpenXml element.</returns>
  public Type? GetTargetModelItemType(DX.OpenXmlElement openXmlElement);
}
