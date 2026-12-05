# Proposal

## Why

All three Employee apps (Razor Pages, Blazor Static SSR, Blazor WebAssembly) always render in a fixed light appearance, regardless of the user's preference or the device's light/dark setting. Dark mode is easier on the eyes in low light and is now a standard expectation (issue #107).

## What Changes

- Add a **Light / Dark** theme switch to the top navigation bar of every page in all three apps; it shows which theme is active and is keyboard-operable with an accessible name.
- On a first visit (no saved choice) the theme follows the OS/browser `prefers-color-scheme` setting.
- An explicit choice is remembered in that browser (per app origin) and overrides the OS preference on every page and after a browser restart.
- The correct theme is applied before first paint on page load and navigation (no flash of the other theme), including after Blazor enhanced navigation.
- Every existing page and component (employee list incl. sort/filter controls, create/edit/delete forms, validation messages, buttons, nav bar, links, delete confirmation, empty/error states) gets a dark appearance that meets WCAG 2.1 AA text contrast; the light appearance stays as it is today.
- The two Blazor apps currently have **no** top navigation bar; a minimal one (app name/home link + theme switch) is added so the switch has a home — identical in placement to the Razor Pages nav bar.
- If browser storage is unavailable, the app falls back to the OS preference and the switch still works for the current page view.
- No change to list, sort, department filter, create, edit or delete behaviour; no server-side storage; no new third-party library.

## Capabilities

### New Capabilities

- `color-theme`: the user-selectable light/dark colour theme of the Employee apps — initial theme from the OS preference, the switch in the navigation bar, per-browser persistence, flash-free application, and legibility/contrast in both themes, identical across the three apps.

### Modified Capabilities

_None — there are no existing specs in `openspec/specs/` (this change also introduces the OpenSpec scaffold)._

## Impact

- **Razor Pages** (`src/EmployeeApp.RazorPages`): `Pages/Shared/_Layout.cshtml` (head script, switch in nav bar, remove hard-coded `navbar-light bg-white text-dark`), `Pages/Shared/_Layout.cshtml.css`, `wwwroot/css/site.css` (theme tokens), new `wwwroot/js/theme.js`.
- **Blazor Static SSR** (`src/EmployeeApp.BlazorStaticSSR`): `Components/App.razor` (head script), `Components/Layout/MainLayout.razor` (+ `.razor.css`) (new top nav bar with switch), `wwwroot/app.css`, new `wwwroot/theme.js`.
- **Blazor WebAssembly** (`src/EmployeeApp.BlazorSPA/EmployeeApp.BlazorSPA`): `Components/App.razor`, `Components/Layout/MainLayout.razor` (+ `.razor.css`), `wwwroot/app.css`, new `wwwroot/theme.js`. The client project's pages are unchanged apart from colours coming from shared CSS tokens.
- No changes to `EmployeeCore.Shared`, the REST API, data files or routes. No new dependencies.
- `README.md`: short note on the theme switch.

## Open questions

Non-blocking — each has a chosen default the Developer will follow unless a reviewer says otherwise:

1. **Navigation bar in the Blazor apps.** Neither Blazor app has a top nav bar today, but AC 1 places the switch there. *Default:* add a minimal top nav bar (app name linking to `/` on the left, theme switch on the right) to both Blazor layouts. Alternative: place the switch in each page's header row instead.
2. **Form of the switch.** *Default:* a two-option segmented control ("Light" | "Dark", buttons with `aria-pressed`, grouped with the accessible name "Colour theme"). Alternative: a single toggle button whose label shows the current theme.
3. **Bootstrap in the Blazor apps.** The issue notes Bootstrap 5.3.3 is bundled, but only Razor Pages actually loads it; the Blazor apps use their own `app.css`. *Default:* do not add Bootstrap CSS to the Blazor apps — theme all three via the apps' own CSS custom properties keyed on `data-bs-theme` (which also drives Bootstrap's own dark mode in Razor Pages). Alternative: load Bootstrap in the Blazor apps too (changes their current look).
4. **JavaScript disabled.** The switch and persistence need client script; Razor Pages and Static SSR otherwise work without it. *Default:* without JavaScript the app renders in Light and the switch is hidden (it is revealed by the script), so no dead control is shown.
5. **Live OS preference change.** The issue asks only that the *next page load* reflects a changed OS preference. *Default:* no live update mid-page; next load picks it up.
