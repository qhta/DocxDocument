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
    get => GetValueProperty<LayoutTarget>(ref _LayoutTarget, GetBackstageElement()?.LayoutTarget);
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
    get => GetValueProperty<LayoutMode>(ref _LeftMode, GetBackstageElement()?.LeftMode);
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
    get => GetValueProperty<LayoutMode>(ref _TopMode, GetBackstageElement()?.TopMode);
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
    get => GetValueProperty<LayoutMode>(ref _WidthMode, GetBackstageElement()?.WidthMode);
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
    get => GetValueProperty<LayoutMode>(ref _HeightMode, GetBackstageElement()?.HeightMode);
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
    get => GetValueProperty<Double>(ref _Left, GetBackstageElement()?.Left);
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
    get => GetValueProperty<Double>(ref _Top, GetBackstageElement()?.Top);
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
    get => GetValueProperty<Double>(ref _Width, GetBackstageElement()?.Width);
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
    get => GetValueProperty<Double>(ref _Height, GetBackstageElement()?.Height);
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