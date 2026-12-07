namespace LaxmiPolyadditives.Models;

/// <summary>Company details used across the layout and pages. Edit here to update the whole site.</summary>
public static class SiteInfo
{
    public const string CompanyName = "Laxmi Polyadditives";
    public const string Tagline = "PVC Heat Stabilizers & Lubricants";
    public const string Email = "info@laxmipolyadditives.com";
    public const string AltEmail = "drpw66@hotmail.com";
    public const string Phone1 = "+91 97123 81788";
    public const string Phone1Tel = "+919712381788";
    public const string Phone2 = "+91 96383 49680";
    public const string Phone2Tel = "+919638349680";
    public const string Website = "www.laxmipolyadditives.com";
    public const string WebsiteUrl = "https://www.laxmipolyadditives.com/";
    public const string Address = "902, GIDC Sarigam, Nargol Char Rasta, Sarigam, Tal: Umbergam, Dist: Valsad, Gujarat – 396155, India";
    public const string MapEmbed = "https://www.google.com/maps?q=GIDC+Sarigam,+Valsad,+Gujarat+396155&output=embed";

    public static readonly (string Value, string Suffix, string Label)[] Stats =
    {
        ("2010", "", "Year of incorporation"),
        ("35", "+", "Years of founder experience"),
        ("3", "", "Manufacturing units"),
        ("8,000", " m²", "Total plant area"),
        ("15,000", " MT", "Annual production capacity"),
    };

    public static readonly (string No, string Tag, string Name, string Location)[] Units =
    {
        ("01", "Unit 1 · Gujarat", "Laxmi Polyadditives", "Plot 902, GIDC, Sarigam, Gujarat 396155"),
        ("02", "Unit 2 · Gujarat", "Laxmi Ecostab Polyadditives", "Plot 10, Urban Industrial Park, Angam, Sarigam, Gujarat 396155"),
        ("03", "Unit 3 · Maharashtra", "Laxmi Polyadditives", "Plot D5, Kinhi MIDC, Bhusaval, Maharashtra 425201"),
    };
}
