namespace DocumentModel.Wordprocessing;
/// <summary>
/// Default table cell margin, specifying the default padding for all table cells in a table.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXW.TableCellMarginDefault))]
[XmlRoot("DefaultTableCellMargin", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableCellProperties<>))]
[ChildOf(typeof(CurrentTableCellProperties<>))]
[ChildOf(typeof(PreviousTableCellProperties))]
[ChildOf(typeof(StyleTableCellProperties))]
[ChildOf(typeof(TableCellProperties))]
[OpenXmlLoadData(nameof(LoadDataFromOpenXmlElement))]
[OpenXmlUpdateData(nameof(UpdateDataInOpenXmlElement))]
public partial class DefaultTableCellMargin : TableCellMargin<DXW.TableCellMarginDefault>
{
  public DefaultTableCellMargin() { }

  /// <summary>
  /// Loads data from DXW.TableCellMarginDefault.
  /// It must be implemented as DXW.TableCellMarginDefault does not have LeftMargin and RightMargin properties, but StartMargin and EndMargin properties instead.
  /// </summary>
  /// <param name="openXmlElement"></param>
  public void LoadDataFromOpenXmlElement(DXW.TableCellMarginDefault openXmlElement)
  {
    foreach (var child in openXmlElement.ChildElements)
    {
      if (child is DXW.TopMargin topMargin)
        TopMargin = LoadTableMeasure(topMargin);
      else if (child is DXW.BottomMargin bottomMargin)
        BottomMargin = LoadTableMeasure(bottomMargin);
      else if (child is DXW.StartMargin startMargin)
        StartMargin = LoadTableMeasure(startMargin);
      else if (child is DXW.EndMargin endMargin)
        EndMargin = LoadTableMeasure(endMargin);
      else if (child is DXW.TableCellLeftMargin leftMargin)
        LeftMargin = LoadTableMeasure2(leftMargin);
      else if (child is DXW.TableCellRightMargin rightMargin)
        RightMargin = LoadTableMeasure2(rightMargin);
    }
    TableMeasure LoadTableMeasure(DXW.TableWidthType openXmlTableWidthType)
    {
      return (TableMeasure)BaseConverter.ConvertFrom(openXmlTableWidthType, typeof(TableMeasure))!;
    }

    TableMeasure LoadTableMeasure2(DXW.TableWidthDxaNilType openXmlTableWidthType)
    {
      return (TableMeasure)BaseConverter.ConvertFrom(openXmlTableWidthType, typeof(TableMeasure))!;
    }
  }



  /// <summary>
  /// Updates data in DXW.TableCellMarginDefault. 
  /// It must be implemented as DXW.TableCellMarginDefault does not have LeftMargin and RightMargin properties, but StartMargin and EndMargin properties instead.
  /// </summary>
  /// <param name="openXmlElement"></param>
  public void UpdateDataInOpenXmlElement(DXW.TableCellMarginDefault openXmlElement)
  {
    UpdateTableMeasure(TopMargin, typeof(DXW.TopMargin));
    UpdateTableMeasure(BottomMargin, typeof(DXW.BottomMargin));
    UpdateTableMeasure(StartMargin, typeof(DXW.StartMargin));
    UpdateTableMeasure(EndMargin, typeof(DXW.EndMargin));
    UpdateTableMeasure(LeftMargin, typeof(DXW.TableCellLeftMargin));
    UpdateTableMeasure(RightMargin, typeof(DXW.TableCellRightMargin));

    void UpdateTableMeasure(TableMeasure? tableMeasure, Type openXmlTableWidthType)
    {
      var newChild = (DX.OpenXmlElement?)BaseConverter.ConvertTo(tableMeasure, openXmlTableWidthType);
      var currentChild = openXmlElement.ChildElements.FirstOrDefault(c => c.GetType() == openXmlTableWidthType);
      if (currentChild != null)
      {
        if (newChild != null)
          openXmlElement.ReplaceChild(newChild, currentChild);
        else
          openXmlElement.RemoveChild(currentChild);
      }
      else
      {
        if (newChild != null)
        {
          var ndx = OpenXmlTableWidthTypes.IndexOf(openXmlTableWidthType);
          for (int i=ndx+1; i < OpenXmlTableWidthTypes.Count(); i++)
          {
            var nextChild = openXmlElement.ChildElements.FirstOrDefault(c => c.GetType() == OpenXmlTableWidthTypes[i]);
            if (nextChild != null)
            {
              openXmlElement.InsertBefore(newChild, nextChild);
              return;
            }
          }
          openXmlElement.AppendChild(newChild);
        }
      }
    }

  }

  private static readonly List<Type> OpenXmlTableWidthTypes =
  [
    typeof(DXW.TopMargin),
    typeof(DXW.TableCellLeftMargin),
    typeof(DXW.StartMargin),
    typeof(DXW.BottomMargin),
    typeof(DXW.TableCellRightMargin),
    typeof(DXW.EndMargin)
  ];

}