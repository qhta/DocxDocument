namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the MenuSeparatorNoTitle Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:menuSeparator.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.MenuSeparatorNoTitle))]
[DataContract]
[XmlRoot("MenuSeparatorNoTitle", Namespace = "DocumentModel.CustomUI")]
public partial class MenuSeparatorNoTitle: ModelElement<DXO10CUI.MenuSeparatorNoTitle>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.Id))]
  public String? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.QualifiedId))]
  public String? QualifiedId
  {
    get => GetStringProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.Tag))]
  public String? Tag
  {
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetStringProperty(ref _InsertAfterMso, GetBackstageElement()?.InsertAfterMso);
    set => UpdateField(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetStringProperty(ref _InsertBeforeMso, GetBackstageElement()?.InsertBeforeMso);
    set => UpdateField(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetStringProperty(ref _InsertAfterQualifiedId, GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateField(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparatorNoTitle.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetStringProperty(ref _InsertBeforeQualifiedId, GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateField(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;
}