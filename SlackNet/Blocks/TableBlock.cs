#nullable disable
using System.Collections.Generic;

namespace SlackNet.Blocks;

[SlackType("table")]
public class TableBlock() : Block("table")
{
    public IList<IList<TableCell>> Rows { get; set; } = [];
    public IList<TableColumnSettings> ColumnSettings { get; set; } = [];
}

public abstract class TableCell(string type)
{
    public string Type { get; set; } = type;
}

[SlackType("raw_text")]
public class RawTextCell() : TableCell("raw_text")
{
    public string Text { get; set; }
}

[SlackType("rich_text")]
public class RichTextCell() : TableCell("rich_text")
{
    public IList<RichTextElement> Elements { get; set; }
}

/// <summary>
/// A table cell that sorts and compares by a numeric value while displaying separate text.
/// </summary>
[SlackType("raw_number")]
public class RawNumberCell() : TableCell("raw_number")
{
    /// <summary>The numeric value used by the table.</summary>
    public double Value { get; set; }
    /// <summary>The text displayed in the cell.</summary>
    public string Text { get; set; }
}

/// <summary>
/// A cell with a button, for a <see cref="DataTableBlock"/>.
/// When a user clicks the button, your app receives a <see cref="Interaction.BlockActionRequest"/>, the same as for buttons in other blocks.
/// Set the button's <see cref="Button.Value"/> to identify the row so your app can tell which row was clicked.
/// </summary>
[SlackType("action_cell")]
public class ActionCell() : TableCell("action_cell")
{
    /// <summary>A button element.</summary>
    public Button Element { get; set; }
    /// <summary>A <see cref="RawTextCell"/> or <see cref="RawNumberCell"/> that displays in place of the button on clients that don't support action cells.</summary>
    public TableCell Fallback { get; set; }
}

public class TableColumnSettings
{
    public ColumnAlignment Align { get; set; }
    public bool IsWrapped { get; set; }
}

public enum ColumnAlignment
{
    Left,
    Center,
    Right
}
