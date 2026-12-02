using DocumentModel.InOpenXml.Test;
using DocumentModel.Wordprocessing;

if (!new RsidsTest().Execute(WhichTest.EdgeCases, false))
  throw new Exception("Rsids edge-case regression failed.");

var path = Path.Combine(Path.GetTempPath(), $"RsidsValidation-{Guid.NewGuid():N}.docx");
try
{
  using (var document = Document.Open(path, FileMode.CreateNew))
  {
    var data = new Rsids();
    for (var i = 1; i <= 10; i++) data.Add(i);
    document.Rsids = data;
  }
  using (var document = Document.Open(path))
  {
    var data = document.Rsids;
    if (!data.LoadBackstageData("validation")) throw new Exception("Failed to load Rsids.");
    var actual = data.Select(item => item.ToString()).ToArray();
    var expected = Enumerable.Range(1, 10).Select(i => i.ToString("X8")).ToArray();
    if (!actual.SequenceEqual(expected)) throw new Exception($"Round trip mismatch: {string.Join(", ", actual)}");
    Console.WriteLine("Rsids document round trip passed: " + string.Join(", ", actual));
  }
}
finally
{
  if (File.Exists(path)) File.Delete(path);
}
