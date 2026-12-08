# Tasks

## 1. Error page headings

- [x] 1.1 Add `.error-heading { color: var(--danger-text); }` identically to `src/EmployeeApp.RazorPages/wwwroot/css/site.css`, `src/EmployeeApp.BlazorStaticSSR/wwwroot/app.css` and `src/EmployeeApp.BlazorSPA/EmployeeApp.BlazorSPA/wwwroot/app.css`, outside the token blocks. Verify with `grep -n 'error-heading' -A2` that the three rules match and that the token blocks are unchanged (`git diff` shows no change in them).
- [x] 1.2 In `src/EmployeeApp.RazorPages/Pages/Error.cshtml`, replace `text-danger` with `error-heading` on the `<h1>` and `<h2>`. Verify by requesting `/Error` from the running app (`dotnet run`, curl) that both headings carry `class="error-heading"` and the text is unchanged.
- [x] 1.3 In `src/EmployeeApp.BlazorStaticSSR/Components/Pages/Error.razor`, replace `text-danger` with `error-heading` and wrap the page body (headings through the last paragraph) in `<div class="container">`. Verify by curling `/Error` that the headings are inside a `.container` element and carry `error-heading`, with the text unchanged.
- [x] 1.4 Make the same change as 1.3 in `src/EmployeeApp.BlazorSPA/EmployeeApp.BlazorSPA/Components/Pages/Error.razor`. Verify with the same curl check against the WebAssembly host.

## 2. Remove dormant template colours

- [x] 2.1 Delete `src/EmployeeApp.BlazorStaticSSR/Components/Layout/MainLayout.razor.css` and `src/EmployeeApp.BlazorSPA/EmployeeApp.BlazorSPA/Components/Layout/MainLayout.razor.css`. Verify with `dotnet build EmployeeAppDemo.slnx` that both apps build.
- [x] 2.2 Delete the unused Static SSR component `src/EmployeeApp.BlazorStaticSSR/Components/Layout/ReconnectModal.razor`, `.razor.css` and `.razor.js`. Verify that `grep -rn ReconnectModal src` finds nothing and that the build succeeds.
- [x] 2.3 Run the literal-colour check over every `.css` file under `src/` except `wwwroot/lib`, `bin` and `obj`. Skip custom-property (`--*`) declarations and match hex, `rgb(`, `rgba(`, `hsl(`, `hsla(` and named colour values (not `white-space`). Verify that it reports no match.

## 3. Integration checks

- [ ] 3.1 Run `dotnet build EmployeeAppDemo.slnx` and `dotnet test EmployeeAppDemo.slnx`. Verify that both pass.
- [ ] 3.2 Smoke-test Razor Pages and Blazor Static SSR with `dotnet run` and curl. Verify that the list (with sort and filter query), create, edit and delete pages render the same HTML as on `master` (no diff).
- [ ] 3.3 Manual browser check (human, pre-merge): in each app, open `/Error` in Light and in Dark and switch the theme on the page. Verify that the headings are red (`#dc3545` Light, `#ea868f` Dark), identical across the apps and update live. Then verify that the list, forms and nav bar look as before in both themes.
