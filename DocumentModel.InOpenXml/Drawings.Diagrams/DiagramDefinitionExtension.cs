namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the DiagramDefinitionExtension Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.NumberDiagramInfoList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.DiagramDefinitionExtension))]
[DataContract]
[XmlRoot("DiagramDefinitionExtension", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramDefinitionExtensionList))]
public partial class DiagramDefinitionExtension : Extension<DXDD.DiagramDefinitionExtension>
{
  /// <summary>
  /// Number Diagram Info List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19DD1.NumberDiagramInfoList))]
  public NumberDiagramInfoList? NumberDiagramInfoList
  {
    get => GetElement(ref _NumberDiagramInfoList, GetBackstageObject(), typeof(DXO19DD1.NumberDiagramInfoList));
    set => SetProperty(ref _NumberDiagramInfoList, value);
  }
  private NumberDiagramInfoList? _NumberDiagramInfoList;

  /// <summary>
  /// Text List GroupStyle Type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DocumentFormat.OpenXml.Office2019.Drawing.Diagram12.TextListStyleType))]
  public ListStyle? TextListStyleType
  {
    get => GetElement(ref _TextListStyleType, GetBackstageObject(), typeof(DocumentFormat.OpenXml.Office2019.Drawing.Diagram12.TextListStyleType));
    set => SetProperty(ref _TextListStyleType, value);
  }
  private ListStyle? _TextListStyleType;
}
