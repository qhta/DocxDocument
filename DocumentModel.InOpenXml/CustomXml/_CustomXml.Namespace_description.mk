# Namespace: DocumentModel.CustomXml
The **DocumentModel.CustomXml** namespace contains the model definitions for custom XML data parts and schema associations in Office Open XML documents. It provides the structures needed to store domain-specific XML payloads, describe related schemas, and maintain references between custom data stores and validation metadata.

## Core Components

### 1. Custom XML Data Store Framework
* **Data Store Item (`DataStoreItem`)**: Represents an individual custom XML data part attached to a document package.
* **Custom Payload Integration**: Supports binding document-level features to external or embedded business data.
* **Store Identity and Metadata**: Provides the identifiers and descriptors required to track custom data items.

### 2. Schema Definition and Registration
* **Schema (`Schema`)**: Represents a single schema definition entry associated with custom XML content.
* **Schema Library (`SchemaLibrary`)**: Container for managing schema assets available to custom XML stores.
* **Schema Collection (`SchemaCollection`)**: Aggregates multiple schema entries for structured schema management.

### 3. Schema Referencing Model
* **Schema Reference (`SchemaReference`)**: Defines a link from a custom XML item to a specific schema resource.
* **Schema References (`SchemaReferences`)**: Collection model for many schema links associated with one data context.
* **Validation Context Wiring**: Establishes the metadata path needed for schema-aware processing.

### 4. Packaging and Relationship Semantics
* **Open XML Part Mapping**: Mirrors package-part relationships used by custom XML components.
* **Relationship-Oriented Access**: Supports resolution of linked schema and data resources through package references.
* **Interoperable Serialization**: Ensures custom XML metadata and content remain compliant with Open XML conventions.

### 5. Data Interoperability Role
* **Business Data Embedding**: Enables storage of line-of-business XML without changing visible document content.
* **Integration-Friendly Structures**: Supports workflows where external systems read/write custom XML payloads.
* **Schema-Governed Extensibility**: Provides controlled extensibility through explicit schema linkage.

## Functional Role
This namespace specializes document extensibility for **custom XML data integration**. It bridges raw XML payload storage with schema metadata and Open XML packaging mechanics, enabling robust, standards-compliant custom data scenarios across supported Office document types.