# Namespace: DocumentModel.DocumentProperties
The **DocumentModel.DocumentProperties** namespace contains the model definitions for document metadata parts in Office Open XML packages. It provides strongly typed structures for core, extended, and custom properties, along with collection, serialization, and conversion helpers used to manage document-level metadata.

## Core Components

### 1. Property Model Framework
* **Document Property Base Types (`DocumentProperty`, `BuiltInProperty`, `CustomProperty`, `ObjectProperty`)**: Core abstractions for metadata entries.
* **Property Interfaces (`IDocumentProperty`, `IDocumentProperties`, generic variants)**: Contracts for typed property access and manipulation.
* **Property Attributes (`BuiltInPropertyAttribute`)**: Metadata annotations used for mapping and classification behavior.

### 2. Built-In Metadata Groups
* **Built-In Containers (`BuiltInProperties`, `BaseBuiltInProperties`, `BaseBuiltInPropertiesCollection`)**: Standard Office property sets.
* **Core Metadata (`CoreProperties`)**: Canonical package properties such as title, creator, subject, and timestamps.
* **Content Metadata (`ContentProperties`)**: Extended content descriptors for application and document statistics.

### 3. Custom Property Infrastructure
* **Custom Property Sets (`CustomProperties`)**: User-defined and solution-specific metadata storage.
* **Typed Property Values**: Support for primitive and object-backed custom value representations.
* **Collection Semantics (`DocumentPropertiesCollection<T>`)**: Grouping and enumeration of heterogeneous property entries.

### 4. Specialized Property Structures
* **Headings and Titles (`HeadingPair`, `HeadingPairs`, `TitlesOfParts`)**: Structured metadata used in document navigation summaries.
* **Hyperlink Metadata (`HyperlinkInfo`, `HyperlinkList`)**: Link-related descriptors stored in extended properties.
* **Statistics and Categories (`StatisticProperties`, `PropertyCategories`)**: Classification and reporting-oriented metadata.

### 5. Serialization and Conversion Support
* **XML Serialization Helpers (`DocumenProperties.XmlSerialization`, `DocumenProperty.XmlSerialization`)**: Open XML metadata serialization logic.
* **JSON Conversion (`DocumentPropertiesJsonConverter`, `DocumentPropertyJsonConverter<T>`)**: Interchange and persistence support.
* **DTO Projection (`BuiltInPropertiesDTO`)**: Transport-friendly representation of property sets.

### 6. Security and Integrity Metadata
* **Digital Signature Metadata (`DigitalSignature`)**: Signature-related property modeling.
* **Package Alignment**: Mapping of model types to package property parts and conventions.
* **Interoperable Metadata Round-Tripping**: Preservation of metadata fidelity across load/save operations.

## Functional Role
This namespace provides the metadata layer for document packages, bridging Open XML property parts with a consistent object model. It enables reliable reading, editing, and serialization of core, extended, and custom document properties across supported Office document types.