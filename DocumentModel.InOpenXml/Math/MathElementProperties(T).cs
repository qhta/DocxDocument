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
    get
    {
      var result = GetElement<ControlProperties, DXM.ControlProperties>(ref _ControlProperties, GetBackstageElement());
      return result;
    }
    set => UpdateField(ref _ControlProperties, value);
  }

  private ControlProperties? _ControlProperties;
}