namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the PtExtension class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.NonVisualDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PtExtension))]
[DataContract]
[XmlRoot("PtExtension", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(PtExtensionList))]
public partial class PtExtension : Extension<DXD.PtExtension>
{
  /// <summary>
  /// Non Visual Drawing Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetElement(ref _NonVisualDrawingProperties, GetBackstageObject(), typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties));
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;
}
