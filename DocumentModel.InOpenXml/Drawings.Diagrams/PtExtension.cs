namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the PtExtension class.
/// </summary>
[OpenXmlType(typeof(DXD.PtExtension))]
[DataContract]
[XmlRoot("PtExtension", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class PtExtension : Extension<DXD.PtExtension>
{
  /// <summary>
  /// Non Visual Drawing Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetElement<NonVisualDrawingProperties?, DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageElement());
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;
}