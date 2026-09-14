namespace DocumentModel.Math;
/// <summary>
///   This element specifies the properties of the matrix column mn, including the number of columns and the type of justification.
/// </summary>
[OpenXmlType(typeof(DXM.MatrixColumnProperties))]
[DataContract]
[XmlRoot("MatrixColumnProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(MatrixColumn))]
public partial class MatrixColumnProperties : ModelElement<DXM.MatrixColumnProperties>
{
  /// <summary>
  ///   Matrix IColumn Count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MatrixColumnProperties.MatrixColumnCount))]
  public Int32? MatrixColumnCount
  {
    get => GetProperty(ref _MatrixColumnCount, GetBackstageObject()?.MatrixColumnCount);
    set => SetProperty(ref _MatrixColumnCount, value);
  }
  private Int32? _MatrixColumnCount;

  /// <summary>
  ///   Matrix IColumn Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MatrixColumnProperties.MatrixColumnJustification))]
  public HorizontalAlignment? MatrixColumnJustification
  {
    get => GetProperty(ref _MatrixColumnJustification, GetBackstageObject()?.MatrixColumnJustification);
    set => SetProperty(ref _MatrixColumnJustification, value);
  }
  private HorizontalAlignment? _MatrixColumnJustification;
}