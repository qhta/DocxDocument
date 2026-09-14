namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents latent style exception information for a Wordprocessing document.
/// This class provides properties for style name, locking, UI priority, visibility, and primary style settings, enabling advanced management and customization of latent styles.
/// </summary>
[OpenXmlType(typeof(DXW.LatentStyleExceptionInfo))]
[DataContract]
[XmlRoot("LatentStyleExceptionInfo", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(LatentStyles))]
public partial class LatentStyle: ModelElement<DXW.LatentStyleExceptionInfo>
{
  /// <summary>
  /// Primary style name associated with the latent style exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Indicates whether the latent style is locked and cannot be modified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.Locked))]
  public bool? Locked
  {
    get => GetProperty<bool>(ref _Locked, GetBackstageObject()?.Locked);
    set => SetProperty(ref _Locked, value);
  }
  private bool? _Locked;

  /// <summary>
  /// Override for the default sorting order in the UI, specifying the priority of the style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.UiPriority))]
  public Int32? UiPriority
  {
    get => GetProperty<int>(ref _UiPriority, GetBackstageObject()?.UiPriority);
    set => SetProperty(ref _UiPriority, value);
  }
  private Int32? _UiPriority;

  /// <summary>
  /// Indicates whether the style is semi-hidden, overriding default visibility settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.SemiHidden))]
  public bool? SemiHidden
  {
    get => GetProperty<bool>(ref _SemiHidden, GetBackstageObject()?.SemiHidden);
    set => SetProperty(ref _SemiHidden, value);
  }
  private bool? _SemiHidden;

  /// <summary>
  /// Indicates whether the style should be unhidden when used in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.UnhideWhenUsed))]
  public bool? UnhideWhenUsed
  {
    get => GetProperty<bool>(ref _UnhideWhenUsed, GetBackstageObject()?.UnhideWhenUsed);
    set => SetProperty(ref _UnhideWhenUsed, value);
  }
  private bool? _UnhideWhenUsed;

  /// <summary>
  /// Indicates whether the style is a primary style in the latent style set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LatentStyleExceptionInfo.PrimaryStyle))]
  public bool? PrimaryStyle
  {
    get => GetProperty<bool>(ref _PrimaryStyle, GetBackstageObject()?.PrimaryStyle);
    set => SetProperty(ref _PrimaryStyle, value);
  }
  private bool? _PrimaryStyle;
}