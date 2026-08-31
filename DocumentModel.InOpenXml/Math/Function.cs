namespace DocumentModel.Math;

/// <summary>
///   This element specifies the Function-Apply object, which consists of a function name and an argument element (e) acted upon. 
///   It is often applied using a form of linear format. 
/// </summary>
[OpenXmlType(typeof(DXM.MathFunction))]
[DataContract]
[XmlRoot("Function", Namespace = "DocumentModel.Math")]
public partial class Function: ModelElement<DXM.MathFunction>, ICommonMathContent
{
  /// <summary>
  ///   Function Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MathFunction.FunctionProperties))]
  public FunctionProperties? FunctionProperties
  {
    get => _FunctionProperties ??= (FunctionProperties?)GetProperty<FunctionProperties?>(GetBackstageElement()?.FunctionProperties);
    set => UpdateField(ref _FunctionProperties, value, nameof(FunctionProperties));
  }

  private FunctionProperties? _FunctionProperties;

  /// <summary>
  ///   Function name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MathFunction.FunctionName))]
  public FunctionName? FunctionName
  {
    get => _FunctionName ??= (FunctionName?)GetProperty<FunctionName?>(GetBackstageElement()?.FunctionName);
    set => UpdateField(ref _FunctionName, value, nameof(FunctionName));
  }

  private FunctionName? _FunctionName;

  /// <summary>
  ///   Specifies the argument of math function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MathFunction.Base))]
  public Base? Base
  {
    get => _Base ??= (Base?)GetProperty<Base?>(GetBackstageElement()?.Base);
    set => UpdateField(ref _Base, value, nameof(Base));
  }

  private Base? _Base;
}