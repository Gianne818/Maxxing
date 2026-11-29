# UI/UX Maxxing

Full-stack UI/UX curation gallery and live interactive design workbench built with **Blazor Web App (.NET 10)**, **Supabase** (PostgreSQL + RLS + GoTrue Auth + Storage), **Tailwind CSS v4**, and **Motion**.

---

## Implemented Features

1. **Collection of Designs (`/designs`)**
   - 30 live component-rendered website and mobile UI archetypes (`DesignTemplateRenderer.razor`) backed by PostgreSQL (`public.designs`), including an **8-screen Weekly Design Drop**.
   - Multi-facet filtering by search, platform (`website` / `mobile`), theme (`light` / `dark`), primary color tag, screen type, Weekly Drop flag, and sort order.
   - Pressing **Inspect** opens the native modal (`DesignDetailDialog.razor`) displaying live WCAG contrast ratio, color swatches, light/dark preview toggle, copyable CSS tokens, and direct transfer to `/editor`.

2. **Collection of Fonts (`/fonts`)**
   - 28 Google Fonts dynamically loaded into the browser with live editable sample writing, adjustable font size/weight controls, pairing notes, copyable CSS snippets, and 1-click **Use in Editor**.

3. **Collection of Animation (`/animations`)**
   - 12 Web & App motion samples driven by Motion (`motion` v14) and GPU-composited properties (`transform`, `opacity`, `clip-path`), with `0.5x` / `1x` / `1.5x` playback speed controls and copyable CSS snippets.

4. **Design Generator & Editor (`/editor`)**
   - Live interactive studio supporting deep links (`/editor?designId=...&font=...&palette=...`, `/editor/saved/{id}`).
   - Pick any template design, swap heading/body fonts, apply harmonious color palettes or manual hex pickers with live WCAG AA/AAA readout, edit specimen copy, toggle Desktop (`820px`) vs Mobile (`390px`) frames, and export **2x PNG**, **HTML + CSS**, or copyable `:root` CSS tokens—or save remixes directly to `public.saved_designs`.

5. **Harmonious Color Palettes (`/palettes`)**
   - 22 curated palettes with live mini specimen contrast previews, WCAG ratio badges, click-to-copy hex swatches, and 1-click **Apply in Editor**.

6. **Personal Dashboard & Image Import (`/dashboard`)**
   - Default `Favorites` board (auto-provisioned per user via PostgreSQL trigger) plus custom named boards (create, rename, delete, filter by item type).
   - **Import Picture of Designs:** Validates PNG/JPG/WebP up to 10 MB, extracts up to 5 dominant hex swatches client-side via `<canvas>`, uploads to per-user Supabase Storage paths (`imported-designs/{userId}/{guid}{ext}`), and persists metadata in `public.imported_designs`.

7. **Curated Good Design Websites (`/resources`)**
   - Searchable and category-filterable directory of 10 external UI/UX galleries, design systems, and accessibility checklists.

8. **Admin Studio & Weekly Drop Publishing (`/admin`)**
   - Role-guarded CRUD studio backed by `public.is_admin(auth.uid())` Supabase Row-Level Security across all 5 catalog tables plus one-click Weekly Drop scheduling/publishing.

---

## Project Structure

```text
Maxxing.slnx                  # .NET 10 solution (UiUxMaxxing + UiUxMaxxing.Tests)
UiUxMaxxing/                  # Blazor InteractiveServer application
├── Client/maxxing.js         # Motion demos, dialog helpers, PNG export, swatch extractor
├── Styles/app.css            # Tailwind v4 source & Newsprint & Brass design tokens
├── Models/                   # PostgREST records, filter criteria, auth & editor configs
├── Services/                 # Catalog, Session, Editor, Collections, Imports, AdminStudio
└── Components/               # Pages, Layout, Templates (30 UI renderers), Shared dialogs
UiUxMaxxing.Tests/            # xUnit test suite (filters, WCAG contrast, HTML XSS export, uploads)
supabase/
├── schema.sql                # 10 tables, triggers, public.is_admin(), RLS & Storage bucket
└── seed.sql                  # Idempotent catalog seed data
scripts/db-apply.mjs          # Node migration runner applying schema.sql & seed.sql via DIRECT_URL
```

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/)
- A [Supabase](https://supabase.com/) project

---

## Environment Configuration

Create a `.env` file in the repository root (already git-ignored):

```env
DATABASE_URL="postgresql://..."
DIRECT_URL="postgresql://..."
SUPABASE_URL="https://<your-project-ref>.supabase.co"
SUPABASE_PUBLISHABLE_KEY="<your-supabase-publishable-or-anon-key>"
```

---

## Setup & Local Development

1. **Install Node dependencies & build CSS/JS assets:**
   ```bash
   npm install
   npm run build
   ```

2. **Apply database schema, RLS policies, Storage bucket, and seed catalog:**
   ```bash
   npm run db:apply
   ```

3. **Verify Supabase connectivity & seeded counts (optional):**
   ```bash
   dotnet run --project UiUxMaxxing/UiUxMaxxing.csproj -- --verify-supabase
   ```

4. **Run the application locally:**
   ```bash
   dotnet run --project UiUxMaxxing/UiUxMaxxing.csproj
   ```

5. **Run the automated xUnit tests:**
   ```bash
   dotnet test Maxxing.slnx
   ```

---

## Promoting an Admin User

New accounts sign up with `role = 'user'` by default. To grant an existing user access to `/admin` and catalog writes under Supabase RLS, run this in your Supabase SQL Editor:

```sql
UPDATE public.profiles
SET role = 'admin'
WHERE email = 'you@example.com';
```

Then sign out and sign back in to refresh your Blazor session role.

---

## Docker Deployment

The included [Dockerfile](file:///Users/gianne/Development/Web%20Development/Maxxing/Dockerfile) builds frontend assets with Node 20 and compiles the `.NET 10` server into a lightweight ASP.NET Core container listening on port `10000`:

```bash
docker build -t uiux-maxxing .
docker run -p 10000:10000 \
  -e SUPABASE_URL="https://<your-project-ref>.supabase.co" \
  -e SUPABASE_PUBLISHABLE_KEY="<your-key>" \
  uiux-maxxing
```
