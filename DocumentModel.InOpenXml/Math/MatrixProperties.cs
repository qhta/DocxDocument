namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties of the matrix m, including the justification of the matrix and the layout of elements within the matrix.
/// </summary>
[OpenXmlType(typeof(DXM.MatrixProperties))]
[DataContract]
[XmlRoot("MatrixProperties", Namespace = "DocumentModel.Math")]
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
 public VertAlignmentType? BaseJustification { get => _BaseJustification; set => UpdateField(ref _BaseJustification, value); }
 private VertAlignmentType? _BaseJustification;

 /// <summary>
 ///   Hide Placeholders (Matrix).
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.HidePlaceholder))]
 public bool? HidePlaceholder { get => _HidePlaceholder; set => UpdateField(ref _HidePlaceholder, value); }
 private bool? _HidePlaceholder;

 /// <summary>
 ///   Row Spacing.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.RowSpacing))]
 public RowSpacing? RowSpacing { get => _RowSpacing; set => UpdateField(ref _RowSpacing, value); }
 private RowSpacing? _RowSpacing;

 /// <summary>
 ///   Matrix IColumn Gap Rule.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ColumnGapRule))]
 public Int64? ColumnGapRule { get => _ColumnGapRule; set => UpdateField(ref _ColumnGapRule, value); }
 private Int64? _ColumnGapRule;

 /// <summary>
 ///   Matrix IColumn Spacing.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ColumnSpacing))]
 public UInt32? ColumnSpacing { get => _ColumnSpacing; set => UpdateField(ref _ColumnSpacing, value); }
 private UInt32? _ColumnSpacing;

 /// <summary>
 ///   Matrix IColumn Gap.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ColumnGap))]
 public UInt16? ColumnGap { get => _ColumnGap; set => UpdateField(ref _ColumnGap, value); }
 private UInt16? _ColumnGap;

 /// <summary>
 ///   Matrix IColumns.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.MatrixColumns))]
 public MatrixColumns? MatrixColumns { get => _MatrixColumns; set => UpdateField(ref _MatrixColumns, value); }
 private MatrixColumns? _MatrixColumns;

 /// <summary>
 ///   Specifies formatting of matrix object argument.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.MatrixProperties.ControlProperties))]
 public ControlProperties? ControlProperties { get => _ControlProperties; set => UpdateField(ref _ControlProperties, value); }
 private ControlProperties? _ControlProperties;
}