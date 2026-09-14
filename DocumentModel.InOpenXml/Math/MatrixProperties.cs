namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties of the matrix m, including the justification of the matrix and the layout of elements within the matrix.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// <item><description>DocumentModel.Math.MatrixColumns</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.MatrixProperties))]
[DataContract]
[XmlRoot("MatrixProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Matrix))]
public partial class MatrixProperties : ModelElement<DXM.MatrixProperties>
{
 /// <summary>
 ///   Specifies the justification of the matrix. 
 ///   Text outside of the matrix can be aligned with the bottom, top, or center of a matrix object. 
 ///   If this element is omitted, the matrix assumes center justification. 
 ///   In other words, whether the element is absent or present without the val attribute, the default of the val attribute is center.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.BaseJustification))]
 public VertAlignmentType? BaseJustification
 {
   get => GetProperty(ref _BaseJustification, GetBackstageObject()?.BaseJustification);
   set => SetProperty(ref _BaseJustification, value);
 }
 private VertAlignmentType? _BaseJustification;

 /// <summary>
 ///   Hide Placeholders (Matrix).
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.HidePlaceholder))]
 public bool? HidePlaceholder
 {
   get => GetProperty(ref _HidePlaceholder, GetBackstageObject()?.HidePlaceholder);
   set => SetProperty(ref _HidePlaceholder, value);
 }
 private bool? _HidePlaceholder;

 /// <summary>
 ///   Row Spacing.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.RowSpacing))]
 public RowSpacing? RowSpacing
 {
   get => GetProperty(ref _RowSpacing, GetBackstageObject()?.RowSpacing);
   set => SetProperty(ref _RowSpacing, value);
 }
 private RowSpacing? _RowSpacing;

 /// <summary>
 ///   Matrix IColumn Gap Rule.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ColumnGapRule))]
 public Int64? ColumnGapRule
 {
   get => GetProperty(ref _ColumnGapRule, GetBackstageObject()?.ColumnGapRule);
   set => SetProperty(ref _ColumnGapRule, value);
 }
 private Int64? _ColumnGapRule;

 /// <summary>
 ///   Matrix IColumn Spacing.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ColumnSpacing))]
 public UInt32? ColumnSpacing
 {
   get => GetProperty(ref _ColumnSpacing, GetBackstageObject()?.ColumnSpacing);
   set => SetProperty(ref _ColumnSpacing, value);
 }
 private UInt32? _ColumnSpacing;

 /// <summary>
 ///   Matrix IColumn Gap.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ColumnGap))]
 public UInt16? ColumnGap
 {
   get => GetProperty(ref _ColumnGap, GetBackstageObject()?.ColumnGap);
   set => SetProperty(ref _ColumnGap, value);
 }
 private UInt16? _ColumnGap;

 /// <summary>
 ///   Matrix IColumns.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.MatrixColumns))]
 public MatrixColumns? MatrixColumns
 {
   get => GetProperty(ref _MatrixColumns, GetBackstageObject()?.MatrixColumns);
   set => SetProperty(ref _MatrixColumns, value);
 }
 private MatrixColumns? _MatrixColumns;

 /// <summary>
 ///   Specifies formatting of matrix object argument.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ControlProperties))]
 public ControlProperties? ControlProperties
 {
   get => GetProperty(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
   set => SetProperty(ref _ControlProperties, value);
 }
 private ControlProperties? _ControlProperties;
}
