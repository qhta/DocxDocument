namespace DocumentModel.Math;

/// <summary>
///  The base class for properties of the MathElement object.
/// </summary>
/// <typeparam name="OpenXmlType"></typeparam>
[ContentProperty(nameof(ControlProperties))]
public abstract class MathElementProperties<OpenXmlType> : ModelElement<OpenXmlType> where OpenXmlType : DX.OpenXmlCompositeElement
{
  /// <summary>
  ///   Specifies formatting of element argument.
  /// </summary>
  [DataMember]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= GetElement<ControlProperties, DXM.ControlProperties>(GetBackstageElement());
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }
  private ControlProperties? _ControlProperties;
}