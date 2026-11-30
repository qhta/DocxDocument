namespace DocumentModel.Math;
/// <summary>
///   This element specifies a single row of the matrix.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.MatrixRow))]
[DataContract]
[XmlRoot("MatrixRow", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Matrix))]
public partial class MatrixRow : ModelElement<DXM.MatrixRow>, IArgumentCollection, ICollectionItem
{
}
