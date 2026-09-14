namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents latent style information for a Wordprocessing document.
/// This class provides properties for default style locking, UI priority, visibility, primary style settings, and style count, enabling advanced management and customization of latent styles.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.LatentStyle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.LatentStyles))]
[OpenXmlItem(typeof(DXW.LatentStyleExceptionInfo))]
[DataContract]
[XmlRoot("LatentStyles", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Styles))]
public partial class LatentStyles: 
  ModelElementCollection<LatentStyle, DXW.LatentStyles, DXW.LatentStyleExceptionInfo>

{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public LatentStyles() { }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "styles">Model Styles</param>
  /// <param name="openXmlElement">The OpenXml collection of latent styles.</param>
  public LatentStyles(Styles styles, DXW.LatentStyles? openXmlElement) : base(styles, openXmlElement) { }

  /// <summary>
  /// Parent styles element that contains this collection of defined styles. 
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public Styles? Styles => Parent as Styles;

  /// <summary>
  /// Default style locking setting, indicating whether styles are locked by default.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyles.DefaultLockedState))]
  public bool? DefaultLockedState
  {
    get => GetProperty(ref _DefaultLockedState, GetBackstageObject()?.DefaultLockedState);
    set => SetProperty(ref _DefaultLockedState, value);
  }
  private bool? _DefaultLockedState;

  /// <summary>
  /// Default user interface priority setting, specifying the default sorting order for styles in the UI.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyles.DefaultUiPriority))]
  public Int32? DefaultUiPriority
  {
    get => GetProperty(ref _DefaultUiPriority, GetBackstageObject()?.DefaultUiPriority);
    set => SetProperty(ref _DefaultUiPriority, value);
  }
  private Int32? _DefaultUiPriority;

  /// <summary>
  /// Default semi-hidden setting, indicating whether styles are semi-hidden by default.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyles.DefaultSemiHidden))]
  public bool? DefaultSemiHidden
  {
    get => GetProperty(ref _DefaultSemiHidden, GetBackstageObject()?.DefaultSemiHidden);
    set => SetProperty(ref _DefaultSemiHidden, value);
  }
  private bool? _DefaultSemiHidden;

  /// <summary>
  /// Default hidden until used setting, indicating whether styles are hidden until used by default.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyles.DefaultUnhideWhenUsed))]
  public bool? DefaultUnhideWhenUsed
  {
    get => GetProperty(ref _DefaultUnhideWhenUsed, GetBackstageObject()?.DefaultUnhideWhenUsed);
    set => SetProperty(ref _DefaultUnhideWhenUsed, value);
  }
  private bool? _DefaultUnhideWhenUsed;

  /// <summary>
  /// Default primary style setting, indicating whether styles are primary by default.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyles.DefaultPrimaryStyle))]
  public bool? DefaultPrimaryStyle
  {
    get => GetProperty(ref _DefaultPrimaryStyle, GetBackstageObject()?.DefaultPrimaryStyle);
    set => SetProperty(ref _DefaultPrimaryStyle, value);
  }
  private bool? _DefaultPrimaryStyle;
}
