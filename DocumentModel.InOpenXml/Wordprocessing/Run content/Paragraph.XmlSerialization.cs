namespace DocumentModel.Wordprocessing;

[ChildOf(typeof(AbstractBody<>))]

[ChildOf(typeof(Comment))]

[ChildOf(typeof(CustomXmlBlock))]

public partial class Paragraph: IXmlSerializableObject
{

  private static readonly Type[] acceptedTypes =
    [typeof(Run), typeof(BookmarkStart), typeof(BookmarkEnd), typeof(CommentRangeStart), typeof(CommentRangeEnd),
      typeof(SimpleField), typeof(SdtRun), typeof(Hyperlink), 
      typeof(DMM.OfficeMath), typeof(DMM.Paragraph)
    ];

  /// <summary>
  /// Determines whether the current instance accepts an XML item of the specified type.
  /// This method can be overridden in derived classes to provide custom logic for accepting or rejecting specific item types.
  /// </summary>
  /// <param name="itemType">The type of the XML item to check.</param>
  /// <returns>True if the item is accepted; otherwise, false.</returns>
  protected override bool AcceptsXmlItem(Type itemType)
  {

    if (acceptedTypes.Contains(itemType))
      return true;
    Debug.WriteLine($"Paragraph {this.ParagraphId} does not accept XML item of type: {itemType.FullName}");
    return false;
  }

}