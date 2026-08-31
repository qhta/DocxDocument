namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies a Quick GroupStyle set to apply to the document.
/// </summary>
/// <remarks>
/// See `https://learn.microsoft.com/en-us/dotnet/api/microsoft.office.interop.word.wdapplyquickstylesets?view=office-pia` for Office interop details.
/// </remarks>
public enum ApplyQuickStyleSets
{
  /// <summary>
  /// Resets the Quick GroupStyle to the style set in use when the document was opened.
  /// </summary>
  SessionStartSet = 1,
  /// <summary>
  /// Resets the Quick GroupStyle to the style set from the template, if any.
  /// </summary>
  TemplateSet = 2
}
