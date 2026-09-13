using DocumentModel.Math;
namespace DocumentModel.Wordprocessing;
/// <summary>
///   Interface for marker elements that can be included in many document elements.
/// </summary>
public interface ICommonContent : IStoryContent, IChildItem<Paragraph>, IChildItem<Table>, IChildItem<TableRow>, IChildItem<TableCell>,
  ISdtBlockContent,
  ISdtRunContent,
  ISdtRowContent,
  IRubyContent,
  ISdtCellContent,
  ICommentContent,
  IBidirectionalContent,
  IMathArgumentContent,
  IChildItem<OfficeMath>,
  IMathParagraphContent
{
}