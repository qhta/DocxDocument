namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
///   Represents an inline shape (picture, diagram, etc.) within the text flow.
/// </summary>
/// <remarks>
///   Inline shapes flow with surrounding text like characters, as opposed to
///   floating shapes which can be positioned independently.
/// </remarks>
[OpenXmlType(typeof(DXDW.Inline))]
[DataContract]
[XmlRoot("Inline", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class Inline : ModelElement<DXDW.Inline>
{
  /// <summary>
  /// Distance From Text on Top Edge
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.Inline.DistanceFromTop))]
  public EMU? DistanceFromTop
  {
    get => GetProperty(ref _DistanceFromTop, GetBackstageElement()?.DistanceFromTop);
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
    get => GetProperty(ref _DistanceFromBottom, GetBackstageElement()?.DistanceFromBottom);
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
    get => GetProperty(ref _DistanceFromLeft, GetBackstageElement()?.DistanceFromLeft);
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
    get => GetProperty(ref _DistanceFromRight, GetBackstageElement()?.DistanceFromRight);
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
    get => GetProperty(ref _AnchorId, GetBackstageElement()?.AnchorId);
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
    get => GetProperty(ref _EditId, GetBackstageElement()?.EditId);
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
    get => GetProperty(ref _Extent, GetBackstageElement()?.Extent);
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
    get => GetProperty(ref _EffectExtent, GetBackstageElement()?.EffectExtent);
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
    get => GetProperty(ref _DocProperties, GetBackstageElement()?.DocProperties);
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
    get => GetProperty(ref _NonVisualGraphicFrameDrawingProperties, GetBackstageElement()?.NonVisualGraphicFrameDrawingProperties);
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
    get => GetProperty(ref _Graphic, GetBackstageElement()?.Graphic);
    set => SetProperty(ref _Graphic, value);
  }
  private DMD.Graphic? _Graphic;

}