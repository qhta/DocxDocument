namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of supplemental fonts for additional language and script support in a font scheme.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.SupplementalFont</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.FontCollectionType))]
[DataContract]
[XmlRoot("SupplementalFonts", Namespace = "DocumentModel.Drawings")]
public partial class SupplementalFonts : ModelElementCollection<SupplementalFont, DXD.FontCollectionType, DXD.SupplementalFont>
{
  /// <summary>
  /// Default constructor for the SupplementalFonts class, initializing a new instance of the SupplementalFonts class.
  /// </summary>
  public SupplementalFonts() : base() { }

  /// <summary>
  /// Initializes a new instance of the SupplementalFonts class with the specified parent element.
  /// </summary>
  /// <param name="parent">The parent ModelElement that owns this SupplementalFonts instance. Cannot be null.</param>
  /// <param name="openXmlCollection">The OpenXml collection of supplemental fonts.</param>
  public SupplementalFonts(ModelElement parent, DXD.FontCollectionType? openXmlCollection) : base(parent, openXmlCollection) { }

  /// <summary>
  /// Resolves the backing OpenXml collection from the parent font collection (MajorFont/MinorFont)
  /// instead of trying to instantiate abstract DXD.FontCollectionType.
  /// </summary>
  public override DXD.FontCollectionType? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    var current = base.GetBackstageObject(false, context);
    if (current != null)
      return current;

    if (Parent is ModelElement parent)
    {
      var parentBackstage = parent.GetBackstageObject(createIfNotExists, context) as DXD.FontCollectionType;
      if (parentBackstage != null)
      {
        base.SetBackstageObject(parentBackstage, context);
        return parentBackstage;
      }
    }

    return null;
  }

}
