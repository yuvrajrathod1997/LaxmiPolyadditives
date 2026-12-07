using LaxmiPolyadditives.Models;

namespace LaxmiPolyadditives.Data;

public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
    Product? GetBySlug(string slug);
    IReadOnlyList<GradeEntry> GetAllGrades();
}

/// <summary>In-memory product catalogue (no database). Technical data as supplied by the client.</summary>
public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = Seed();
    private readonly List<GradeEntry> _grades;

    public InMemoryProductRepository()
    {
        _grades = _products.SelectMany(p => p.Tables.SelectMany(t => t.Rows.Select(r => new GradeEntry(
            p.Slug,
            p.Name,
            t.Title,
            t.GroupColumn is int g && r[g] != r[t.GradeColumn] ? $"{r[g]} · {r[t.GradeColumn]}" : r[t.GradeColumn],
            t.AppearanceColumn is int a ? r[a] : "",
            r[t.ApplicationColumn].Replace("\n", " ")))))
            .ToList();
    }

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? GetBySlug(string slug) =>
        _products.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<GradeEntry> GetAllGrades() => _grades;

    private static List<Product> Seed()
    {
        const string coStab = "Co stabilizer and lubricant for PVC, PP, PE.";
        const string caZnOnePack = "Ca-Zn stabilizer one pack.";
        const string mold = "Mold release agent.";

        return new List<Product>
        {
            new()
            {
                Slug = "metallic-stearate",
                Name = "Metallic Stearate",
                Highlight = "Stearate",
                Icon = "fa-atom",
                ShortDescription = "Calcium, zinc, barium and magnesium stearates – co-stabilizers, lubricants and release agents.",
                Description = "Our metallic stearates are fine white powders used as co-stabilizers and lubricants for PVC, PP and PE, as building blocks for Ca-Zn one pack systems, and as mold release and anti-caking agents.",
                KeyApplications = new() { "Co-stabilizer", "Lubricant", "Ca-Zn one pack", "Mold release" },
                Tables =
                {
                    new SpecTable
                    {
                        Title = "Metallic Stearate",
                        Columns = { "Product", "Grade", "Appearance", "Metal / Ash % (Max)", "FFA % max", "Bulk Density (g/l)", "Heat Stable at 180°C for 30 min", "Field of Application" },
                        MergeColumns = { 0 },
                        GroupColumn = 0,
                        GradeColumn = 1,
                        Rows =
                        {
                            new[] { "Calcium Stearate", "CS-S", "White powder", "7.5/10.2", "1.0", "200-300", "Excellent", $"{coStab}\n{caZnOnePack}" },
                            new[] { "Calcium Stearate", "CS-P", "White powder", "7.5/10.2", "1.0", "200-300", "Moderate", $"{coStab}\n{caZnOnePack}" },
                            new[] { "Calcium Stearate", "CS-I", "White powder", "13.5/19.5", "1.0", "200-300", "–", coStab },
                            new[] { "Zinc Stearate", "ZS-S", "White powder", "10.0/14.0", "1.0", "250-350", "Excellent, Clear Melt", $"{coStab}\n{caZnOnePack}" },
                            new[] { "Zinc Stearate", "ZS-P", "White powder", "10.0/14.0", "1.0", "250-350", "Moderate", $"{coStab}\n{mold}\n{caZnOnePack}" },
                            new[] { "Zinc Stearate", "ZS-I", "White powder", "15.0/24.0", "1.0", "300-350", "Moderate", $"{coStab}\n{mold}" },
                            new[] { "Barium Stearate", "BS-P", "White powder", "Ba% 19-20", "1.0", "250-400", "Excellent", "As a lubricant and stabilizer against deterioration caused by heat and light." },
                            new[] { "Magnesium Stearate", "MS-P", "White powder", "Mg% 4-5", "3.0", "250-350", "–", "As anti-caking agent to powders, lubricant and mold release agent." },
                        }
                    }
                }
            },
            new()
            {
                Slug = "one-pack-stabilizer",
                Name = "One Pack Stabilizer",
                Highlight = "Stabilizer",
                Icon = "fa-cubes",
                ShortDescription = "Lead-based one pack and super pack systems for pipes, profiles, foam board, hose and cable.",
                Description = "Ready-to-use lead-based one pack stabilizers that combine heat stabilizer and lubricant in a single dose – including stability-boosted grades, non-lubricated grades for cable and hose, and super packs.",
                KeyApplications = new() { "Pressure & column pipe", "Doors & profiles", "Foam sheet", "PVC cable & hose" },
                Tables =
                {
                    new SpecTable
                    {
                        Title = "One Pack Stabilizer",
                        Columns = { "Grade", "Appearance", "Lead as PbO %", "Field of Application" },
                        MergeColumns = { 3 },
                        GradeColumn = 0,
                        Rows =
                        {
                            new[] { "3050-S", "White flakes", "34-36", "PVC doors and profiles, foam board, PVC hose, PVC pipe." },
                            new[] { "3050", "White flakes", "34-36", "PVC doors & profile, column pipe, irrigation pipe, PVC hose, edge band, foam board." },
                            new[] { "3186", "Off white flakes", "26-28", "Pressure pipes & column pipes, PVC hoses, good lubrication and antioxidant." },
                            new[] { "4028", "Off white flakes", "27-29", "Pressure pipes & column pipes, PVC hoses, good lubrication and antioxidant." },
                            new[] { "4024", "Off white flakes", "23-24", "Pressure pipes & column pipes, PVC hoses, good lubrication and antioxidant." },
                            new[] { "4011", "Off white flakes", "14-15", "Economical one pack for agri pipes and SWR pipe." },
                            new[] { "4020", "Off white flakes", "18-20", "Economical one pack for agri pipes and SWR pipe." },
                            new[] { "4022", "Off white flakes", "17-18", "Economical one pack for agri pipes and SWR pipe." },
                            new[] { "4032", "Off white flakes", "30-32", "Pressure pipes & column pipes, PVC hoses." },
                            new[] { "4035", "Off white flakes", "34-35", "PVC doors and profile, PVC pipe, PVC foam sheet." },
                            new[] { "4038", "Off white flakes", "37-38", "Foam sheet, window profile and door profile." },
                            new[] { "7035", "Off white flakes", "27-28", "With stability booster, performs equivalent to product PbO 35%." },
                            new[] { "7028", "Off white flakes", "19-20", "With stability booster, performs equivalent to product PbO 28%." },
                            new[] { "7024", "Off white flakes", "13-14", "With stability booster, performs equivalent to product PbO 24%." },
                            new[] { "7022", "Off white flakes", "12-13", "With stability booster, performs equivalent to product PbO 18%." },
                            new[] { "5010", "White powder", "52-53", "Window and door profile, foam sheet." },
                            new[] { "5006", "White powder", "53-54", "Non-lubricated one pack for PVC suction hose." },
                            new[] { "5070", "White powder", "63-64", "Non-lubricated one pack for PVC cable." },
                            new[] { "5062", "White powder", "60-62", "Non-lubricated one pack for PVC cable." },
                            new[] { "5007", "White powder", "–", "Super pack agri pipe." },
                            new[] { "5030", "White powder", "–", "Super pack for suction hose." },
                            new[] { "5080", "White powder", "60-62", "Injection molding." },
                            new[] { "BL1010", "White powder", "Ba-Pb", "Ba-Pb based one pack for shoe compounding." },
                        }
                    }
                }
            },
            new()
            {
                Slug = "commodities-stabilizer",
                Name = "Commodities Stabilizer",
                Highlight = "Stabilizer",
                Icon = "fa-layer-group",
                ShortDescription = "Basic lead stabilizers – TBLS, DBLS and Lead Stearate – for PVC processing.",
                Description = "Basic lead stabilizers for formulators who build their own systems: TBLS, DBLS and lead stearate for heat stability, high-temperature lubrication and better gelation.",
                KeyApplications = new() { "Heat stabilizer", "High-temp lubricant", "Extrusion & calendering" },
                Tables =
                {
                    new SpecTable
                    {
                        Title = "Commodities Stabilizer",
                        Columns = { "Product", "Grade", "Appearance", "Lead as PbO %", "Field of Application" },
                        GroupColumn = 0,
                        GradeColumn = 1,
                        Rows =
                        {
                            new[] { "TBLS", "Premium", "White powder", "88-89", "Heat stabilizer for PVC processing." },
                            new[] { "DBLS", "Premium", "White powder", "53-55", "Heat stabilizer cum high temperature lubricant for PVC formulation. It imparts migration resistance." },
                            new[] { "Lead Stearate", "LS-P", "White powder", "28-30", "Lubricant, heat stabilizer for PVC extrusion, molding & calendaring. It improves gelation." },
                        }
                    }
                }
            },
            new()
            {
                Slug = "ca-zn-one-pack",
                Name = "Ca-Zn One Pack",
                Highlight = "One Pack",
                Icon = "fa-leaf",
                ShortDescription = "Lead-free calcium-zinc and organic stabilizers for cable, rigid and flexible PVC.",
                Description = "Lead-free calcium-zinc one packs for wire & cable compounds rated from 70°C to 125°C, plus grades for pipes, foam board, profiles, flexible and transparent products – and metal-free organic stabilizers for IS 4985 pipe.",
                KeyApplications = new() { "Wire & cable 70–125°C", "Pipe & fittings", "Foam board & profile", "Medical & cling film" },
                Tables =
                {
                    new SpecTable
                    {
                        Title = "Calcium Zinc Stabilizer – Wire & Cable",
                        Columns = { "Product Grade", "Application" },
                        MergeColumns = { 1 },
                        GradeColumn = 0,
                        Rows =
                        {
                            new[] { "CZ 2002", "Service temp. 70°C – PVC insulation and sheathing cable compounds and wire." },
                            new[] { "CZ 2005", "Service temp. 90°C – PVC insulation and sheathing cable compounds and wire." },
                            new[] { "CZ 2006", "Service temp. 70°C – PVC insulation and sheathing cable compounds and wire." },
                            new[] { "CZ 2008", "PVC insulation and sheathing cable compounds and wire for the service temperature up to 70-90°C." },
                            new[] { "CZ 2004A", "Service temp. 90°C – PVC sheathing and insulation of wires and cables compounds application." },
                            new[] { "CZ 105R", "Service temp. 110°C – PVC insulation and sheathing cable compounds and wire." },
                            new[] { "CZ 2014S", "Service temp. 125°C – PVC sheathing and insulation of wires and cables compounds application." },
                            new[] { "CZ 2014", "Service temp. 125°C – PVC sheathing and insulation of wires and cables compounds application." },
                        }
                    },
                    new SpecTable
                    {
                        Title = "Calcium Zinc Stabilizer – Rigid PVC, Flexible PVC Product",
                        Columns = { "Product Grade", "Application" },
                        MergeColumns = { 1 },
                        GradeColumn = 0,
                        Rows =
                        {
                            new[] { "CZ 800", "PVC pipe." },
                            new[] { "CZ 810", "Pressure pipe, column pipe IS 4985." },
                            new[] { "CZ 820", "Commercial agri pipe / SWR pipe." },
                            new[] { "CZ 830", "Plumbing pipe – high heat stability and whiteness." },
                            new[] { "CZ 710", "Foam board – even foam density and better heat stability." },
                            new[] { "CZ 720", "Foam board – even foam density and better heat stability." },
                            new[] { "CZ 750", "Profile and edge band – balanced lubrication with high stability, good surface finish and color." },
                            new[] { "CZ 760", "Profile and edge band – balanced lubrication with high stability, good surface finish and color." },
                            new[] { "CZ 2056", "Edge band, PVC laminates – maintain good surface finish with gloss and color, mechanical properties." },
                            new[] { "CZ 2070", "PVC flexible opaque garden pipe / profile, leather cloth, flooring, water stop, rubber compounding." },
                            new[] { "CZ 2071", "PVC flexible opaque garden pipe / profile, leather cloth, flooring, water stop, rubber compounding." },
                            new[] { "CZ 2074", "PVC flexible opaque garden pipe / profile, leather cloth, flooring, water stop, rubber compounding." },
                            new[] { "CZ 2093/3", "Transparent sheet / blown film / tubes / calendaring – clarity with gloss." },
                            new[] { "CZ 2077", "Cling films, medical applications such as tubes and blood bags, calendaring film." },
                            new[] { "CZ 2087M", "Fittings super pack – good mechanical properties, gloss and heat stability." },
                            new[] { "CO 9013", "PVC pipe (IS 4985), metal free stabilizer, organic based stabilizer." },
                            new[] { "CO 9017", "PVC pipe (IS 4985), metal free stabilizer, organic based stabilizer." },
                        }
                    }
                }
            },
            new()
            {
                Slug = "lubricants-and-additives",
                Name = "Lubricants & Additives",
                Highlight = "& Additives",
                Icon = "fa-oil-can",
                ShortDescription = "PE and FT waxes, oxidized PE wax and CPE impact modifier for PVC products.",
                Description = "Processing aids that complete the formulation: polyethylene and Fischer-Tropsch waxes for external lubrication, oxidized PE wax, and CPE 135 impact modifier.",
                KeyApplications = new() { "External lubrication", "Low-temp FT wax", "Impact modification" },
                Tables =
                {
                    new SpecTable
                    {
                        Title = "Lubricants & Additives",
                        Columns = { "Grade", "Appearance", "Field of Application" },
                        GradeColumn = 0,
                        Rows =
                        {
                            new[] { "PE 110", "White flakes", "PVC doors and profiles, foam board, PVC hose, PVC pipe." },
                            new[] { "PE 110P", "White prill", "PVC doors & profile, column pipe, irrigation pipe, PVC hose, edge band, foam board." },
                            new[] { "PE 70", "White prill", "Low temp FT wax for PVC product." },
                            new[] { "OPE", "White prill", "Oxidized polyethylene wax." },
                            new[] { "CPE 135", "White powder", "Impact modifier for PVC product." },
                        }
                    }
                }
            },
            new()
            {
                Slug = "cpvc-super-pack-and-additives",
                Name = "CPVC Super Pack & Additives",
                Highlight = "& Additives",
                Icon = "fa-faucet",
                ShortDescription = "Super packs, a tin-mercaptide replacement and a stability booster for CPVC pipe and fittings.",
                Description = "Purpose-built systems for chlorinated PVC: super packs for CPVC pipe, a Ca-Zn alternative to tin mercaptide, and a stability booster for pipe and fittings.",
                KeyApplications = new() { "CPVC pipe", "CPVC fittings", "Tin-free option" },
                Tables =
                {
                    new SpecTable
                    {
                        Title = "CPVC Super Pack & Additives",
                        Columns = { "Grade", "Form", "Field of Application" },
                        GradeColumn = 0,
                        Rows =
                        {
                            new[] { "LP 8010", "Powder", "CPVC super pack." },
                            new[] { "LP 8020", "Powder", "CPVC super pack for pipe." },
                            new[] { "LP 8090", "Powder", "CPVC super pack for pipe." },
                            new[] { "CZ MTP", "Powder", "Suitable for CPVC pipe, replace tin mercaptide." },
                            new[] { "LB 05", "Powder", "Stability booster for the CPVC pipe and fitting." },
                        }
                    }
                }
            },
        };
    }
}
