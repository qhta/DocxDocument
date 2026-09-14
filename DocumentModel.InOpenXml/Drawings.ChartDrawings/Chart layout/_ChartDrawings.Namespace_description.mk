# Namespace: DocumentModel.Drawings.ChartDrawings
The **DocumentModel.Drawings.ChartDrawings** namespace contains the model types that define chart layout structure and presentation within DrawingML chart parts. It provides the composition layer for chart containers, plot regions, axes, legends, series, labels, and layout-oriented visual settings.

## Core Components

### 1. Chart Container Structure
* **Chart Space (`ChartSpace`)**: Root chart container that aggregates high-level chart settings and child parts.
* **Chart (`Chart`)**: Main chart object that coordinates title, plot area, legend, and extensions.
* **Plot Hierarchy (`PlotArea`, `PlotAreaRegion`, `PlotSurface`)**: Defines chart drawing regions and plot surfaces.

### 2. Axes and Scale Definitions
* **Axes (`Axis`, `AxisList`)**: Represents axis definitions and grouped axis collections.
* **Axis Presentation (`AxisTitle`, `AxisUnits`, `AxisUnitsLabel`, `TickLabels`)**: Defines axis labeling and units.
* **Scale Controls (`CategoryAxisScaling`, `ValueAxisScaling`)**: Controls value/category scale behavior.

### 3. Series and Data Point Layout
* **Series (`Series`, `SeriesList`)**: Defines chart series and series collections.
* **Data Points (`DataPoint`, `DataPoints`)**: Provides per-point overrides and formatting.
* **Series Behavior (`SeriesLayoutProperties`, `SeriesElementVisibilities`, `Statistics`)**: Captures layout and visibility options.

### 4. Labels, Titles, and Text Bodies
* **Chart and Axis Titles (`ChartTitle`, `AxisTitle`)**: Represents title elements.
* **Data Labels (`DataLabel`, `DataLabels`, `DataLabelVisibilities`, `DataLabelHidden`, `HiddenDataLabels`)**: Controls label content and visibility.
* **Text Containers (`Text`, `RichTextBody`, `TxPrTextBody`, `TextBodyType`)**: Holds rich text used in chart elements.

### 5. Visual Styling and Formatting
* **Shape/Fill Style (`ShapeProperties`, `SolidColorFillProperties`, `ColorMappingType`)**: Chart-specific visual styling.
* **Gridlines and Tick Marks (`MajorGridlinesGridlines`, `MinorGridlinesGridlines`, `MajorTickMarksTickMarks`, `MinorTickMarksTickMarks`)**: Axis visual guides.
* **Format Overrides (`FormatOverride`, `FormatOverrides`)**: Selective formatting replacements.

### 6. Supplemental Layout Metadata
* **Legend and Parent Labels (`Legend`, `ParentLabelLayout`)**: Additional chart layout descriptors.
* **Numeric/Color Positioning (`MaxValueColorEndPosition`, `MinValueColorEndPosition`, `ValueColorMiddlePosition`, `ValueColorPositions`, `ValueColors`)**: Value-based color placement support.
* **Page/Print Metadata (`PageMargins`, `PageSetup`)**: Print-time layout definitions.

## Functional Role
This namespace specializes the broader **DocumentModel.Drawings** infrastructure for chart-centric layout and formatting. It bridges common DrawingML visual primitives with chart-specific composition rules, enabling consistent chart rendering, editing, and serialization across Open XML document parts.
