using DocumentModel.InOpenXml.Test;
var ok = new BodySerializationTest().Execute(WhichTest.All, false);
if (!ok) throw new Exception("Regression failed.");
