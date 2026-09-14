namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the set of properties that define the behavior, appearance, and functionality of a structured document tag (SDT) in a WordprocessingML document.
/// This class provides configuration for identity, data binding, appearance, content type, behavior, locking, and specialized controls, enabling advanced management and customization of SDTs at block, inline, row, or cell level.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtContentCheckBox</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtContentDate</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtContentDocPartList</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtContentDocPartObject</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtContentText</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtPlaceholder</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtRepeatedSection</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SdtProperties))]
[DataContract]
[XmlRoot("SdtProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(SdtBlock))]
[ChildOf(typeof(SdtCell))]
[ChildOf(typeof(SdtRow))]
[ChildOf(typeof(SdtRun))]
[ChildOf(typeof(SdtRunRuby))]
public partial class SdtProperties: ModelElement<DXW.SdtProperties>, IStoryContent
{
  /// <summary>
  /// Unique numerical identifier for this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtId))]
  public HexInt? SdtId
  {
    get => GetElement<HexInt?, DXW.SdtId>(ref _SdtId, GetBackstageObject());
    set => SetProperty(ref _SdtId, value);
  }
  private HexInt? _SdtId;

  /// <summary>
  /// Run properties applied to text runs within the structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public RunProperties? RunProperties
  {
    get => GetElement<RunProperties, DXW.RunProperties>(ref _RunProperties, GetBackstageObject());
    set => SetProperty(ref _RunProperties, value);
  }
  private RunProperties? _RunProperties;

  /// <summary>
  /// Friendly name (alias) associated with this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtAlias))]
  public string? SdtAlias
  {
    get => GetElement<string, DXW.SdtAlias>(ref _SdtAlias, GetBackstageObject());
    set => SetProperty(ref _SdtAlias, value);
  }
  private string? _SdtAlias;

  /// <summary>
  /// Locking behavior that controls how the content and the SDT itself can be edited.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Lock))]
  public Locking? Lock
  {
    get => GetElement<Locking?, DXW.Lock>(ref _Lock, GetBackstageObject());
    set => SetProperty(ref _Lock, value);
  }
  private Locking? _Lock;

  /// <summary>
  /// Placeholder configuration that defines the text displayed when the SDT is empty.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtPlaceholder))]
  public SdtPlaceholder? SdtPlaceholder
  {
    get => GetElement<SdtPlaceholder, DXW.SdtPlaceholder>(ref _SdtPlaceholder, GetBackstageObject());
    set => SetProperty(ref _SdtPlaceholder, value);
  }
  private SdtPlaceholder? _SdtPlaceholder;

  /// <summary>
  /// Indicates whether the SDT is currently displaying placeholder text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShowingPlaceholder))]
  public bool? ShowingPlaceholder
  {
    get => GetElement<bool?, DXW.ShowingPlaceholder>(ref _ShowingPlaceholder, GetBackstageObject());
    set => SetProperty(ref _ShowingPlaceholder, value);
  }
  private bool? _ShowingPlaceholder;

  /// <summary>
  /// Data binding configuration that maps this SDT to an XML element in a Custom XML Data part.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DataBinding))]
  public SdtDataBinding? DataBinding
  {
    get => GetElement<SdtDataBinding, DXW.DataBinding>(ref _DataBinding, GetBackstageObject());
    set => SetProperty(ref _DataBinding, value);
  }
  private SdtDataBinding? _DataBinding;

  /// <summary>
  /// Indicates whether this SDT should be automatically removed when its contents are modified.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TemporarySdt))]
  public bool? TemporarySdt
  {
    get => GetElement<bool?, DXW.TemporarySdt>(ref _TemporarySdt, GetBackstageObject());
    set => SetProperty(ref _TemporarySdt, value);
  }
  private bool? _TemporarySdt;

  /// <summary>
  /// Programmatic tag that identifies this SDT for application code.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Tag))]
  public string? Tag
  {
    get => GetElement<string, DXW.Tag>(ref _Tag, GetBackstageObject());
    set => SetProperty(ref _Tag, value);
  }
  private string? _Tag;

  /// <summary>
  /// Color used for visual highlighting or borders of the SDT.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Color))]
  public WordColor? Color
  {
    get => GetElement<WordColor, DXW.Color>(ref _Color, GetBackstageObject());
    set => SetProperty(ref _Color, value);
  }
  private WordColor? _Color;

  /// <summary>
  /// Visual appearance style for this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.Appearance))]
  public SdtAppearance? Appearance
  {
    get => GetElement<SdtAppearance?, DXO13W.Appearance>(ref _Appearance, GetBackstageObject());
    set => SetProperty(ref _Appearance, value);
  }
  private SdtAppearance? _Appearance;

  /// <summary>
  /// Indicates whether this SDT is linked to a web extension (Office Add-in).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.WebExtensionLinked))]
  public bool? WebExtensionLinked
  {
    get => GetElement<bool?, DXO13W.WebExtensionLinked>(ref _WebExtensionLinked, GetBackstageObject());
    set => SetProperty(ref _WebExtensionLinked, value);
  }
  private bool? _WebExtensionLinked;

  /// <summary>
  /// Indicates whether this SDT was created by a web extension (Office Add-in).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.WebExtensionCreated))]
  public bool? WebExtensionCreated
  {
    get => GetElement<bool?, DXO13W.WebExtensionCreated>(ref _WebExtensionCreated, GetBackstageObject());
    set => SetProperty(ref _WebExtensionCreated, value);
  }
  private bool? _WebExtensionCreated;

  /// <summary>
  /// Indicates whether this SDT represents an equation content control.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentEquation))]
  public bool? SdtContentEquation
  {
    get => GetElement<bool?, DXW.SdtContentEquation>(ref _SdtContentEquation, GetBackstageObject());
    set => SetProperty(ref _SdtContentEquation, value);
  }
  private bool? _SdtContentEquation;

  /// <summary>
  /// Indicates whether this SDT represents a picture content control.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Picture))]
  public bool? SdtContentPicture
  {
    get => GetElement<bool?, DXW.Picture>(ref _SdtContentPicture, GetBackstageObject());
    set => SetProperty(ref _SdtContentPicture, value);
  }
  private bool? _SdtContentPicture;

  /// <summary>
  /// Indicates whether this SDT represents a rich text content control.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentRichText))]
  public bool? SdtContentRichText
  {
    get => GetElement<bool?, DXW.SdtContentRichText>(ref _SdtContentRichText, GetBackstageObject());
    set => SetProperty(ref _SdtContentRichText, value);
  }
  private bool? _SdtContentRichText;

  /// <summary>
  /// Indicates whether this SDT represents a citation content control.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentCitation))]
  public bool? SdtContentCitation
  {
    get => GetElement<bool?, DXW.SdtContentCitation>(ref _SdtContentCitation, GetBackstageObject());
    set => SetProperty(ref _SdtContentCitation, value);
  }
  private bool? _SdtContentCitation;

  /// <summary>
  /// Indicates whether this SDT represents a group content control.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentGroup))]
  public bool? SdtContentGroup
  {
    get => GetElement<bool?, DXW.SdtContentGroup>(ref _SdtContentGroup, GetBackstageObject());
    set => SetProperty(ref _SdtContentGroup, value);
  }
  private bool? _SdtContentGroup;

  /// <summary>
  /// Indicates whether this SDT represents a bibliography content control.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentBibliography))]
  public bool? SdtContentBibliography
  {
    get => GetElement<bool?, DXW.SdtContentBibliography>(ref _SdtContentBibliography, GetBackstageObject());
    set => SetProperty(ref _SdtContentBibliography, value);
  }
  private bool? _SdtContentBibliography;

  /// <summary>
  /// Indicates whether the entity picker for this SDT is in an empty state.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.EntityPickerEmpty))]
  public bool? EntityPickerEmpty
  {
    get => GetElement<bool?, DXO10W.EntityPickerEmpty>(ref _EntityPickerEmpty, GetBackstageObject());
    set => SetProperty(ref _EntityPickerEmpty, value);
  }
  private bool? _EntityPickerEmpty;

  /// <summary>
  /// Indicates whether this SDT is an item within a repeating section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.SdtRepeatedSectionItem))]
  public bool? IsRepeatedSectionItem
  {
    get => GetElement<bool?, DXO13W.SdtRepeatedSectionItem>(ref _IsRepeatedSectionItem, GetBackstageObject());
    set => SetProperty(ref _IsRepeatedSectionItem, value);
  }
  private bool? _IsRepeatedSectionItem;

  /// <summary>
  /// Plain text or formatted text content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentText))]
  public SdtContentText? SdtContentText
  {
    get => GetElement<SdtContentText, DXW.SdtContentText>(ref _SdtContentText, GetBackstageObject());
    set => SetProperty(ref _SdtContentText, value);
  }
  private SdtContentText? _SdtContentText;

  /// <summary>
  /// Checkbox content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.SdtContentCheckBox))]
  public SdtContentCheckBox? SdtContentCheckBox
  {
    get => GetElement<SdtContentCheckBox, DXO10W.SdtContentCheckBox>(ref _SdtContentCheckBox, GetBackstageObject());
    set => SetProperty(ref _SdtContentCheckBox, value);
  }
  private SdtContentCheckBox? _SdtContentCheckBox;

  /// <summary>
  /// Combo box content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentComboBox))]
  public SdtContentComboBox? SdtContentComboBox
  {
    get => GetElement<SdtContentComboBox?, DXW.SdtContentComboBox>(ref _SdtContentComboBox, GetBackstageObject());
    set => SetProperty(ref _SdtContentComboBox, value);
  }
  private SdtContentComboBox? _SdtContentComboBox;

  /// <summary>
  /// Date picker content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentDate))]
  public SdtContentDate? SdtContentDate
  {
    get => GetElement<SdtContentDate, DXW.SdtContentDate>(ref _SdtContentDate, GetBackstageObject());
    set => SetProperty(ref _SdtContentDate, value);
  }
  private SdtContentDate? _SdtContentDate;

  /// <summary>
  /// Document part object content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentDocPartObject))]
  public SdtContentDocPartObject? SdtContentDocPartObject
  {
    get => GetElement<SdtContentDocPartObject, DXW.SdtContentDocPartObject>(ref _SdtContentDocPartObject, GetBackstageObject());
    set => SetProperty(ref _SdtContentDocPartObject, value);
  }
  private SdtContentDocPartObject? _SdtContentDocPartObject;

  /// <summary>
  /// Document part list content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentDocPartList))]
  public SdtContentDocPartObject? SdtContentDocPartList
  {
    get => GetElement<SdtContentDocPartObject, DXW.SdtContentDocPartList>(ref _SdtContentDocPartList, GetBackstageObject());
    set => SetProperty(ref _SdtContentDocPartList, value);
  }
  private SdtContentDocPartObject? _SdtContentDocPartList;

  /// <summary>
  /// Drop-down list content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SdtContentDropDownList))]
  public SdtContentDropDownList? SdtContentDropDownList
  {
    get => GetElement<SdtContentDropDownList, DXW.SdtContentDropDownList>(ref _SdtContentDropDownList, GetBackstageObject());
    set => SetProperty(ref _SdtContentDropDownList, value);
  }
  private SdtContentDropDownList? _SdtContentDropDownList;

  /// <summary>
  /// Repeating section content control configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.SdtRepeatedSection))]
  public SdtRepeatedSection? SdtRepeatedSection
  {
    get => GetElement<SdtRepeatedSection, DXO13W.SdtRepeatedSection>(ref _SdtRepeatedSection, GetBackstageObject());
    set => SetProperty(ref _SdtRepeatedSection, value);
  }
  private SdtRepeatedSection? _SdtRepeatedSection;
}
