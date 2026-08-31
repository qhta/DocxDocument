namespace DocumentModel.Math;

/// <summary>
///   This element specifies the radical object, consisting of a radical, a base e and an optional degree deg.
/// </summary>
[OpenXmlType(typeof(DXM.Radical))]
[DataContract]
[XmlRoot("Radical", Namespace = "DocumentModel.Math")]
public partial class Radical: ModelElement<DXM.Radical>, ICommonMathContent
{
  /// <summary>
  ///   Radical Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Radical.RadicalProperties))]
  public RadicalProperties? RadicalProperties
  {
    get => _RadicalProperties ??= (RadicalProperties?)GetProperty<RadicalProperties?>(GetBackstageElement()?.RadicalProperties);
    set => UpdateField(ref _RadicalProperties, value, nameof(RadicalProperties));
  }

  private RadicalProperties? _RadicalProperties;

  /// <summary>
  ///   Degree.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Radical.Degree))]
  public Degree? Degree
  {
    get => _Degree ??= (Degree?)GetProperty<Degree?>(GetBackstageElement()?.Degree);
    set => UpdateField(ref _Degree, value, nameof(Degree));
  }

  private Degree? _Degree;

  /// <summary>
  ///   Specifies the argument of radical function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Radical.Base))]
  public Base? Base
  {
    get => _Base ??= (Base?)GetProperty<Base?>(GetBackstageElement()?.Base);
    set => UpdateField(ref _Base, value, nameof(Base));
  }

  private Base? _Base;
}