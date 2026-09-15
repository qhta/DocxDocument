namespace DocumentModel.Drawings;

/// <summary>
///   Generic abstract base class for fill formatting in DrawingML, parameterized by the specific OpenXml fill element type.
///   Enables type-safe modeling and manipulation of fill properties for shapes and graphical elements in Office Open XML documents.
/// </summary>
public abstract class Fill<T> : ModelElement<T>, IDrawingProperty where T : DX.OpenXmlElement
{
}

/// <summary>
///  Represents a non-generic fill formatting element in DrawingML, providing a concrete implementation of the Fill base class for use in document modeling.
/// </summary>
[OpenXmlType(typeof(DXD.Fill))]
[DataContract]
[XmlRoot("Fill", Namespace = "DocumentModel.Drawings")]
public class Fill : Fill<DXD.Fill>
{
}
