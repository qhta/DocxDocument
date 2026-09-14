namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the SplitButton Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:splitButton.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.MenuRegular</description></item>
/// <item><description>DocumentModel.CustomUI.VisibleButton</description></item>
/// <item><description>DocumentModel.CustomUI.VisibleToggleButton</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.MenuRegular"/> <c>&lt;mso14:menu&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.VisibleButton"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.VisibleToggleButton"/> <c>&lt;mso14:toggleButton&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.SplitButton))]
[DataContract]
[XmlRoot("SplitButton", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(Box))]
[ChildOf(typeof(Group))]
public partial class SplitButton: ModelElement<DXO10CUI.SplitButton>
{
  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.Size))]
  public Size? Size
  {
    get => GetProperty<Size>(ref _Size, GetBackstageObject()?.Size);
    set => SetProperty(ref _Size, value);
  }
  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.GetSize))]
  public String? GetSize
  {
    get => GetProperty(ref _GetSize, GetBackstageObject()?.GetSize);
    set => SetProperty(ref _GetSize, value);
  }
  private String? _GetSize;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso, GetBackstageObject()?.InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageObject()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetProperty(ref _InsertAfterQualifiedId, GetBackstageObject()?.InsertAfterQulifiedId);
    set => SetProperty(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId, GetBackstageObject()?.InsertBeforeQulifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageObject()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageObject()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty<bool>(ref _ShowLabel, GetBackstageObject()?.ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.SplitButton.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetProperty(ref _GetShowLabel, GetBackstageObject()?.GetShowLabel);
    set => SetProperty(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;
}
