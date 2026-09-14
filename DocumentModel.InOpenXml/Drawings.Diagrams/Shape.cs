namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Shape.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.AdjustList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.Shape))]
[DataContract]
[XmlRoot("Shape", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class Shape: ModelElement<DXDD.Shape>
{
  /// <summary>
  ///   Rotation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.Rotation))]
  public Double? Rotation
  {
    get => GetProperty<Double>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Double? _Rotation;

  /// <summary>
  ///   Shape Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.Type))]
  public string? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  ///   Relationship to Image Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.Blip))]
  public string? Blip
  {
    get => GetProperty(ref _Blip, GetBackstageObject()?.Blip);
    set => SetProperty(ref _Blip, value);
  }
  private string? _Blip;

  /// <summary>
  ///   Z-Order Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.ZOrderOffset))]
  public Int32? ZOrderOffset
  {
    get => GetProperty<int>(ref _ZOrderOffset, GetBackstageObject()?.ZOrderOffset);
    set => SetProperty(ref _ZOrderOffset, value);
  }
  private Int32? _ZOrderOffset;

  /// <summary>
  ///   Hide Geometry
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.HideGeometry))]
  public bool? HideGeometry
  {
    get => GetProperty<bool>(ref _HideGeometry, GetBackstageObject()?.HideGeometry);
    set => SetProperty(ref _HideGeometry, value);
  }
  private bool? _HideGeometry;

  /// <summary>
  ///   Prevent Text Editing
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.LockedText))]
  public bool? LockedText
  {
    get => GetProperty<bool>(ref _LockedText, GetBackstageObject()?.LockedText);
    set => SetProperty(ref _LockedText, value);
  }
  private bool? _LockedText;

  /// <summary>
  ///   Image Placeholder
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.BlipPlaceholder))]
  public bool? BlipPlaceholder
  {
    get => GetProperty<bool>(ref _BlipPlaceholder, GetBackstageObject()?.BlipPlaceholder);
    set => SetProperty(ref _BlipPlaceholder, value);
  }
  private bool? _BlipPlaceholder;

  /// <summary>
  ///   Shape Adjust List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.AdjustList))]
  public AdjustList? AdjustList
  {
    get => GetProperty<AdjustList>(ref _AdjustList, GetBackstageObject()?.AdjustList);
    set => SetProperty(ref _AdjustList, value);
  }
  private AdjustList? _AdjustList;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Shape.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
