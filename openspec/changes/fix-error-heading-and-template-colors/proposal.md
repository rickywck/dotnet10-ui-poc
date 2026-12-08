# Proposal

## Why

The light/dark theme switch (#107, capability `color-theme`) left two gaps (issue #109). The error pages' "Error." headings are red but only ~3.4:1 against the dark background in Razor Pages. In both Blazor apps they are not red at all, because those apps don't load Bootstrap and so ignore `text-danger`. Also, template stylesheets still hold hard-coded, theme-unaware colours. These rules currently have no visible effect, but they break the rule that UI colours come from the light/dark tokens.

## What Changes

- The error page's "Error." heading and its sub-heading are shown in red in all three apps (Razor Pages, Blazor Static SSR, Blazor WebAssembly). They use the existing danger-text colour token: `#dc3545` in Light and `#ea868f` in Dark. That colour meets 4.5:1 contrast in both themes, is identical across the apps and follows the theme switch live.
- In the Blazor apps, the error page content sits on the same surface card (`.container`) as every other Blazor page, and as the Razor Pages error page already does. This is needed so the Light red reaches 4.5:1 (see Open questions, Q1).
- Every literal colour leaves the apps' own stylesheets (everything under `src/` except `wwwroot/lib/`), except in the `:root` and `[data-bs-theme="dark"]` colour-token blocks:
  - The dead template stylesheets/components are removed: `Components/Layout/MainLayout.razor.css` in both Blazor apps, and `ReconnectModal.razor` / `.razor.css` / `.razor.js` in Blazor Static SSR. Nothing renders them today.
  - The Razor Pages layout colour tokens, which today sit in a `header, footer { … }` block in `_Layout.cshtml.css`, move into `:root` / `[data-bs-theme="dark"]` token blocks with unchanged values.
- No change to wording, error handling, the theme switch, Bootstrap files or any other page's appearance.

## Capabilities

### New Capabilities
- (none)

### Modified Capabilities
- `color-theme`: adds requirements for red, theme-aware, contrast-compliant error page headings that are identical across the apps, and for all app stylesheet colours coming from the light/dark colour tokens.

## Impact

- `src/EmployeeApp.RazorPages`: `Pages/Error.cshtml`, `wwwroot/css/site.css`, `Pages/Shared/_Layout.cshtml.css`.
- `src/EmployeeApp.BlazorStaticSSR`: `Components/Pages/Error.razor`, `wwwroot/app.css`. Removes `Components/Layout/MainLayout.razor.css` and `Components/Layout/ReconnectModal.razor(.css/.js)`.
- `src/EmployeeApp.BlazorSPA/EmployeeApp.BlazorSPA`: `Components/Pages/Error.razor`, `wwwroot/app.css`. Removes `Components/Layout/MainLayout.razor.css`.
- No new dependencies, no API or data changes, and no change to unit tests.

## Open questions

Each question has a default that the spec already uses. Answer in one line on the PR if you want something else.

1. **Blazor error page background (Light).** The Blazor error page content sits directly on the grey page background (`#f5f5f5`). There, the required Light red `#dc3545` reaches only 4.15:1, which fails criterion 2. Razor Pages shows the same content on a white card, where it reaches 4.53:1.
   - **Default:** put the Blazor error content in the same white `.container` card the other Blazor pages and the Razor Pages error page use. This changes the Blazor error page's background from grey to white, so all three apps match.
   - **Alternative:** use a darker Light red, such as `#b02a37`, in all three apps. That would break criterion 4, which keeps the Razor Pages Light headings unchanged.
2. **Razor Pages layout tokens.** The header/footer colour tokens in `_Layout.cshtml.css` are defined in a `header, footer` block, not in `:root` / `[data-bs-theme="dark"]` as criterion 6 asks.
   - **Default:** move them, with unchanged values, into a separate pair of `:root` / `[data-bs-theme="dark"]` blocks in Razor Pages `site.css`, labelled as layout tokens. The shared token blocks stay identical across the three apps.
   - **Alternative:** treat the `header, footer` block as an allowed token block and leave it alone.
3. **Dead template files.**
   - **Default:** delete `MainLayout.razor.css` (both Blazor apps) and the unused Static SSR `ReconnectModal` component (`.razor`, `.razor.css`, `.razor.js`). Nothing renders them.
   - **Alternative:** keep them and replace their colours with tokens.
4. **Non-literal colour keywords.**
   - **Default:** `currentColor`, `inherit` and the CSS system colour `CanvasText` (the theme-following fallback in the `body` rule) do not count as literal colours under criterion 6, and they stay.
