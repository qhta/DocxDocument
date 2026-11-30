namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a tracked move revision for math control elements in a WordprocessingML document.
/// This class provides properties for author, date, and annotation identifier, enabling tracking and management of mathematical content moves within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DeletedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.InsertedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.MathControlMoveType))]
[DataContract]
[XmlRoot("MathControlMoveType", Namespace = "DocumentModel.Wordprocessing")]
public partial class MathControlMoveType : IdentifiedChange<DXW.MathControlMoveType>
{
}
