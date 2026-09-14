namespace DocumentModel.Wordprocessing.VBA;

/// <summary>
/// Represents a macro data structure (Mcd) for VBA in a Wordprocessing document.
/// This class provides properties for macro name, display name, menu help text, and encryption-related values, enabling storage and management of supplementary macro information for VBA-enabled documents.
/// </summary>
[OpenXmlType(typeof(DXOW.Mcd))]
[DataContract]
[XmlRoot("Mcd", Namespace = "DocumentModel.Wordprocessing.VBA")]
[ChildOf(typeof(Mcds))]
public class Mcd: ModelElement<DXOW.Mcd>
{
  /// <summary>
  /// The name of the macro associated with this data structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.MacroName))]
  public string? MacroName
  {
    get => GetProperty(ref _MacroName, GetBackstageObject()?.MacroName);
    set => SetProperty(ref _MacroName, value);
  }
  private string? _MacroName;

  /// <summary>
  /// The display name for the macro or related item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// The help text displayed in the menu for this macro.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.MenuHelp))]
  public string? MenuHelp
  {
    get => GetProperty(ref _MenuHelp, GetBackstageObject()?.MenuHelp);
    set => SetProperty(ref _MenuHelp, value);
  }
  private string? _MenuHelp;

  /// <summary>
  /// The encryption value for the macro, stored as a hexadecimal character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.BEncrypt))]
  public HexChar? BEncrypt
  {
    get => GetProperty<HexChar>(ref _BEncrypt, GetBackstageObject()?.BEncrypt);
    set => SetProperty(ref _BEncrypt, value);
  }
  private HexChar? _BEncrypt;

  /// <summary>
  /// The CMG (Code Management Group) value for the macro, stored as a hexadecimal character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.Cmg))]
  public HexChar? Cmg
  {
    get => GetProperty<HexChar>(ref _Cmg, GetBackstageObject()?.Cmg);
    set => SetProperty(ref _Cmg, value);
  }
  private HexChar? _Cmg;
}