namespace DocumentModel.Math;
/// <summary>
///   This element specifies the collection of columns of the matrix .
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.MatrixColumn</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.MatrixColumns))]
[DataContract]
[XmlRoot("MatrixColumns", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(MatrixProperties))]
public partial class MatrixColumns : ModelElementCollection<MatrixColumn, DXM.MatrixColumns, DXM.MatrixColumn>
{
}
