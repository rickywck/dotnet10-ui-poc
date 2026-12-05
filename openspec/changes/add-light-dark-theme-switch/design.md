# Design

## Context

See proposal.md for motivation; requirements are in `specs/color-theme/spec.md`.

Current state (observed on `master`):

- **Razor Pages** loads Bootstrap 5.3.3 CSS/JS plus `wwwroot/css/site.css` and `Pages/Shared/_Layout.cshtml.css`. Its nav bar hard-codes the light look (`navbar-light bg-white`, links `text-dark`), and the scoped CSS hard-codes `#0077cc` links and `#e5e5e5` borders.
- **Blazor Static SSR** and **Blazor WebAssembly** do **not** load Bootstrap CSS (only `app.css`), and their `MainLayout.razor` is just `<div class="app-container">@Body</div>` — there is no nav bar. Static SSR loads no `blazor.web.js` (every navigation is a full page load); the WebAssembly host loads `blazor.web.js`, so enhanced navigation and client-side `NavigationManager` navigation happen there. Its layout (server project) renders statically; only the pages in the Client project are interactive (`InteractiveWebAssembly`, `prerender: false`).
- All three stylesheets (`site.css`, `app.css` ×2) are near-identical copies with hard-coded light colours (`white`, `#f5f5f5`, `#333`, `#495057`, `#6c757d`, `#f8d7da`/`#842029`/`#f5c2c7`, `rgba(...)`) alongside a small `:root` variable set.
- No JavaScript test harness exists; the agent container cannot run a headless browser (team knowledge), so dark-mode behaviour is verified by HTML smoke tests plus a manual browser checklist.

## Goals / Non-Goals

**Goals:**
- One theme mechanism, duplicated byte-for-byte in the three apps (the repo already duplicates its CSS per app), so the side-by-side comparison stays fair.
- Works without an interactive Blazor circuit — the Razor Pages and Static SSR apps are non-interactive and the WebAssembly app's layout is static.
- Theme applied before first paint.

**Non-Goals:**
- Theming via C#/Blazor component state, cookies or server rendering of the theme.
- Visual redesign of the light theme, or adding Bootstrap CSS to the Blazor apps.
- Live reaction to OS preference changes mid-page (next load is enough, per issue).

## Decisions

1. **Theme state lives on `<html data-bs-theme="light|dark">`.** `data-bs-theme` is Bootstrap 5.3's own colour-mode attribute, so in Razor Pages Bootstrap's components (navbar, `.form-control`, etc.) follow automatically, and the apps' own CSS keys off the same attribute in all three apps. *Alternative:* a custom class (`.theme-dark`) — rejected, it would need duplicating Bootstrap's dark variables in Razor Pages.

2. **Plain JavaScript, no Blazor interop.** Each app gets an identical `theme.js` with two parts:
   - an **inline/blocking head part** (a small synchronous `<script>` in `<head>`, before the stylesheets render — inline in `_Layout.cshtml` / `App.razor`, or a non-deferred `<script src>`), which reads the saved choice (`localStorage` key `theme`, values `light`/`dark`, wrapped in `try/catch`), else `matchMedia('(prefers-color-scheme: dark)')`, and sets `data-bs-theme` on `<html>` — this is what prevents the flash;
   - a **switch part** using event delegation on `document` (`click` on `[data-theme-value]`), which sets the attribute, tries to save the choice (ignoring storage errors) and syncs `aria-pressed` on the switch buttons. Delegation keeps working when Blazor replaces DOM nodes.
   *Alternative:* a Blazor component with `IJSRuntime` — rejected: unavailable in Razor Pages and non-interactive Static SSR, and the WebAssembly layout is static.

3. **Enhanced navigation (WebAssembly app).** Blazor's enhanced navigation patches the DOM from the server response, which can reset `<html>` attributes and the switch's server-rendered `aria-pressed`. The script re-applies the theme and re-syncs the switch on `Blazor.addEventListener('enhancedload', …)` when `Blazor` is present. Because the server-rendered `<html>` has no theme attribute, the head part also runs on every full load. Static SSR has no `blazor.web.js`, so full loads cover it; do not add `blazor.web.js` there.

