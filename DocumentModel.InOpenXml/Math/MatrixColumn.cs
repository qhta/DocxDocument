namespace DocumentModel.Math;

/// <summary>
///   This element specifies a single column in a matrix.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.MatrixColumnProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.MatrixColumn))]
[DataContract]
[XmlRoot("MatrixColumn", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(MatrixColumns))]
public partial class MatrixColumn: ModelElement<DXM.MatrixColumn>
{
  /// <summary>
  ///   Matrix IColumn Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MatrixColumn.MatrixColumnProperties))]
  public MatrixColumnProperties? MatrixColumnProperties
  {
    get => GetProperty<MatrixColumnProperties>(ref _MatrixColumnProperties, GetBackstageObject()?.MatrixColumnProperties);
    set => SetProperty(ref _MatrixColumnProperties, value);
  }
  private MatrixColumnProperties? _MatrixColumnProperties;
}
