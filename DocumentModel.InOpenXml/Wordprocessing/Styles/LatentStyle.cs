namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents latent style exception information for a Wordprocessing document.
/// This class provides properties for style name, locking, UI priority, visibility, and primary style settings, enabling advanced management and customization of latent styles.
/// </summary>
[OpenXmlType(typeof(DXW.LatentStyleExceptionInfo))]
[DataContract]
[XmlRoot("LatentStyleExceptionInfo", Namespace = "DocumentModel.Wordprocessing")]
public partial class LatentStyle: ModelElement<DXW.LatentStyleExceptionInfo>
{
  /// <summary>
  /// Primary style name associated with the latent style exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  /// Indicates whether the latent style is locked and cannot be modified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.Locked))]
  public bool? Locked
  {
    get => GetValueProperty<bool>(ref _Locked, GetBackstageElement()?.Locked);
    set => UpdateField(ref _Locked, value);
  }

  private bool? _Locked;

  /// <summary>
  /// Override for the default sorting order in the UI, specifying the priority of the style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.UiPriority))]
  public Int32? UiPriority
  {
    get => GetValueProperty<int>(ref _UiPriority, GetBackstageElement()?.UiPriority);
    set => UpdateField(ref _UiPriority, value);
  }

  private Int32? _UiPriority;

  /// <summary>
  /// Indicates whether the style is semi-hidden, overriding default visibility settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.SemiHidden))]
  public bool? SemiHidden
  {
    get => GetValueProperty<bool>(ref _SemiHidden, GetBackstageElement()?.SemiHidden);
    set => UpdateField(ref _SemiHidden, value);
  }

  private bool? _SemiHidden;

  /// <summary>
  /// Indicates whether the style should be unhidden when used in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.UnhideWhenUsed))]
  public bool? UnhideWhenUsed
  {
    get => GetValueProperty<bool>(ref _UnhideWhenUsed, GetBackstageElement()?.UnhideWhenUsed);
    set => UpdateField(ref _UnhideWhenUsed, value);
  }

  private bool? _UnhideWhenUsed;

  /// <summary>
  /// Indicates whether the style is a primary style in the latent style set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.PrimaryStyle))]
  public bool? PrimaryStyle
  {
    get => GetValueProperty<bool>(ref _PrimaryStyle, GetBackstageElement()?.PrimaryStyle);
    set => UpdateField(ref _PrimaryStyle, value);
  }

  private bool? _PrimaryStyle;
}