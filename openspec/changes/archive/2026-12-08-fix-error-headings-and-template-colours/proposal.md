# Proposal

## Why

The light/dark theme switch (#107) left two gaps (issue #109). The red "Error." headings on the error page are only about 3.4:1 against the dark background in Razor Pages (WCAG AA needs 4.5:1), and in both Blazor apps they are not red at all, because those apps do not load Bootstrap's `text-danger`. In addition, stylesheets from the project templates still hold hard-coded colours that ignore the theme. These rules are dormant today, but they break the #107 rule that every UI colour comes from the light/dark colour tokens.

## What Changes

- The error page's "Error." heading and its sub-heading are red in all three apps, in both themes. They use the existing danger text token (light `#dc3545`, dark `#ea868f`), so they are identical across the apps, meet 4.5:1 and follow the theme switch live.
- In the two Blazor apps the error page content sits on the same surface panel as the other pages (white in Light, `#212529` in Dark), as it already does in Razor Pages. On the plain page background (`#f5f5f5`), `#dc3545` reaches only 4.15:1.
- Dead template stylesheets with literal colours are removed: `Components/Layout/MainLayout.razor.css` in both Blazor apps, and the unused Static SSR `ReconnectModal` component (`.razor`, `.razor.css`, `.razor.js`). None of them has any visible effect today.
- After the change, no stylesheet under `src/` (except `wwwroot/lib/`) contains a literal colour outside the light/dark colour-token definitions.
- No other page changes in either theme. The error wording, the error handling and the theme switch stay as they are.

## Capabilities

### New Capabilities

_None._

### Modified Capabilities

- `color-theme`: adds requirements for the error page headings (red, readable, identical, live theme change) and for theme-token-only colours in the apps' own stylesheets.

## Impact

- **Razor Pages**: `Pages/Error.cshtml`, `wwwroot/css/site.css`.
- **Blazor Static SSR**: `Components/Pages/Error.razor`, `wwwroot/app.css`. `Components/Layout/MainLayout.razor.css` and `Components/Layout/ReconnectModal.razor(.css/.js)` are deleted.
- **Blazor WebAssembly host**: `Components/Pages/Error.razor`, `wwwroot/app.css`. `Components/Layout/MainLayout.razor.css` is deleted.
- No new dependencies, no API, data or behaviour changes. Bootstrap under `wwwroot/lib` is untouched.

## Open questions

_Resolved 2026-12-08: the requester accepted all three defaults below; the implementation follows them._

1. **Surface panel on the Blazor error page.** Because of the 4.5:1 rule, the same red as in Razor Pages Light (`#dc3545`) needs the white surface panel; the plain grey page background gives only 4.15:1. Options: (a) wrap the Blazor error page content in the same `.container` panel the other pages use, so it matches Razor Pages; (b) use a darker light-theme red in all apps, which conflicts with "Razor Pages Light looks as today"; (c) use a darker red only in Blazor, which conflicts with "identical across the apps". **Default: (a).** The wording does not change, but the page now sits on the panel.
2. **Remove or re-token the dormant template styles?** Options: (a) delete both `MainLayout.razor.css` files and the unused Static SSR `ReconnectModal` component; (b) keep them and replace every literal with new colour tokens, which adds sidebar, top-row, error-bar and reconnect tokens to the shared token blocks. **Default: (a).** Nothing renders these rules, wiring them up is out of scope, and (b) would grow the token blocks with colours no page uses.
3. **Which token definitions are allowed to hold literal colours?** The Razor Pages `_Layout.cshtml.css` defines its header/footer tokens on `header, footer` and `[data-bs-theme="dark"] header, [data-bs-theme="dark"] footer`, not on `:root`. **Default:** count any custom property (`--*`) declared in a light/dark token rule as a token definition. That file is allowed as it is, and the grep check skips custom-property declarations. CSS keywords that are not literal colours (`currentColor`, `CanvasText` as the system fallback in the `color:` chain) are also allowed.
