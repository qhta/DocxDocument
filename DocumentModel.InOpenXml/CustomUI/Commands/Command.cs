namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Command Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:command.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.Command))]
[DataContract]
[XmlRoot("Command", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(Commands))]
public partial class Command : ModelElement<DXO10CUI.Command>
{
  /// <summary>
  /// Specifies the callback invoked when the command action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.OnAction))]
  public String? OnAction
  {
    get => GetProperty(ref _OnAction, GetBackstageObject()?.OnAction);
    set => SetProperty(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the command is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the command is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the identifier of the built-in Office command.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;
}