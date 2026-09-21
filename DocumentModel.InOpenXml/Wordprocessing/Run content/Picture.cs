namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a picture element within a WordprocessingML document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Arc</description></item>
/// <item><description>DocumentModel.Vml.Curve</description></item>
/// <item><description>DocumentModel.Vml.Group</description></item>
/// <item><description>DocumentModel.Vml.ImageFile</description></item>
/// <item><description>DocumentModel.Vml.Line</description></item>
/// <item><description>DocumentModel.Vml.OleObject</description></item>
/// <item><description>DocumentModel.Vml.Oval</description></item>
/// <item><description>DocumentModel.Vml.PolyLine</description></item>
/// <item><description>DocumentModel.Vml.Rectangle</description></item>
/// <item><description>DocumentModel.Vml.RoundRectangle</description></item>
/// <item><description>DocumentModel.Vml.Shape</description></item>
/// <item><description>DocumentModel.Vml.ShapeType</description></item>
/// </list>
/// </remarks>
/// <remarks>The Picture class corresponds to the <c>Picture</c> element in the WordprocessingML schema and is used to
/// define images embedded in a document. This class provides a strongly-typed representation for working with picture
/// content in Open XML word processing documents.</remarks>
[DataContract]
[XmlRoot(ElementName = "picture", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Picture))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public class Picture: ModelElementWithItems<DXW.Picture>
{
  /// <summary>
  /// Identifier for the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("AnchorId")]
  public HexBinary? AnchorId
  {
    get => GetProperty(ref _AnchorId, GetBackstageObject()?.AnchorId);
    set => SetProperty(ref _AnchorId, value);
  }
  private HexBinary? _AnchorId;
}
