# Tasks

## 1. Shared theme script

- [x] 1.1 Write `theme.js` per design.md Decision 2–3 (resolve saved choice → OS preference, set `data-bs-theme` on `<html>`, `try/catch` around `localStorage`, delegated click handler on `[data-theme-value]`, `aria-pressed` sync, reveal the `hidden` switch group, `enhancedload` re-apply when `Blazor` exists) and place identical copies at `src/EmployeeApp.RazorPages/wwwroot/js/theme.js`, `src/EmployeeApp.BlazorStaticSSR/wwwroot/theme.js` and `src/EmployeeApp.BlazorSPA/EmployeeApp.BlazorSPA/wwwroot/theme.js`; verify the three files are byte-identical (`diff`)

## 2. Razor Pages

- [x] 2.1 In `Pages/Shared/_Layout.cshtml` load the theme script synchronously in `<head>` before the stylesheets, add the switch (design.md Decision 4) to the nav bar, replace `navbar-light bg-white` and the nav links' `text-dark` with theme-neutral styling; verify with `dotnet run` + `curl` that every page (`/`, `/Create`, `/Edit/1`, `/Delete/1`) contains the head script before the first `<link rel="stylesheet">` and the switch with `role="group"`, `aria-label="Colour theme"` and two `aria-pressed` buttons
- [x] 2.2 Replace hard-coded colours in `wwwroot/css/site.css` and `Pages/Shared/_Layout.cshtml.css` with the tokens of design.md Decision 6, add the `[data-bs-theme="dark"]` overrides and `color-scheme`; verify by grepping both files that no literal colour remains outside the token blocks, and that the light token values equal today's colours
- [ ] 2.3 Manually check Razor Pages in a browser against the spec scenarios (switch toggles instantly, saved across reload/restart, OS default with storage cleared, no flash on reload and after create/edit/delete redirects, sort/filter/CRUD unchanged, keyboard + screen-reader name, DevTools contrast ≥ 4.5:1 in dark for table, filter dropdown, forms, validation summary/messages, links, nav) and record the result in the PR

## 3. Blazor Static SSR

- [x] 3.1 In `Components/App.razor` load the theme script synchronously in `<head>` before `app.css`; in `Components/Layout/MainLayout.razor` (+ `MainLayout.razor.css`) add the top nav bar with the app name linking to `/` and the switch (design.md Decision 4–5); do not add `blazor.web.js`; verify with `dotnet run` + `curl` that `/`, `/create`, `/edit/1`, `/delete/1` contain the head script before the stylesheet, the nav bar and the switch markup
- [x] 3.2 Tokenise `wwwroot/app.css` exactly as in 2.2 (incl. `.delete-confirmation`, `.employee-details`, `.employee-detail-view`, `.detail-row`) and add the dark overrides; verify by grep that no literal colour remains outside the token blocks
- [ ] 3.3 Manually check the Static SSR app with the same checklist as 2.3 (create/edit/delete POSTs are a known pre-existing HTTP 400 defect — only check those pages render themed) and record the result in the PR

## 4. Blazor WebAssembly

- [ ] 4.1 In `EmployeeApp.BlazorSPA/Components/App.razor` load the theme script synchronously in `<head>` before `app.css`; in `Components/Layout/MainLayout.razor` (+ `.razor.css`) add the same nav bar and switch as 3.1; verify with `dotnet run` + `curl` that the server-rendered `/` and `/create` contain the head script, the nav bar and the switch markup
- [ ] 4.2 Tokenise `wwwroot/app.css` as in 2.2 (incl. `.modal-overlay`, `.modal-content`, `.validation-message`, `.btn:disabled`) and add the dark overrides; verify by grep that no literal colour remains outside the token blocks
- [ ] 4.3 Manually check the WebAssembly app with the checklist of 2.3, additionally: with "Dark" saved, navigate list → create → cancel → edit → save and confirm no light flash and the switch stays "Dark" (enhanced/client-side navigation); record the result in the PR

## 5. Cross-app integration

- [ ] 5.1 Confirm the three apps' switch markup, labels, accessible name and dark token values are identical (diff the switch markup and the `:root` / `[data-bs-theme="dark"]` blocks across the three stylesheets) and that `dotnet build EmployeeAppDemo.slnx` and `dotnet test EmployeeAppDemo.slnx` pass
- [ ] 5.2 Add a short "Light / dark theme" note to `README.md` (switch location, OS default, per-browser memory) and verify it renders in the GitHub preview

## Workflow follow-up

- Archive the change after the Code Reviewer sets `ready-to-merge`.
