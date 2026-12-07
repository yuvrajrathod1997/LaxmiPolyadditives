# Laxmi Polyadditives — Website (ASP.NET Core 8 MVC)

Company website for Laxmi Polyadditives (PVC heat stabilizers & lubricants), built from the reference demo
`demo.scriptindia.in:8066` with the same content and a refreshed design.

## Run

```bash
dotnet run
```
Open http://localhost:5080

## Stack
- ASP.NET Core 8 MVC, Bootstrap 5.3, Font Awesome 5 (served locally from `wwwroot/lib`)
- In-memory data layer — no database
- Fonts: Sora + DM Sans (Google Fonts)

## Pages
| URL | Page |
|---|---|
| `/` | Home – hero slider, stats, about, product range, applications, CTA |
| `/about` | About – intro, stats, portfolio, quality & infrastructure, units |
| `/products` | All products + **Grade Finder** (search all 69 grades by application or code) |
| `/products/{slug}` | Technical data tables for each product family, with live filter and print view |
| `/contact` | Contact cards, enquiry form (validated), units with directions, map |

Old reference URLs (`/about.html`, `/Ca-Zn-one-pack.html`, …) permanently redirect to the new ones.

## Where to edit
- **Company details** (phones, email, address, stats, units): `Models/SiteInfo.cs`
- **Products & technical data**: `Data/ProductRepository.cs`
- **Theme colours & styles**: `wwwroot/css/site.css` (CSS variables at the top)

## Enquiry form
Submissions are validated server-side and stored in memory (`Data/EnquiryStore.cs`) and written to the app log.
They are lost on restart — before going live, connect an email (SMTP) sender or a database by implementing `IEnquiryStore`.
