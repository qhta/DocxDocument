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
    get => _LayoutTarget ??= GetValueProperty<LayoutTarget>(GetBackstageElement()?.LayoutTarget);
    set => UpdateField(ref _LayoutTarget, value);
  }

  private LayoutTarget? _LayoutTarget;

  /// <summary>
  ///   Left Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.LeftMode))]
  public LayoutMode? LeftMode
  {
    get => _LeftMode ??= GetValueProperty<LayoutMode>(GetBackstageElement()?.LeftMode);
    set => UpdateField(ref _LeftMode, value);
  }

  private LayoutMode? _LeftMode;

  /// <summary>
  ///   Top Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.TopMode))]
  public LayoutMode? TopMode
  {
    get => _TopMode ??= GetValueProperty<LayoutMode>(GetBackstageElement()?.TopMode);
    set => UpdateField(ref _TopMode, value);
  }

  private LayoutMode? _TopMode;

  /// <summary>
  ///   Width Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.WidthMode))]
  public LayoutMode? WidthMode
  {
    get => _WidthMode ??= GetValueProperty<LayoutMode>(GetBackstageElement()?.WidthMode);
    set => UpdateField(ref _WidthMode, value);
  }

  private LayoutMode? _WidthMode;

  /// <summary>
  ///   Height Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.HeightMode))]
  public LayoutMode? HeightMode
  {
    get => _HeightMode ??= GetValueProperty<LayoutMode>(GetBackstageElement()?.HeightMode);
    set => UpdateField(ref _HeightMode, value);
  }

  private LayoutMode? _HeightMode;

  /// <summary>
  ///   Left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Left))]
  public Double? Left
  {
    get => _Left ??= GetValueProperty<Double>(GetBackstageElement()?.Left);
    set => UpdateField(ref _Left, value);
  }

  private Double? _Left;

  /// <summary>
  ///   Top.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Top))]
  public Double? Top
  {
    get => _Top ??= GetValueProperty<Double>(GetBackstageElement()?.Top);
    set => UpdateField(ref _Top, value);
  }

  private Double? _Top;

  /// <summary>
  ///   Width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Width))]
  public Double? Width
  {
    get => _Width ??= GetValueProperty<Double>(GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value);
  }

  private Double? _Width;

  /// <summary>
  ///   Height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Height))]
  public Double? Height
  {
    get => _Height ??= GetValueProperty<Double>(GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value);
  }

  private Double? _Height;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}