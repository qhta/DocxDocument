namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Manual Layout.
/// </summary>
[OpenXmlType(typeof(DXDC.ManualLayout))]
[DataContract]
[XmlRoot("ManualLayout", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ManualLayout: ModelElement<DXDC.ManualLayout>
{
  /// <summary>
  ///   Layout Target.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.LayoutTarget))]
  public LayoutTarget? LayoutTarget
  {
    get => _LayoutTarget ??= GetObjectProperty<LayoutTarget>(GetBackstageElement()?.LayoutTarget);
    set => UpdateField(ref _LayoutTarget, value, nameof(LayoutTarget));
  }

  private LayoutTarget? _LayoutTarget;

  /// <summary>
  ///   Left Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.LeftMode))]
  public LayoutMode? LeftMode
  {
    get => _LeftMode ??= GetObjectProperty<LayoutMode>(GetBackstageElement()?.LeftMode);
    set => UpdateField(ref _LeftMode, value, nameof(LeftMode));
  }

  private LayoutMode? _LeftMode;

  /// <summary>
  ///   Top Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.TopMode))]
  public LayoutMode? TopMode
  {
    get => _TopMode ??= GetObjectProperty<LayoutMode>(GetBackstageElement()?.TopMode);
    set => UpdateField(ref _TopMode, value, nameof(TopMode));
  }

  private LayoutMode? _TopMode;

  /// <summary>
  ///   Width Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.WidthMode))]
  public LayoutMode? WidthMode
  {
    get => _WidthMode ??= GetObjectProperty<LayoutMode>(GetBackstageElement()?.WidthMode);
    set => UpdateField(ref _WidthMode, value, nameof(WidthMode));
  }

  private LayoutMode? _WidthMode;

  /// <summary>
  ///   Height Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.HeightMode))]
  public LayoutMode? HeightMode
  {
    get => _HeightMode ??= GetObjectProperty<LayoutMode>(GetBackstageElement()?.HeightMode);
    set => UpdateField(ref _HeightMode, value, nameof(HeightMode));
  }

  private LayoutMode? _HeightMode;

  /// <summary>
  ///   Left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Left))]
  public Double? Left
  {
    get => _Left ??= GetObjectProperty<Double>(GetBackstageElement()?.Left);
    set => UpdateField(ref _Left, value, nameof(Left));
  }

  private Double? _Left;

  /// <summary>
  ///   Top.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Top))]
  public Double? Top
  {
    get => _Top ??= GetObjectProperty<Double>(GetBackstageElement()?.Top);
    set => UpdateField(ref _Top, value, nameof(Top));
  }

  private Double? _Top;

  /// <summary>
  ///   Width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Width))]
  public Double? Width
  {
    get => _Width ??= GetObjectProperty<Double>(GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value, nameof(Width));
  }

  private Double? _Width;

  /// <summary>
  ///   Height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Height))]
  public Double? Height
  {
    get => _Height ??= GetObjectProperty<Double>(GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value, nameof(Height));
  }

  private Double? _Height;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= GetObjectProperty<IExtensionList>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}