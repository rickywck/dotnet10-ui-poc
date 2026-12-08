# Design

## Context

See proposal.md (Why). Current state relevant to the approach:

- All three apps define identical `:root` / `[data-bs-theme="dark"]` token blocks: Razor Pages in `wwwroot/css/site.css`, the Blazor apps in `wwwroot/app.css`. They include `--danger-text`, which is `#dc3545` in Light and `#ea868f` in Dark. `theme.js` sets `data-bs-theme` on `<html>`.
- The error pages use `class="text-danger"` on `<h1>`/`<h2>`. In Razor Pages, Bootstrap's `.text-danger` is `color: rgba(var(--bs-danger-rgb), …) !important`, which stays `#dc3545` in Dark. The Blazor apps don't load Bootstrap, so `text-danger` does nothing there.
- Backgrounds behind the headings:
  - Razor Pages: content sits in `.container`, which uses `--surface-bg` (white / `#212529`).
  - Blazor apps: `Error.razor` renders straight into `.app-container`, with no background of its own, so `--page-bg` (`#f5f5f5` / `#1a1d20`) shows through. Every other Blazor page wraps its content in `.container`.
- Contrast ratios:

  | Colour | White | `#f5f5f5` | `#212529` | `#1a1d20` |
  |---|---|---|---|---|
  | `#dc3545` | 4.53 | 4.15 | 3.41 | – |
  | `#ea868f` | – | – | 6.10 | 6.69 |

- Literal colours outside the token blocks today:
  - `MainLayout.razor.css` (both Blazor apps).
  - `ReconnectModal.razor.css` (Static SSR).
  - The `header, footer { --layout-*: … }` and `[data-bs-theme="dark"] header, … footer` blocks in Razor Pages `Pages/Shared/_Layout.cshtml.css`.

  `site.css` and both `app.css` files are already clean outside their token blocks. `CanvasText` (in the `body` fallback) and `currentColor` are not literal colours.
- The Blazor `App.razor` files link only `app.css`, not the scoped `<App>.styles.css` bundle. `ReconnectModal` is not referenced by any component; its `.razor.js` is referenced only by `ReconnectModal.razor` itself.

## Goals / Non-Goals

**Goals:**
- One shared, token-based rule for the error headings, identical in all three stylesheets.
- No literal colours outside the token blocks, enforced by a grep check.

**Non-Goals:**
- Linking the Blazor scoped CSS bundle, or adding a Blazor reconnect UI or error bar.
- Restyling anything except the error page headings and the Blazor error page surface.

## Decisions

1. **New app class instead of `text-danger`.**
   - In each `Error.cshtml` / `Error.razor`, replace `class="text-danger"` on the `<h1>` and `<h2>` with `class="error-heading"`.
   - Add the same rule `.error-heading { color: var(--danger-text); }` to `site.css` and both `app.css` files.
   - Why: it avoids fighting Bootstrap's `!important` in Razor Pages, works without Bootstrap in Blazor, and follows the theme through the existing token.
   - Alternative considered: redefine `.text-danger` in the app stylesheets. This needs `!important` in Razor Pages and changes a Bootstrap utility everywhere. Rejected.
2. **Blazor error content inside `.container`.**
   - Wrap the existing markup of both Blazor `Error.razor` pages, apart from `<PageTitle>` and `@code`, in `<div class="container">`.
   - This gives the headings the `--surface-bg` card: 4.53:1 in Light and 6.10:1 in Dark. The page then matches Razor Pages and the other Blazor pages. Wording and handling stay the same.
   - Alternative considered: a darker Light red. That would break "Razor Pages Light unchanged". See proposal Open question 1.
3. **Delete dead template files.**
   - Remove `MainLayout.razor.css` (both Blazor apps) and `ReconnectModal.razor`, `.razor.css` and `.razor.js` (Static SSR).
   - Nothing renders them, and the scoped bundle isn't linked, so there is no visible change. Re-tokenising them would keep unused code alive.
   - Alternative considered: re-tokenise them. Rejected (Open question 3).
4. **Razor Pages layout tokens to `:root`.**
   - Move the `--layout-*` declarations, with the same values, into a separate pair of `:root` / `[data-bs-theme="dark"]` blocks in Razor Pages `site.css`, placed directly after the shared token blocks. Add a comment marking them as layout tokens for Razor Pages only.
   - Remove the `header, footer` token blocks from `_Layout.cshtml.css`. Its rules keep using `var(--layout-*)`.
   - The shared token blocks stay identical across the three apps.
   - Effect: the tokens' scope widens from header/footer to the document. They are used only by `_Layout.cshtml.css` rules, which are scope-attributed to layout elements, so the computed colours stay the same.
   - Alternative considered: put the blocks in `_Layout.cshtml.css` itself. Scoped-CSS rewriting turns `:root` into `:root[b-…]`, which is fragile. Rejected.
5. **Grep check (criterion 6).** Run this from the repo root:
   ```sh
   grep -rnEi --include='*.css' --exclude-dir=lib --exclude-dir=bin --exclude-dir=obj \
     '#[0-9a-f]{3,8}\b|(rgb|hsl)a?\(|:\s*[^;]*\b(white|black|red|lightyellow|gray|grey|silver|blue|green|yellow|orange|purple|pink|brown)\b' src
   ```
   Every hit must be a `--token:` declaration inside a `:root` or `[data-bs-theme="dark"]` block. `white-space` does not match because the named-colour part requires a value position.

## Risks / Trade-offs

- [Risk] The Blazor error page background changes from grey to a white or dark card. → This is intended so the page matches Razor Pages and the other Blazor pages. It is recorded as Open question 1 for the human to confirm.
- [Risk] Deleting `ReconnectModal` removes a template the team may want later. → It is recoverable from git history, and wiring it up is out of scope.
- [Risk] The error page can't be seen in Development by default. → Verify with `ASPNETCORE_ENVIRONMENT=Production`, or by requesting `/Error` directly.
- [Risk] Agent containers have no browser, so visual and contrast checks rely on computed values plus curl of the rendered HTML. → The browser comparison is listed as a manual human pre-merge check.
