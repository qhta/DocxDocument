namespace DocumentModel.Wordprocessing;

/// <summary>
/// A collection of GroupStyle objects that represent both the built-in and user-defined styles in a document.
/// </summary>
/// <seealso cref="http://learn.microsoft.com/en-us/dotnet/api/microsoft.office.interop.word.styles?view=word-pia"/>
public partial interface IStyles : IModelCollection<IStyle>
{
}
