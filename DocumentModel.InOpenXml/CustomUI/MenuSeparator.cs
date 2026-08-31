namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the MenuSeparator Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:menuSeparator.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.MenuSeparator))]
[DataContract]
[XmlRoot("MenuSeparator", Namespace = "DocumentModel.CustomUI")]
public partial class MenuSeparator : ModelElement<DXO10CUI.MenuSeparator>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.Id))]
  public String? Id
  {
    get => _Id ??= GetObjectProperty<string>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= GetObjectProperty<string>(GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value, nameof(QualifiedId));
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetObjectProperty<string>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => _InsertAfterMso ??= GetObjectProperty<string>(GetBackstageElement()?.InsertAfterMso);
    set => UpdateField(ref _InsertAfterMso, value, nameof(InsertAfterMso));
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= GetObjectProperty<string>(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateField(ref _InsertBeforeMso, value, nameof(InsertBeforeMso));
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= GetObjectProperty<string>(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateField(ref _InsertAfterQualifiedId, value, nameof(InsertAfterQualifiedId));
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= GetObjectProperty<string>(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateField(ref _InsertBeforeQualifiedId, value, nameof(InsertBeforeQualifiedId));
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies the title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.Title))]
  public String? Title
  {
    get => _Title ??= GetObjectProperty<string>(GetBackstageElement()?.Title);
    set => UpdateField(ref _Title, value, nameof(Title));
  }
  private String? _Title;

  /// <summary>
  /// Specifies the callback that returns title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuSeparator.GetTitle))]
  public String? GetTitle
  {
    get => _GetTitle ??= GetObjectProperty<string>(GetBackstageElement()?.GetTitle);
    set => UpdateField(ref _GetTitle, value, nameof(GetTitle));
  }
  private String? _GetTitle;
}