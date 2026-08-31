namespace DocumentModel.Math;

/// <summary>
///   Sub-Superscript Function.
/// </summary>
[OpenXmlType(typeof(DXM.SubSuperscript))]
[DataContract]
[XmlRoot("SubSuperscript", Namespace = "DocumentModel.Math")]
public partial class SubSuperscript: ModelElement<DXM.SubSuperscript>, ICommonMathContent
{
  /// <summary>
  ///   Sub-Superscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.SubSuperscriptProperties))]
  public SubSuperscriptProperties? SubSuperscriptProperties
  {
    get => _SubSuperscriptProperties ??=
      GetObjectProperty<SubSuperscriptProperties>(GetBackstageElement()?.SubSuperscriptProperties);
    set => UpdateField(ref _SubSuperscriptProperties, value, nameof(SubSuperscriptProperties));
  }

  private SubSuperscriptProperties? _SubSuperscriptProperties;

  /// <summary>
  ///   Specifies the argument of sub-superscript function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.Base))]
  public Base? Base
  {
    get => _Base ??= GetObjectProperty<Base>(GetBackstageElement()?.Base);
    set => UpdateField(ref _Base, value, nameof(Base));
  }

  private Base? _Base;

  /// <summary>
  ///   Subscript (Sub-Superscript).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.SubArgument))]
  public SubArgument? SubArgument
  {
    get => _SubArgument ??= GetObjectProperty<SubArgument>(GetBackstageElement()?.SubArgument);
    set => UpdateField(ref _SubArgument, value, nameof(SubArgument));
  }

  private SubArgument? _SubArgument;

  /// <summary>
  ///   Superscript (Sub-Superscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.SuperArgument))]
  public SuperArgument? SuperArgument
  {
    get => _SuperArgument ??= GetObjectProperty<SuperArgument>(GetBackstageElement()?.SuperArgument);
    set => UpdateField(ref _SuperArgument, value, nameof(SuperArgument));
  }

  private SuperArgument? _SuperArgument;
}