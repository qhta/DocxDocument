using System.Runtime.CompilerServices;

namespace DocumentModel;

internal static class ModuleInitializer
{
  [ModuleInitializer]
  internal static void Initialize()
  {
    ModelTypeMapping.Initialize(typeof(ModuleInitializer).Assembly);
  }
}
