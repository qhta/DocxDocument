namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents extended latent style exception information for a Wordprocessing document.
/// This class provides properties for the primary style name and alternate style names, enabling advanced management and customization of latent styles. Implements property change notification Interop.
/// </summary>
[ChildOf(typeof(LatentStyles))]
public partial class LatentStyle
{
  /// <summary>
  /// Primary style name associated with the latent style exception.
  /// </summary>
  [OpenXmlNotMapped]
  public string? StyleName
  {
    get => GetProperty(ref _StyleName);
    set => SetProperty(ref _StyleName, value);
  }
  private string? _StyleName;

  /// <summary>
  /// Alternate style names associated with the latent style exception.
  /// </summary>
  [OpenXmlNotMapped]
  public List<String>? Aliases { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
