namespace DocumentModel.Wordprocessing.VBA;

/// <summary>
/// Represents a macro data structure (Mcd) for VBA in a Wordprocessing document.
/// This class provides properties for macro name, display name, menu help text, and encryption-related values, enabling storage and management of supplementary macro information for VBA-enabled documents.
/// </summary>
[OpenXmlType(typeof(DXOW.Mcd))]
[DataContract]
[XmlRoot("Mcd", Namespace = "DocumentModel.Wordprocessing.VBA")]
public class Mcd: ModelElement<DXOW.Mcd>
{
  /// <summary>
  /// The name of the macro associated with this data structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.MacroName))]
  public string? MacroName
  {
    get => GetStringProperty(ref _MacroName, GetBackstageElement()?.MacroName);
    set => UpdateStringField(ref _MacroName, value);
  }

  private string? _MacroName;

  /// <summary>
  /// The display name for the macro or related item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  /// The help text displayed in the menu for this macro.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.MenuHelp))]
  public string? MenuHelp
  {
    get => GetStringProperty(ref _MenuHelp, GetBackstageElement()?.MenuHelp);
    set => UpdateStringField(ref _MenuHelp, value);
  }

  private string? _MenuHelp;

  /// <summary>
  /// The encryption value for the macro, stored as a hexadecimal character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.BEncrypt))]
  public HexChar? BEncrypt
  {
    get => GetValueProperty<HexChar>(ref _BEncrypt, GetBackstageElement()?.BEncrypt);
    set => UpdateField(ref _BEncrypt, value);
  }

  private HexChar? _BEncrypt;

  /// <summary>
  /// The CMG (Code Management Group) value for the macro, stored as a hexadecimal character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.Mcd.Cmg))]
  public HexChar? Cmg
  {
    get => GetValueProperty<HexChar>(ref _Cmg, GetBackstageElement()?.Cmg);
    set => UpdateField(ref _Cmg, value);
  }

  private HexChar? _Cmg;
}