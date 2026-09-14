namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
///   Represents an inline shape (picture, diagram, etc.) within the text flow.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualGraphicFrameDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.EffectExtent</description></item>
/// <item><description>DocumentModel.Drawings.Extent</description></item>
/// <item><description>DocumentModel.Drawings.Graphic</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.DocProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.NonVisualGraphicFrameDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDW.Inline))]
[DataContract]
[XmlRoot("Inline", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMW.Drawing))]
public partial class Inline : ModelElement<DXDW.Inline>
{
  /// <summary>
  /// Distance From Text on Top Edge
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.DistanceFromTop))]
  public EMU? DistanceFromTop
  {
    get => GetProperty(ref _DistanceFromTop, GetBackstageObject()?.DistanceFromTop);
    set => SetProperty(ref _DistanceFromTop, value);
  }
  private EMU? _DistanceFromTop;

  /// <summary>
  /// Distance From Text on Bottom Edge
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.DistanceFromBottom))]
  public EMU? DistanceFromBottom
  {
    get => GetProperty(ref _DistanceFromBottom, GetBackstageObject()?.DistanceFromBottom);
    set => SetProperty(ref _DistanceFromBottom, value);
  }
  private EMU? _DistanceFromBottom;

  /// <summary>
  /// Distance From Text on Left Edge
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.DistanceFromLeft))]
  public EMU? DistanceFromLeft
  {
    get => GetProperty(ref _DistanceFromLeft, GetBackstageObject()?.DistanceFromLeft);
    set => SetProperty(ref _DistanceFromLeft, value);
  }
  private EMU? _DistanceFromLeft;

  /// <summary>
  /// Distance From Text on Right Edge
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.DistanceFromRight))]
  public EMU? DistanceFromRight
  {
    get => GetProperty(ref _DistanceFromRight, GetBackstageObject()?.DistanceFromRight);
    set => SetProperty(ref _DistanceFromRight, value);
  }
  private EMU? _DistanceFromRight;

  /// <summary>
  /// anchorId, this property is only available in Office 2010 and later.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.AnchorId))]
  public HexInt? AnchorId
  {
    get => GetProperty(ref _AnchorId, GetBackstageObject()?.AnchorId);
    set => SetProperty(ref _AnchorId, value);
  }
  private HexInt? _AnchorId;

  /// <summary>
  /// editId, this property is only available in Office 2010 and later.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.EditId))]
  public HexInt? EditId
  {
    get => GetProperty(ref _EditId, GetBackstageObject()?.EditId);
    set => SetProperty(ref _EditId, value);
  }
  private HexInt? _EditId;

  /// <summary>
  /// Drawing Object Size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.Extent))]
  public DMD.Extent? Extent
  {
    get => GetProperty(ref _Extent, GetBackstageObject()?.Extent);
    set => SetProperty(ref _Extent, value);
  }
  private DMD.Extent? _Extent;

  /// <summary>
  /// Inline Wrapping Extent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.EffectExtent))]
  public DMD.EffectExtent? EffectExtent
  {
    get => GetProperty(ref _EffectExtent, GetBackstageObject()?.EffectExtent);
    set => SetProperty(ref _EffectExtent, value);
  }
  private DMD.EffectExtent? _EffectExtent;

  /// <summary>
  /// Drawing Object Non-Visual Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.DocProperties))]
  public DMWD.DocProperties? DocProperties
  {
    get => GetProperty(ref _DocProperties, GetBackstageObject()?.DocProperties);
    set => SetProperty(ref _DocProperties, value);
  }
  private DMWD.DocProperties? _DocProperties;

  /// <summary>
  /// Common DrawingML Non-Visual Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.NonVisualGraphicFrameDrawingProperties))]
  public DMWD.NonVisualGraphicFrameDrawingProperties? NonVisualGraphicFrameDrawingProperties
  {
    get => GetProperty(ref _NonVisualGraphicFrameDrawingProperties, GetBackstageObject()?.NonVisualGraphicFrameDrawingProperties);
    set => SetProperty(ref _NonVisualGraphicFrameDrawingProperties, value);
  }
  private DMWD.NonVisualGraphicFrameDrawingProperties? _NonVisualGraphicFrameDrawingProperties;

  /// <summary>
  /// Graphic.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.Graphic))]
  public DMD.Graphic? Graphic
  {
    get => GetProperty(ref _Graphic, GetBackstageObject()?.Graphic);
    set => SetProperty(ref _Graphic, value);
  }
  private DMD.Graphic? _Graphic;

}
