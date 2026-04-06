# Nicolás Darriulat — Lead Developer Application Microsite

A personal application microsite built for the Lead Developer role at **Visma | Yuki**, Barcelona.

---

## Design & product decisions

This site was built with the same mindset I bring to any production project: clarity over cleverness, structure over shortcuts, maintainability over one-time convenience.

**Why ASP.NET Core Razor Pages, not a static site**
The role is inside a .NET-heavy engineering team. Using the same stack is a signal, not just a convenience. Razor Pages keeps the code flat and readable — no MVC ceremony for a one-page site.

**Why all content lives in `content.json`**
Every word on the site can be edited without touching a `.cshtml` or `.cs` file. This matches how I think about product and engineering: separate concerns cleanly, make handoffs easy. The JSON is deserialized once at startup into a strongly-typed singleton (`SiteContent`), giving full IntelliSense through the view layer.

**Why no CSS framework**
Bootstrap and Tailwind both impose opinions that fight with a custom design. Custom CSS with design tokens (via CSS custom properties) gives full control, loads faster, and is easy to maintain. The token file (`_variables.css`) is the single place to retheme the entire site.

**Connection to Yuki's values**
- *Autonomy and ownership* — the content model is self-contained; any team member could update copy without engineering support.
- *Technology and AI* — the site itself uses Claude Code tooling (built at 5Mins.ai) as context for the leadership section.
- *Learning and growth* — the structure is intentionally readable so it can evolve (add pages, add sections) without refactoring.

---

## Running locally

**Requirements:** .NET 9 SDK

```bash
dotnet run
```

Then open [http://localhost:5000](http://localhost:5000) in your browser.

---

## Replacing assets

| Asset | Location | How to replace |
|-------|----------|----------------|
| **CV PDF** | `wwwroot/assets/cv/nicolas-darriulat-cv.pdf` | Drop your new PDF here. Update `fileName` in `content.json` if you rename it. |
| **Video** | — | Set `embedUrl` in `content.json` to your YouTube or Loom embed URL. The placeholder disappears automatically. |
| **Favicon** | `wwwroot/favicon.svg` | Replace with your own SVG or add `.ico` and update the `<link>` in `_Layout.cshtml`. |

---

## Editing copy

All text on the site lives in one file:

```
content.json
```

Edit any value there and refresh. No recompile needed in development (`dotnet watch` handles hot reload).

---

## Deploying to Vercel

> **Note:** Vercel does not natively support ASP.NET Core. The recommended alternatives for a .NET 9 web app are:
>
> - **Azure App Service** — natural fit for a .NET project, free tier available
> - **Railway** — simple Docker-based deployment, good free tier
> - **Render** — similar to Railway, supports Dockerfile
>
> To deploy on any of these, you can use the included Dockerfile approach or publish with:
>
> ```bash
> dotnet publish -c Release -o ./publish
> ```
>
> If you do want Vercel, a community adapter exists (`vercel-dotnet`) but it requires additional configuration and is not officially supported.

---

## Project structure

```
YukiWeb/
├── content.json              ← All site copy — edit here
├── Models/
│   └── SiteContent.cs        ← Typed model definitions (no strings)
├── Pages/
│   ├── Index.cshtml          ← One-page application, all sections
│   ├── Index.cshtml.cs       ← Page model (injects SiteContent)
│   └── Shared/
│       ├── _Layout.cshtml    ← HTML shell, meta, fonts
│       ├── _Nav.cshtml       ← Sticky nav with scroll spy
│       └── _Footer.cshtml    ← Footer
├── wwwroot/
│   ├── css/
│   │   ├── main.css          ← Entry point (imports all partials)
│   │   ├── _variables.css    ← Design tokens
│   │   ├── _base.css         ← Reset + typography
│   │   ├── _layout.css       ← Grid, containers, sections
│   │   └── _components.css   ← All UI components
│   ├── js/
│   │   └── main.js           ← Nav scroll, section spy, mobile menu, reveal
│   └── assets/
│       ├── cv/               ← CV PDF
│       ├── img/              ← Headshot (optional)
│       └── video/            ← Self-hosted video (optional)
└── Program.cs                ← Loads content.json, registers singleton
```
