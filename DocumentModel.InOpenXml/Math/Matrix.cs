namespace DocumentModel.Math;
/// <summary>
///   This element specifies the Matrix object, consisting of one or more elements laid out in one or more rows and one or more columns. 
///   It is important to note that matrices do not have built in delimiters. 
///   Like other math elements, matrices are contained in a delimiter object (Â§22.1.2.24) when delimiters are desired. 
///   Empty arguments (see Â§22.1.2.32) can be used to create gaps in matrices. 
///   The plcHide tag (Â§22.1.2.83) can be used to indicate whether the empty arguments should be visible in the matrix 
///   (see the plcHide documentation for more information). 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.MatrixProperties</description></item>
/// <item><description>DocumentModel.Math.MatrixRow</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Matrix))]
[DataContract]
[XmlRoot("Matrix", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Argument))]
[ChildOf(typeof(Degree))]
[ChildOf(typeof(Denominator))]
[ChildOf(typeof(FunctionName))]
[ChildOf(typeof(Limit))]
[ChildOf(typeof(Numerator))]
[ChildOf(typeof(OfficeMath))]
[ChildOf(typeof(SubArgument))]
[ChildOf(typeof(SuperArgument))]
[ChildOf(typeof(DMW.BidirectionalEmbedding))]
[ChildOf(typeof(DMW.BidirectionalOverride))]
[ChildOf(typeof(DMW.Hyperlink))]
[ChildOf(typeof(DMW.HyperlinkRuby))]
[ChildOf(typeof(DMW.Paragraph))]
[ChildOf(typeof(DMW.RubyBase))]
[ChildOf(typeof(DMW.RunTrackChangeType))]
[ChildOf(typeof(DMW.SimpleField))]
[ChildOf(typeof(DMW.SimpleFieldRuby))]
public partial class Matrix : ModelElementCollection<MatrixRow, DXM.Matrix, DXM.MatrixRow>, IArgumentCollection, ICommonMathContent
{
 /// <summary>
 ///   Matrix Properties.
 /// </summary>
 public MatrixProperties? MatrixProperties { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
