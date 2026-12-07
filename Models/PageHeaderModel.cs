namespace LaxmiPolyadditives.Models;

public record PageHeaderModel(string Lead, string Accent, string Image, params (string Label, string? Url)[] Crumbs)
{
    public string? Intro { get; init; }
}
