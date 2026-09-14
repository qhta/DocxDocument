using System.Runtime.CompilerServices;
using DocumentModel.Generated;

namespace DocumentModel;

internal static class ModuleInitializer
{
  [ModuleInitializer]
  internal static void Initialize()
  {
    ModelTypeMapping.Initialize(typeof(ModuleInitializer).Assembly);
    //DocumentModel2OpenXmlMapping.WriteCsv("DocumentModel2OpenXmlMapping.csv");
  }
}
