namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a picture, restricting user actions such as grouping, selection, rotation, resizing, cropping, and editing.
/// </summary>
[OpenXmlType(typeof(DXD.PictureLocks))]
[DataContract]
[XmlRoot("PictureLocks", Namespace = "DocumentModel.Drawings")]
public partial class PictureLocks: ModelElement<DXD.PictureLocks>, IExtendableElement
{
  /// <summary>
  ///   Disallows grouping of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetValueProperty<bool>(ref _NoGrouping, GetBackstageElement()?.NoGrouping);
    set => UpdateField(ref _NoGrouping, value);
  }

  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows selection of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetValueProperty<bool>(ref _NoSelection, GetBackstageElement()?.NoSelection);
    set => UpdateField(ref _NoSelection, value);
  }

  private bool? _NoSelection;

  /// <summary>
  ///   Disallows rotation of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetValueProperty<bool>(ref _NoRotation, GetBackstageElement()?.NoRotation);
    set => UpdateField(ref _NoRotation, value);
  }

  private bool? _NoRotation;

  /// <summary>
  ///   Disallows changing the aspect ratio of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetValueProperty<bool>(ref _NoChangeAspect, GetBackstageElement()?.NoChangeAspect);
    set => UpdateField(ref _NoChangeAspect, value);
  }

  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoMove))]
  public bool? NoMove
  {
    get => GetValueProperty<bool>(ref _NoMove, GetBackstageElement()?.NoMove);
    set => UpdateField(ref _NoMove, value);
  }

  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoResize))]
  public bool? NoResize
  {
    get => GetValueProperty<bool>(ref _NoResize, GetBackstageElement()?.NoResize);
    set => UpdateField(ref _NoResize, value);
  }

  private bool? _NoResize;

  /// <summary>
  ///   Disallows editing the points of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoEditPoints))]
  public bool? NoEditPoints
  {
    get => GetValueProperty<bool>(ref _NoEditPoints, GetBackstageElement()?.NoEditPoints);
    set => UpdateField(ref _NoEditPoints, value);
  }

  private bool? _NoEditPoints;

  /// <summary>
  ///   Disallows showing adjustment handles on the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoAdjustHandles))]
  public bool? NoAdjustHandles
  {
    get => GetValueProperty<bool>(ref _NoAdjustHandles, GetBackstageElement()?.NoAdjustHandles);
    set => UpdateField(ref _NoAdjustHandles, value);
  }

  private bool? _NoAdjustHandles;

  /// <summary>
  ///   Disallows changing arrowheads on the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoChangeArrowheads))]
  public bool? NoChangeArrowheads
  {
    get => GetValueProperty<bool>(ref _NoChangeArrowheads, GetBackstageElement()?.NoChangeArrowheads);
    set => UpdateField(ref _NoChangeArrowheads, value);
  }

  private bool? _NoChangeArrowheads;

  /// <summary>
  ///   Disallows changing the picture type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoChangeShapeType))]
  public bool? NoChangeShapeType
  {
    get => GetValueProperty<bool>(ref _NoChangeShapeType, GetBackstageElement()?.NoChangeShapeType);
    set => UpdateField(ref _NoChangeShapeType, value);
  }

  private bool? _NoChangeShapeType;

  /// <summary>
  ///   Disallows cropping the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.NoCrop))]
  public bool? NoCrop
  {
    get => GetValueProperty<bool>(ref _NoCrop, GetBackstageElement()?.NoCrop);
    set => UpdateField(ref _NoCrop, value);
  }

  private bool? _NoCrop;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}