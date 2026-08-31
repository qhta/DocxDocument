namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties of a single frame in a WordprocessingML document.
/// This class extends <see cref = "IFramesetItem"/> and provides properties for frame size, name, source file, margins, scrollbar visibility, resize restrictions, and file linking, enabling advanced configuration and management of frames within framesets.
/// </summary>
[OpenXmlType(typeof(DXW.Frame))]
[DataContract]
[XmlRoot("Frame", Namespace = "DocumentModel.Wordprocessing")]
public partial class Frame: ModelElement<DXW.Frame>, IFramesetItem
{
  /// <summary>
  /// Size of the frame, specified as a width or height value depending on the frameset orientation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.FrameSize))]
  public UInt32? FrameSize
  {
    get => _FrameSize ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.FrameSize);
    set => UpdateField(ref _FrameSize, value, nameof(FrameSize));
  }

  private UInt32? _FrameSize;

  /// <summary>
  /// Name of the frame, used for identification and targeting within the frameset.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.FrameName))]
  public string? FrameName
  {
    get => _FrameName ??= (string?)GetProperty<string?>(GetBackstageElement()?.FrameName);
    set => UpdateField(ref _FrameName, value, nameof(FrameName));
  }

  private string? _FrameName;

  /// <summary>
  /// Source file for the frame, specifying the external content to be displayed within the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.SourceFileReference))]
  public SourceReference? SourceFileReference
  {
    get => _SourceFileReference ??= (SourceReference?)GetProperty<SourceReference?>(GetBackstageElement()?.SourceFileReference);
    set => UpdateField(ref _SourceFileReference, value, nameof(SourceFileReference));
  }

  private SourceReference? _SourceFileReference;

  /// <summary>
  /// Left and right margin for the frame, specified in pixels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.MarginWidth))]
  public UInt32? MarginWidth
  {
    get => _MarginWidth ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.MarginWidth);
    set => UpdateField(ref _MarginWidth, value, nameof(MarginWidth));
  }

  private UInt32? _MarginWidth;

  /// <summary>
  /// Top and bottom margin for the frame, specified in pixels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.MarginHeight))]
  public UInt32? MarginHeight
  {
    get => _MarginHeight ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.MarginHeight);
    set => UpdateField(ref _MarginHeight, value, nameof(MarginHeight));
  }

  private UInt32? _MarginHeight;

  /// <summary>
  /// Scrollbar display option for the frame, specifying visibility and behavior of scrollbars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.ScrollbarVisibility))]
  public FrameScrollbarVisibility? ScrollbarVisibility
  {
    get => _ScrollbarVisibility ??= (FrameScrollbarVisibility?)GetProperty<FrameScrollbarVisibility?>(GetBackstageElement()?.ScrollbarVisibility);
    set => UpdateField(ref _ScrollbarVisibility, value, nameof(ScrollbarVisibility));
  }

  private FrameScrollbarVisibility? _ScrollbarVisibility;

  /// <summary>
  /// Indicates whether the frame cannot be resized by the user.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.NoResizeAllowed))]
  public bool? NoResizeAllowed
  {
    get => _NoResizeAllowed ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoResizeAllowed);
    set => UpdateField(ref _NoResizeAllowed, value, nameof(NoResizeAllowed));
  }

  private bool? _NoResizeAllowed;

  /// <summary>
  /// Indicates whether the frame maintains a link to an existing external file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.LinkedToFile))]
  public bool? LinkedToFile
  {
    get => _LinkedToFile ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LinkedToFile);
    set => UpdateField(ref _LinkedToFile, value, nameof(LinkedToFile));
  }

  private bool? _LinkedToFile;
}