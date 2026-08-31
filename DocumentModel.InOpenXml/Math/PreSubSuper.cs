namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties such as ctrlPr that can be stored on the Pre-Sub-Superscript objects Pre. 
/// </summary>
[OpenXmlType(typeof(DXM.PreSubSuper))]
[DataContract]
[XmlRoot("PreSubSuper", Namespace = "DocumentModel.Math")]
public partial class PreSubSuper: ModelElement<DXM.PreSubSuper>, ICommonMathContent
{
  /// <summary>
  ///   Pre-Sub-Superscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.PreSubSuperProperties))]
  public PreSubSuperProperties? PreSubSuperProperties
  {
    get => _PreSubSuperProperties ??= (PreSubSuperProperties?)GetProperty<PreSubSuperProperties?>(GetBackstageElement()?.PreSubSuperProperties);
    set => UpdateField(ref _PreSubSuperProperties, value, nameof(PreSubSuperProperties));
  }

  private PreSubSuperProperties? _PreSubSuperProperties;

  /// <summary>
  ///   Subscript (Pre-Sub-Superscript).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.SubArgument))]
  public SubArgument? SubArgument
  {
    get => _SubArgument ??= (SubArgument?)GetProperty<SubArgument?>(GetBackstageElement()?.SubArgument);
    set => UpdateField(ref _SubArgument, value, nameof(SubArgument));
  }

  private SubArgument? _SubArgument;

  /// <summary>
  ///   Superscript(Pre-Sub-Superscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.SuperArgument))]
  public SuperArgument? SuperArgument
  {
    get => _SuperArgument ??= (SuperArgument?)GetProperty<SuperArgument?>(GetBackstageElement()?.SuperArgument);
    set => UpdateField(ref _SuperArgument, value, nameof(SuperArgument));
  }

  private SuperArgument? _SuperArgument;

  /// <summary>
  ///   Specifies the argument of pre-sb-super function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.Base))]
  public Base? Base
  {
    get => _Base ??= (Base?)GetProperty<Base?>(GetBackstageElement()?.Base);
    set => UpdateField(ref _Base, value, nameof(Base));
  }

  private Base? _Base;
}