namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualDrawingShapeProperties Class.
/// </summary>
[OpenXmlType(typeof(DXOD.NonVisualDrawingShapeProperties))]
public abstract partial class NonVisualDrawingShapeProperties<T> : ModelElement<DXOD.NonVisualDrawingShapeProperties>, IExtendableElement where T : DX.OpenXmlElement
{
  /// <summary>
  ///   Text Box
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.NonVisualDrawingShapeProperties.TextBox))]
  public bool? TextBox
  {
    get => GetProperty(ref _TextBox, GetBackstageElement()?.TextBox);
    set => SetProperty(ref _TextBox, value);
  }
  private bool? _TextBox;

  /// <summary>
  ///   Shape Locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.NonVisualDrawingShapeProperties.ShapeLocks))]
  public ShapeLocks? ShapeLocks
  {
    get => GetProperty(ref _ShapeLocks, GetBackstageElement()?.ShapeLocks);
    set => SetProperty(ref _ShapeLocks, value);
  }
  private ShapeLocks? _ShapeLocks;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.NonVisualDrawingShapeProperties.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}