4. **Switch markup** (identical in all three apps, inside the top nav bar, right-aligned):
   `<div class="theme-switch" role="group" aria-label="Colour theme" hidden>` with two `<button type="button" data-theme-value="light|dark" aria-pressed="…">Light</button>` / `Dark`. Native buttons give keyboard operation (Tab, Enter/Space) and focus styles; `aria-pressed` conveys the active option; the active option is also visually distinct (filled vs. outline). The group is `hidden` in the markup and revealed by the script, so with JavaScript disabled no dead control appears (proposal Open question 4). `type="button"` keeps it from submitting any surrounding form.

5. **Blazor nav bar.** Add a minimal `<header><nav class="top-nav">` to both Blazor `MainLayout.razor` files: app name linking to `/` on the left, the switch on the right, styled in `MainLayout.razor.css` with theme tokens. In Razor Pages, keep the existing Bootstrap navbar, replace `navbar-light bg-white` with theme-neutral `bg-body-tertiary` (or token-based background), drop `text-dark` from the nav links, and add the switch after the `<ul class="navbar-nav">`.

6. **Colour tokens.** Extend each stylesheet's `:root` block into semantic tokens and replace every hard-coded colour with them; add a `[data-bs-theme="dark"]` block overriding them and set `color-scheme: light` / `dark` so native inputs, checkboxes and scrollbars follow. Light values are exactly today's colours (light look unchanged). Proposed dark values (based on Bootstrap 5.3's dark palette; measured contrast in brackets):

   | Token | Light (today) | Dark |
   |---|---|---|
   | page background | `#f5f5f5` | `#1a1d20` |
   | surface (container, dropdown, modal, inputs) | `white` | `#212529` |
   | body text | browser default / `#212529` | `#dee2e6` (11.9:1 on surface) |
   | heading text | `#333` | `#f8f9fa` |
   | label / th / muted text | `#495057` | `#adb5bd` (7.4:1 surface, 6.4:1 on hover bg) |
   | secondary text (`.dept-filter-summary`, empty state, no-matches) | `#6c757d` | `#adb5bd` |
   | border | `#dee2e6` / `#e5e5e5` | `#495057` |
   | hover / thead / readonly / detail bg | `#f8f9fa` | `#2b3035` |
   | link | `#0077cc` (RP) / default | `#6ea8fe` (6.4:1) |
   | danger text (validation messages, delete heading) | `#dc3545` | `#ea868f` (6.1:1) |
   | validation summary bg / text / border | `#f8d7da` / `#842029` / `#f5c2c7` | `#2c0b0e` / `#ea868f` / `#842029` (7.2:1) |
   | shadows / modal overlay | `rgba(0,0,0,.1)` / `.5` | `rgba(0,0,0,.5)` / `.7` |

   Filled buttons (`btn-primary` `#0d6efd`, `btn-secondary` `#6c757d`, `btn-danger` `#dc3545`, white text: 4.50 / 4.69 / 4.53:1) keep the same colours in both themes. `#blazor-error-ui` keeps its forced light scheme.

## Risks / Trade-offs

- [Enhanced navigation may drop the `<html>` attribute] → re-apply on `enhancedload`; manual checklist step navigates list → create → back in the WebAssembly app with "Dark" saved.
- [A hard-coded colour is missed in one stylesheet] → task to grep each stylesheet for literal colours after the change; only tokens and the error-UI block may remain.
- [`btn-primary` white-on-`#0d6efd` is exactly at 4.5:1] → pre-existing and passing; do not lighten it in dark mode.
- [No automated browser test possible in the agent container] → HTML smoke tests via `dotnet run` + `curl` (switch markup, head script order, `aria-*`) for Razor Pages and Static SSR; WebAssembly host's server-rendered layout can be curl-checked the same way; behavioural checks are a manual checklist in the PR.
- [Three copies of `theme.js` drift] → copies must be identical; a verification task diffs them.

## Migration Plan

Pure front-end addition; no data or API change. Rollback = revert the PR. Users with no saved choice simply see the OS-preferred theme on first load after deploy.
