namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a frameset definition in a WordprocessingML document.
/// This class extends <see cref = "ElementCollection{IFramesetItem}"/> and provides properties for advisory information, nested frameset size, splitter properties, and layout, enabling advanced configuration and management of frameset structures within documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Frame</description></item>
/// <item><description>DocumentModel.Wordprocessing.Frameset</description></item>
/// <item><description>DocumentModel.Wordprocessing.FramesetSplitbar</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Frameset))]
[DataContract]
[XmlRoot("Frameset", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Frameset))]
[ChildOf(typeof(WebSettings))]
public partial class Frameset : ModelElementCollection<ModelElement, DXW.Frameset, DX.OpenXmlElement>, IFramesetItem
{
  /// <summary>
  /// Advisory information about the frameset, typically used as a title or description.
  /// </summary>
  public String? Title
  {
    get => GetProperty(ref _Title);
    set => SetProperty(ref _Title, value);
  }
  private String? _Title;
  /// <summary>
  /// Size of the nested frameset, specified as a width or height value depending on the frameset orientation.
  /// </summary>
  public UInt32? FrameSize
  {
    get => GetProperty(ref _FrameSize);
    set => SetProperty(ref _FrameSize, value);
  }
  private UInt32? _FrameSize;
  /// <summary>
  /// Properties for the frameset splitter, enabling customization of the splitter appearance and behavior.
  /// </summary>
  public FramesetSplitbar? FramesetSplitbar
  {
    get => GetProperty(ref _FramesetSplitbar);
    set => SetProperty(ref _FramesetSplitbar, value);
  }
  private FramesetSplitbar? _FramesetSplitbar;
  /// <summary>
  /// Layout of the frameset, specifying how frames are arranged within the frameset.
  /// </summary>
  public FrameLayout? FrameLayout
  {
    get => GetProperty(ref _FrameLayout);
    set => SetProperty(ref _FrameLayout, value);
  }
  private FrameLayout? _FrameLayout;
}
