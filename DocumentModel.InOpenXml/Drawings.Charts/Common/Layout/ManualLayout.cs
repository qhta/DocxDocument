namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Manual Layout.
/// </summary>
[OpenXmlType(typeof(DXDC.ManualLayout))]
[DataContract]
[XmlRoot("ManualLayout", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Layout))]
public partial class ManualLayout: ModelElement<DXDC.ManualLayout>
{
  /// <summary>
  ///   Layout Target.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.LayoutTarget))]
  public LayoutTarget? LayoutTarget
  {
    get => GetProperty<LayoutTarget>(ref _LayoutTarget, GetBackstageObject()?.LayoutTarget);
    set => SetProperty(ref _LayoutTarget, value);
  }
  private LayoutTarget? _LayoutTarget;

  /// <summary>
  ///   Left Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.LeftMode))]
  public LayoutMode? LeftMode
  {
    get => GetProperty<LayoutMode>(ref _LeftMode, GetBackstageObject()?.LeftMode);
    set => SetProperty(ref _LeftMode, value);
  }
  private LayoutMode? _LeftMode;

  /// <summary>
  ///   Top Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.TopMode))]
  public LayoutMode? TopMode
  {
    get => GetProperty<LayoutMode>(ref _TopMode, GetBackstageObject()?.TopMode);
    set => SetProperty(ref _TopMode, value);
  }
  private LayoutMode? _TopMode;

  /// <summary>
  ///   Width Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.WidthMode))]
  public LayoutMode? WidthMode
  {
    get => GetProperty<LayoutMode>(ref _WidthMode, GetBackstageObject()?.WidthMode);
    set => SetProperty(ref _WidthMode, value);
  }
  private LayoutMode? _WidthMode;

  /// <summary>
  ///   Height Mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.HeightMode))]
  public LayoutMode? HeightMode
  {
    get => GetProperty<LayoutMode>(ref _HeightMode, GetBackstageObject()?.HeightMode);
    set => SetProperty(ref _HeightMode, value);
  }
  private LayoutMode? _HeightMode;

  /// <summary>
  ///   Left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Left))]
  public Double? Left
  {
    get => GetProperty<Double>(ref _Left, GetBackstageObject()?.Left);
    set => SetProperty(ref _Left, value);
  }
  private Double? _Left;

  /// <summary>
  ///   Top.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Top))]
  public Double? Top
  {
    get => GetProperty<Double>(ref _Top, GetBackstageObject()?.Top);
    set => SetProperty(ref _Top, value);
  }
  private Double? _Top;

  /// <summary>
  ///   Width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Width))]
  public Double? Width
  {
    get => GetProperty<Double>(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Double? _Width;

  /// <summary>
  ///   Height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.Height))]
  public Double? Height
  {
    get => GetProperty<Double>(ref _Height, GetBackstageObject()?.Height);
    set => SetProperty(ref _Height, value);
  }
  private Double? _Height;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ManualLayout.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}