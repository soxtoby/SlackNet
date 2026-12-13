#nullable disable
using System.Collections.Generic;

namespace SlackNet.Blocks;

/// <summary>
/// Arranges other blocks into a grid of rows and side-by-side items,
/// so that a single message or view can present structured, multi-column content rather than one vertical stack.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/block-kit/blocks/layout-block">Slack documentation</a> for more information.</remarks>
[SlackType("layout")]
public class LayoutBlock() : Block("layout")
{
    /// <summary>
    /// Describes the layout block. Shown above the grid only when <see cref="IsLabelVisible"/> is true, and carries no heading semantics.
    /// </summary>
    public string Label { get; set; }

    /// <summary>
    /// The rows of the grid.
    /// </summary>
    public IList<LayoutRow> Rows { get; set; } = [];

    /// <summary>
    /// When true, renders the <see cref="Label"/> as bold text above the grid.
    /// </summary>
    public bool IsLabelVisible { get; set; }

    /// <summary>
    /// The borders drawn around and between rows.
    /// </summary>
    [IgnoreIfDefault]
    public LayoutGridLines GridLines { get; set; }

    /// <summary>
    /// Stable top-level blocks rendered by clients that don't support layout blocks.
    /// Slack doesn't create fallback content from your rows, so clients that don't support layout blocks see none of the content without it.
    /// </summary>
    [IgnoreIfEmpty]
    public IList<Block> Fallback { get; set; } = [];
}

public class LayoutRow
{
    /// <summary>
    /// The items in the row, rendered horizontally in order.
    /// </summary>
    public IList<LayoutItem> Items { get; set; } = [];
}

public class LayoutItem
{
    /// <summary>
    /// The child block rendered in this layout item.
    /// </summary>
    public Block Block { get; set; }

    /// <summary>
    /// A proportional hint for the item's share of the row, weighted against the other items in the same row.
    /// </summary>
    [IgnoreIfDefault]
    public LayoutItemWidth Width { get; set; }

    /// <summary>
    /// Positions the item's content within its own cell. Omit for the default fill behavior, where content spans the cell's width.
    /// </summary>
    public LayoutAlignment? HorizontalAlignment { get; set; }
}

/// <summary>Controls the borders drawn around and between the rows of a <see cref="LayoutBlock"/>.</summary>
public enum LayoutGridLines
{
    /// <summary>No border and no dividers; blocks float in the surface.</summary>
    None,
    /// <summary>An outer border plus a horizontal divider between each pair of rows.</summary>
    Rows,
    /// <summary>An outer border only, with no internal dividers.</summary>
    Outer
}

/// <summary>Weights a <see cref="LayoutItem"/>'s share of its row.</summary>
public enum LayoutItemWidth
{
    /// <summary>Default share, with a weight of 2.</summary>
    Standard,
    /// <summary>Smallest share of the row, with a weight of 1.</summary>
    Narrow,
    /// <summary>Largest share of the row, with a weight of 3.</summary>
    Wide
}

/// <summary>Positions a <see cref="LayoutItem"/>'s content within its cell. Start and end follow the reader's text direction.</summary>
public enum LayoutAlignment
{
    /// <summary>Content aligned to the leading edge.</summary>
    Start,
    /// <summary>Content centered.</summary>
    Center,
    /// <summary>Content aligned to the trailing edge.</summary>
    End
}
