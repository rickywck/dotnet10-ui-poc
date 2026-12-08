# Tasks

## 1. Error heading style (all three apps)

- [ ] 1.1 Add `.error-heading { color: var(--danger-text); }` to Razor Pages `wwwroot/css/site.css` and to `wwwroot/app.css` in Blazor Static SSR and Blazor WebAssembly, with the same wording in all three. Verify: the rule is present in all three files and the token blocks are unchanged (`git diff` touches no token line).
- [ ] 1.2 Razor Pages `Pages/Error.cshtml`: replace `class="text-danger"` on the `<h1>` and `<h2>` with `class="error-heading"`. Leave the wording unchanged. Verify: `curl` of `/Error` shows both headings with `class="error-heading"` and the same text as before.
- [ ] 1.3 Blazor Static SSR `Components/Pages/Error.razor`: use `class="error-heading"` on the `<h1>`/`<h2>` and wrap the page markup (apart from `<PageTitle>` and `@code`) in `<div class="container">`. Verify: `curl` of `/Error` shows the headings inside `<div class="container">`, with unchanged text.
- [ ] 1.4 Blazor WebAssembly host `EmployeeApp.BlazorSPA/Components/Pages/Error.razor`: the same change as 1.3. Verify: `curl` of `/Error` on the WASM host shows the same structure as in 1.3.

## 2. Remove theme-unaware template colours

- [ ] 2.1 Delete `Components/Layout/MainLayout.razor.css` in Blazor Static SSR and in Blazor WebAssembly (host project). Verify: `dotnet build EmployeeAppDemo.slnx` succeeds.
- [ ] 2.2 Delete the unused `Components/Layout/ReconnectModal.razor`, `ReconnectModal.razor.css` and `ReconnectModal.razor.js` in Blazor Static SSR. Verify: `grep -rn ReconnectModal src` finds nothing (outside `bin`/`obj`) and the build succeeds.
- [ ] 2.3 Razor Pages: move the `--layout-*` declarations from `Pages/Shared/_Layout.cshtml.css` into a separate, commented `:root` / `[data-bs-theme="dark"]` layout-token pair in `wwwroot/css/site.css`, directly after the shared token blocks and with identical values. Then delete the `header, footer` token blocks from `_Layout.cshtml.css`. Verify: the shared token blocks are still byte-identical across the three apps (diff the first token blocks), and the nav/footer link, rule and shadow colours are unchanged in both themes.
- [ ] 2.4 Run the grep check from design.md Decision 5. Verify: every hit is a custom-property declaration inside a `:root` or `[data-bs-theme="dark"]` block.

## 3. Verification

- [ ] 3.1 Run `dotnet build EmployeeAppDemo.slnx` and `dotnet test EmployeeAppDemo.slnx`. Verify: both pass.
- [ ] 3.2 Smoke-test each app with `ASPNETCORE_ENVIRONMENT=Production` (or by requesting `/Error`) and curl `/`, `/Error` and the create, edit and delete pages. Verify: every page returns HTTP 200 (or its previous status), the list and forms render as before, and the error headings carry `error-heading`.
- [ ] 3.3 Contrast check: confirm from the stylesheets which background sits behind the error headings in each app and theme: Light `--surface-bg` white with `#dc3545` (4.53:1), Dark `--surface-bg` `#212529` with `#ea868f` (6.10:1). Verify: both are at least 4.5:1, and the colours are the same in all three apps.
- [ ] 3.4 Manual browser check, a human pre-merge step since agent containers have no browser:
  - In each app, open `/Error` in Light and Dark and switch the theme on that page. The headings turn red in the active theme without a reload.
  - Razor Pages Light looks the same as before.
  - With JavaScript disabled, the headings are red in Light.
  - The list (sort/filter), create, edit, delete and the nav bar with its theme switch look the same as before in both themes.
