namespace DocumentModel.Wordprocessing;

/// <summary>
///   Represents the properties for a frame in a WordprocessingML document.
///   This class provides properties for drop caps, frame size, padding, text wrapping, positioning, alignment, height rules, and anchor locking, enabling advanced configuration and management of frames within document content.
/// </summary>
[OpenXmlType(typeof(DXW.FrameProperties))]
[DataContract]
[XmlRoot("FrameProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(ParagraphProperties))]
[ChildOf(typeof(PreviousParagraphProperties))]
public partial class FrameProperties: ModelElement<DXW.FrameProperties> //, IFrameProperties
{
  /// <summary>
  ///   Drop cap frame location, specifying the position of the drop cap within the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.DropCap))]
  public DropCapLocation? DropCap
  {
    get => GetProperty<DropCapLocation>(ref _dropCap, GetBackstageObject()?.DropCap);
    set => SetProperty(ref _dropCap, value);
  }
  private DropCapLocation? _dropCap;

  /// <summary>
  ///   Drop cap vertical height, specified in lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.Lines))]
  public Int32? DropCapLines
  {
    get => GetProperty<int>(ref _dropCapLines, GetBackstageObject()?.Lines);
    set => SetProperty(ref _dropCapLines, value);
  }
  private Int32? _dropCapLines;

  /// <summary>
  ///   Width of the frame, specified as a string value (e.g., in points or percent).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.Width))]
  public Twips? Width
  {
    get => GetProperty<Twips>(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Twips? _Width;

  /// <summary>
  ///   Height of the frame, specified as an unsigned integer value.
  /// </summary>
  [DataMember]
  [OpenXmlUpdateData(nameof(UpdateOpenXmlHeight))]
  [OpenXmlLoadData(nameof(LoadOpenXmlHeight))]
  public HeightMeasure? Height
  {
    get => _Height;
    set => SetProperty(ref _Height, value);
  }
  private HeightMeasure? _Height;

  /// <summary>
  /// Updates the height and height type properties of the specified OpenXml element if it is a FrameProperties element.
  /// </summary>
  /// <remarks>If the Height property is set, the method assigns the corresponding height value and height type
  /// to the FrameProperties element. If Height is not set, the height type defaults to Auto.</remarks>
  /// <param name = "element">The OpenXml element to update. Must be of type FrameProperties for height settings to be applied.</param>
  public void UpdateOpenXmlHeight(DX.OpenXmlElement element)
  {
    if (element is DXW.FrameProperties frameProperties && Height != null)
      (frameProperties.Height, frameProperties.HeightType) = Height.ToOpenXml();
  }

  /// <summary>
  /// Loads the height properties from the specified OpenXML element and updates the Height measure accordingly.
  /// </summary>
  /// <remarks>If the height is specified, it is converted to a HeightMeasure object using the appropriate
  /// height type. If no height is specified, the Height property is set to null.</remarks>
  /// <param name = "element">The OpenXML element containing frame properties, which may include height information.</param>
  public void LoadOpenXmlHeight(DX.OpenXmlElement element)
  {
    if (element is DXW.FrameProperties frameProperties && frameProperties.Height != null)
      Height = HeightMeasure.FromOpenXml(frameProperties.Height, frameProperties.HeightType);
  }

  /// <summary>
  ///   Vertical padding for the frame, specifying space above and below the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.VerticalSpace))]
  public Twips? VerticalSpace
  {
    get => GetProperty<Twips>(ref _VerticalSpace, GetBackstageObject()?.VerticalSpace);
    set => SetProperty(ref _VerticalSpace, value);
  }
  private Twips? _VerticalSpace;

  /// <summary>
  ///   Horizontal padding for the frame, specifying space to the left and right of the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.HorizontalSpace))]
  public Twips? HorizontalSpace
  {
    get => GetProperty<Twips>(ref _HorizontalSpace, GetBackstageObject()?.HorizontalSpace);
    set => SetProperty(ref _HorizontalSpace, value);
  }
  private Twips? _HorizontalSpace;

  /// <summary>
  ///   Text wrapping option around the frame, specifying how text flows around the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.Wrap))]
  public DMW.TextWrapping? Wrap
  {
    get => GetProperty<TextWrapping>(ref _Wrap, GetBackstageObject()?.Wrap);
    set => SetProperty(ref _Wrap, value);
  }
  private DMW.TextWrapping? _Wrap;

  /// <summary>
  ///   Horizontal positioning base for the frame, specifying the reference point for horizontal alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.HorizontalPosition))]
  public HorizontalAnchor? HorizontalPosition
  {
    get => GetProperty<HorizontalAnchor>(ref _HorizontalPosition, GetBackstageObject()?.HorizontalPosition);
    set => SetProperty(ref _HorizontalPosition, value);
  }
  private HorizontalAnchor? _HorizontalPosition;

  /// <summary>
  ///   Vertical positioning base for the frame, specifying the reference point for vertical alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.VerticalPosition))]
  public VerticalAnchor? VerticalPosition
  {
    get => GetProperty<VerticalAnchor>(ref _VerticalPosition, GetBackstageObject()?.VerticalPosition);
    set => SetProperty(ref _VerticalPosition, value);
  }
  private VerticalAnchor? _VerticalPosition;

  /// <summary>
  ///   Absolute horizontal position of the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.X))]
  public Twips? X
  {
    get => GetProperty<Twips>(ref _X, GetBackstageObject()?.X);
    set => SetProperty(ref _X, value);
  }
  private Twips? _X;

  /// <summary>
  ///   Relative horizontal position of the frame, specifying alignment relative to the horizontal anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.XAlign))]
  public HorizontalAlignment? XAlign
  {
    get => GetProperty<HorizontalAlignment>(ref _XAlign, GetBackstageObject()?.XAlign);
    set => SetProperty(ref _XAlign, value);
  }
  private HorizontalAlignment? _XAlign;

  /// <summary>
  ///   Absolute vertical position of the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.Y))]
  public Twips? Y
  {
    get => GetProperty<Twips>(ref _Y, GetBackstageObject()?.Y);
    set => SetProperty(ref _Y, value);
  }
  private Twips? _Y;

  /// <summary>
  ///   Relative vertical position of the frame, specifying alignment relative to the vertical anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.YAlign))]
  public VerticalAlignment? YAlign
  {
    get => GetProperty<VerticalAlignment>(ref _YAlign, GetBackstageObject()?.YAlign);
    set => SetProperty(ref _YAlign, value);
  }
  private VerticalAlignment? _YAlign;

  /// <summary>
  ///   Indicates whether the frame anchor is locked to the paragraph, preventing movement.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FrameProperties.AnchorLock))]
  public bool? AnchorLock
  {
    get => GetProperty<bool>(ref _AnchorLock, GetBackstageObject()?.AnchorLock);
    set => SetProperty(ref _AnchorLock, value);
  }
  private bool? _AnchorLock;
}