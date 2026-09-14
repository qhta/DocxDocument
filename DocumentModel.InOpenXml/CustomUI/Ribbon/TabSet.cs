namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the TabSet Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:tabSet.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.Tab</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Tab"/> <c>&lt;mso14:tab&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.TabSet))]
[DataContract]
[XmlRoot("TabSet", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(ContextualTabs))]
public partial class TabSet: ModelElement<DXO10CUI.TabSet>
{
  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TabSet.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TabSet.Visible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.TabSet.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;
}
