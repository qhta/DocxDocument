namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties of a single frame in a WordprocessingML document.
/// This class extends <see cref = "IFramesetItem"/> and provides properties for frame size, name, source file, margins, scrollbar visibility, resize restrictions, and file linking, enabling advanced configuration and management of frames within framesets.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.SourceFileReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Frame))]
[DataContract]
[XmlRoot("Frame", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Frameset))]
public partial class Frame: ModelElement<DXW.Frame>, IFramesetItem
{
  /// <summary>
  /// Size of the frame, specified as a width or height value depending on the frameset orientation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.FrameSize))]
  public UInt32? FrameSize
  {
    get => GetProperty<uint>(ref _FrameSize, GetBackstageObject()?.FrameSize);
    set => SetProperty(ref _FrameSize, value);
  }
  private UInt32? _FrameSize;

  /// <summary>
  /// Name of the frame, used for identification and targeting within the frameset.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.FrameName))]
  public string? FrameName
  {
    get => GetProperty(ref _FrameName, GetBackstageObject()?.FrameName);
    set => SetProperty(ref _FrameName, value);
  }
  private string? _FrameName;

  /// <summary>
  /// Source file for the frame, specifying the external content to be displayed within the frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.SourceFileReference))]
  public SourceReference? SourceFileReference
  {
    get => GetProperty<SourceReference>(ref _SourceFileReference, GetBackstageObject()?.SourceFileReference);
    set => SetProperty(ref _SourceFileReference, value);
  }
  private SourceReference? _SourceFileReference;

  /// <summary>
  /// Left and right margin for the frame, specified in pixels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.MarginWidth))]
  public UInt32? MarginWidth
  {
    get => GetProperty<uint>(ref _MarginWidth, GetBackstageObject()?.MarginWidth);
    set => SetProperty(ref _MarginWidth, value);
  }
  private UInt32? _MarginWidth;

  /// <summary>
  /// Top and bottom margin for the frame, specified in pixels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.MarginHeight))]
  public UInt32? MarginHeight
  {
    get => GetProperty<uint>(ref _MarginHeight, GetBackstageObject()?.MarginHeight);
    set => SetProperty(ref _MarginHeight, value);
  }
  private UInt32? _MarginHeight;

  /// <summary>
  /// Scrollbar display option for the frame, specifying visibility and behavior of scrollbars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.ScrollbarVisibility))]
  public FrameScrollbarVisibility? ScrollbarVisibility
  {
    get => GetProperty<FrameScrollbarVisibility>(ref _ScrollbarVisibility, GetBackstageObject()?.ScrollbarVisibility);
    set => SetProperty(ref _ScrollbarVisibility, value);
  }
  private FrameScrollbarVisibility? _ScrollbarVisibility;

  /// <summary>
  /// Indicates whether the frame cannot be resized by the user.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.NoResizeAllowed))]
  public bool? NoResizeAllowed
  {
    get => GetProperty<bool>(ref _NoResizeAllowed, GetBackstageObject()?.NoResizeAllowed);
    set => SetProperty(ref _NoResizeAllowed, value);
  }
  private bool? _NoResizeAllowed;

  /// <summary>
  /// Indicates whether the frame maintains a link to an existing external file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Frame.LinkedToFile))]
  public bool? LinkedToFile
  {
    get => GetProperty<bool>(ref _LinkedToFile, GetBackstageObject()?.LinkedToFile);
    set => SetProperty(ref _LinkedToFile, value);
  }
  private bool? _LinkedToFile;
}
