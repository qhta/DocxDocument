using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the OpenXmlFormulaElement Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.OpenXmlFormulaElement))]
[DataContract]
[XmlRoot("OpenXmlFormulaElement", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class OpenXmlFormulaElement: ModelElement<DXO16DCD.OpenXmlFormulaElement>
{
  /// <summary>
  /// Specifies the dir.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlFormulaElement.Dir))]
  public FormulaDirection? Dir
  {
    get => GetValueProperty<FormulaDirection>(ref _Dir, GetBackstageElement()?.Dir);
    set => UpdateField(ref _Dir, value);
  }

  private FormulaDirection? _Dir;
}