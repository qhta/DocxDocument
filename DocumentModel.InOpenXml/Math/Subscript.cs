namespace DocumentModel.Math;

/// <summary>
///   Subscript Function.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.SubArgument</description></item>
/// <item><description>DocumentModel.Math.SubscriptProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Subscript))]
[DataContract]
[XmlRoot("Subscript", Namespace = "DocumentModel.Math")]
public partial class Subscript : ModelElement<DXM.Subscript>, ICommonMathContent
{
  /// <summary>
  ///   Subscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Subscript.SubscriptProperties))]
  public SubscriptProperties? SubscriptProperties
  {
    get
    {
      var result = GetProperty<SubscriptProperties>(ref _SubscriptProperties, GetBackstageObject()?.SubscriptProperties);
      return result;
    }
    set => SetProperty(ref _SubscriptProperties, value);
  }
  private SubscriptProperties? _SubscriptProperties;

  /// <summary>
  ///   Specifies the argument of subscript function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Subscript.Base))]
  public Base? Base
  {
    get
    {
      var result = GetProperty<Base>(ref _Base, GetBackstageObject()?.Base); 
      return result;
    }
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;

  /// <summary>
  ///   Subscript (Subscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Subscript.SubArgument))]
  public SubArgument? SubArgument
  {
    get => GetProperty<SubArgument>(ref _SubArgument, GetBackstageObject()?.SubArgument);
    set => SetProperty(ref _SubArgument, value);
  }
  private SubArgument? _SubArgument;
}
