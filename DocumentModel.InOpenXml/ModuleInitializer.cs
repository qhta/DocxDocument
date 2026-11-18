using System.Runtime.CompilerServices;
using DocumentModel.Generated;

namespace DocumentModel;

internal static class ModuleInitializer
{
  [ModuleInitializer]
  internal static void Initialize()
  {
    EnumTypeConverter.Initialize();
    ModelTypeMapping.Initialize(typeof(ModuleInitializer).Assembly);
    DMW.TableMeasureOpenXmlConverter.RegisterOpenXmlConversion();
    DMW.HeightMeasureOpenXmlConverter.RegisterOpenXmlConversion();
    DMW.Section.RegisterOpenXmlConversion();

    //DocumentModel2OpenXmlMapping.WriteCsv("DocumentModel2OpenXmlMapping.csv");
  }
}
