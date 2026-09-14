namespace DocumentModel.Math;

/// <summary>
///   Superscript Function.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.SuperArgument</description></item>
/// <item><description>DocumentModel.Math.SuperscriptProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Superscript))]
[DataContract]
[XmlRoot("Superscript", Namespace = "DocumentModel.Math")]
public partial class Superscript: ModelElement<DXM.Superscript>, ICommonMathContent
{
  /// <summary>
  ///   Superscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Superscript.SuperscriptProperties))]
  public SuperscriptProperties? SuperscriptProperties
  {
    get => GetProperty<SuperscriptProperties>(ref _SuperscriptProperties, GetBackstageObject()?.SuperscriptProperties);
    set => SetProperty(ref _SuperscriptProperties, value);
  }
  private SuperscriptProperties? _SuperscriptProperties;

  /// <summary>
  ///   Specifies the argument of superscript function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Superscript.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;

  /// <summary>
  ///   Superscript (Superscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Superscript.SuperArgument))]
  public SuperArgument? SuperArgument
  {
    get => GetProperty<SuperArgument>(ref _SuperArgument, GetBackstageObject()?.SuperArgument);
    set => SetProperty(ref _SuperArgument, value);
  }
  private SuperArgument? _SuperArgument;
}
