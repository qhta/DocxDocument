namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents an embedded object within a WordprocessingML document, such as an OLE object or other non-native content.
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
/// <item><description>DocumentModel.Wordprocessing.Drawing</description></item>
/// </list>
/// </remarks>
/// <remarks>The EmbeddedObject class provides properties for specifying the original dimensions and anchor
/// identifier of the embedded object. The anchor identifier property is only available in Office 2010 and later
/// versions. This class is typically used when working with documents that include objects embedded from external
/// sources.</remarks>
[DataContract]
[XmlRoot("EmbeddedObject", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.EmbeddedObject))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class EmbeddedObject: ModelElementWithItems<DXW.EmbeddedObject>
{
  /// <summary>
  /// <para>dxaOrig</para>
  /// </summary>
  [DataMember]
  [OpenXmlProperty("DxaOriginal")]
  public String? DxaOriginal
  {
    get => GetProperty(ref _DxaOriginal);
    set => SetProperty(ref _DxaOriginal, value);
  }
  private String? _DxaOriginal;
  /// <summary>
  /// <para>dyaOrig</para>
  /// </summary>
  [DataMember]
  [OpenXmlProperty("DyaOriginal")]
  public String? DyaOriginal
  {
    get => GetProperty(ref _DyaOriginal);
    set => SetProperty(ref _DyaOriginal, value);
  }
  private String? _DyaOriginal;
  /// <summary>
  /// <para>anchorId, this property is only available in Office 2010 and later.</para>
  /// </summary>
  [DataMember]
  [OpenXmlProperty("AnchorId")]
  public HexBinary? AnchorId
  {
    get => GetProperty(ref _AnchorId);
    set => SetProperty(ref _AnchorId, value);
  }
  private HexBinary? _AnchorId;

}
