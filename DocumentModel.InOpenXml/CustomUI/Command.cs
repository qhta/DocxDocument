namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Command Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:command.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.Command))]
[DataContract]
[XmlRoot("Command", Namespace = "DocumentModel.CustomUI")]
public partial class Command : ModelElement<DXO10CUI.Command>
{
  /// <summary>
  /// Specifies the callback invoked when the command action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.OnAction))]
  public String? OnAction
  {
    get => GetStringProperty(ref _OnAction, GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the command is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.Enabled))]
  public Boolean? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the command is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.GetEnabled))]
  public String? GetEnabled
  {
    get => GetStringProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the identifier of the built-in Office command.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Command.IdMso))]
  public String? IdMso
  {
    get => GetStringProperty(ref _IdMso, GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }
  private String? _IdMso;
}