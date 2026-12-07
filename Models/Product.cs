namespace LaxmiPolyadditives.Models;

/// <summary>A product family (one page on the site), e.g. "Metallic Stearate".</summary>
public class Product
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>Part of the name shown in the accent colour in page headings.</summary>
    public string Highlight { get; set; } = "";
    public string Icon { get; set; } = "fa-flask";
    public string ShortDescription { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> KeyApplications { get; set; } = new();
    public List<SpecTable> Tables { get; set; } = new();

    public int GradeCount => Tables.Sum(t => t.Rows.Count);

    /// <summary>Heading split into plain + highlighted part, e.g. ("One Pack", "Stabilizer").</summary>
    public (string Lead, string Accent) SplitName()
    {
        if (string.IsNullOrEmpty(Highlight) || !Name.EndsWith(Highlight)) return (Name, "");
        return (Name[..^Highlight.Length].TrimEnd(), Highlight);
    }
}

/// <summary>A technical data table. Rows are plain string arrays matching <see cref="Columns"/>.</summary>
public class SpecTable
{
    public string Title { get; set; } = "";
    public List<string> Columns { get; set; } = new();
    /// <summary>Column indexes whose identical consecutive values are merged (rowspan).</summary>
    public List<int> MergeColumns { get; set; } = new();
    /// <summary>Column index holding the grade code (highlighted, used by the grade finder).</summary>
    public int GradeColumn { get; set; }
    /// <summary>Optional column index holding the product name shown before the grade.</summary>
    public int? GroupColumn { get; set; }
    public List<string[]> Rows { get; set; } = new();

    public int ApplicationColumn => Columns.Count - 1;
    public int? AppearanceColumn
    {
        get
        {
            var i = Columns.FindIndex(c => c.StartsWith("Appearance") || c.StartsWith("Form"));
            return i < 0 ? null : i;
        }
    }

    /// <summary>Rowspan for a cell: 0 = covered by the cell above, n = span n rows.</summary>
    public int RowSpan(int row, int col)
    {
        if (!MergeColumns.Contains(col)) return 1;
        var value = Rows[row][col];
        if (row > 0 && Rows[row - 1][col] == value) return 0;
        var span = 1;
        while (row + span < Rows.Count && Rows[row + span][col] == value) span++;
        return span;
    }
}

/// <summary>A flattened grade, used by the searchable grade finder.</summary>
public record GradeEntry(string ProductSlug, string ProductName, string Table, string Grade, string Appearance, string Application);
