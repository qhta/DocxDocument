namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a picture, restricting user actions such as grouping, selection, rotation, resizing, cropping, and editing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PictureLocks))]
[DataContract]
[XmlRoot("PictureLocks", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualPictureDrawingProperties))]
[ChildOf(typeof(DMD.Pictures.NonVisualPictureDrawingProperties))]
public partial class PictureLocks: ModelElement<DXD.PictureLocks>
{
  /// <summary>
  ///   Disallows grouping of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetProperty(ref _NoGrouping, GetBackstageObject()?.NoGrouping);
    set => SetProperty(ref _NoGrouping, value);
  }
  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows selection of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetProperty(ref _NoSelection, GetBackstageObject()?.NoSelection);
    set => SetProperty(ref _NoSelection, value);
  }
  private bool? _NoSelection;

  /// <summary>
  ///   Disallows rotation of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetProperty(ref _NoRotation, GetBackstageObject()?.NoRotation);
    set => SetProperty(ref _NoRotation, value);
  }
  private bool? _NoRotation;

  /// <summary>
  ///   Disallows changing the aspect ratio of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetProperty(ref _NoChangeAspect, GetBackstageObject()?.NoChangeAspect);
    set => SetProperty(ref _NoChangeAspect, value);
  }
  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoMove))]
  public bool? NoMove
  {
    get => GetProperty(ref _NoMove, GetBackstageObject()?.NoMove);
    set => SetProperty(ref _NoMove, value);
  }
  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoResize))]
  public bool? NoResize
  {
    get => GetProperty(ref _NoResize, GetBackstageObject()?.NoResize);
    set => SetProperty(ref _NoResize, value);
  }
  private bool? _NoResize;

  /// <summary>
  ///   Disallows editing the points of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoEditPoints))]
  public bool? NoEditPoints
  {
    get => GetProperty(ref _NoEditPoints, GetBackstageObject()?.NoEditPoints);
    set => SetProperty(ref _NoEditPoints, value);
  }
  private bool? _NoEditPoints;

  /// <summary>
  ///   Disallows showing adjustment handles on the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoAdjustHandles))]
  public bool? NoAdjustHandles
  {
    get => GetProperty(ref _NoAdjustHandles, GetBackstageObject()?.NoAdjustHandles);
    set => SetProperty(ref _NoAdjustHandles, value);
  }
  private bool? _NoAdjustHandles;

  /// <summary>
  ///   Disallows changing arrowheads on the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoChangeArrowheads))]
  public bool? NoChangeArrowheads
  {
    get => GetProperty(ref _NoChangeArrowheads, GetBackstageObject()?.NoChangeArrowheads);
    set => SetProperty(ref _NoChangeArrowheads, value);
  }
  private bool? _NoChangeArrowheads;

  /// <summary>
  ///   Disallows changing the picture type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoChangeShapeType))]
  public bool? NoChangeShapeType
  {
    get => GetProperty(ref _NoChangeShapeType, GetBackstageObject()?.NoChangeShapeType);
    set => SetProperty(ref _NoChangeShapeType, value);
  }
  private bool? _NoChangeShapeType;

  /// <summary>
  ///   Disallows cropping the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoCrop))]
  public bool? NoCrop
  {
    get => GetProperty(ref _NoCrop, GetBackstageObject()?.NoCrop);
    set => SetProperty(ref _NoCrop, value);
  }
  private bool? _NoCrop;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}

