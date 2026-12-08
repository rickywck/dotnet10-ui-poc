# Design

## Context

- Each app defines identical `:root` / `[data-bs-theme="dark"]` colour-token blocks at the top of `site.css` (Razor Pages) and both `app.css` files. The danger text token `--danger-text` is already there: light `#dc3545`, dark `#ea868f`.
- All three error pages mark both headings with Bootstrap's `text-danger`. In Razor Pages, Bootstrap sets that class with `!important` and does not adapt it to dark mode: `#dc3545` on the dark surface `#212529` reaches 3.41:1. Neither Blazor app loads Bootstrap, so the class has no effect there.
- Razor Pages renders every page, including the error page, inside the `.container` surface panel (`--surface-bg`: white / `#212529`). The Blazor error pages render directly in `.app-container` on `--page-bg` (`#f5f5f5` / `#1a1d20`).
- Measured contrast: `#dc3545` on white 4.53, on `#f5f5f5` 4.15. `#ea868f` on `#212529` 6.10, on `#1a1d20` 6.69.
- Neither Blazor `App.razor` links the scoped CSS bundle, so `MainLayout.razor.css` (`.sidebar`, `.top-row`, `#blazor-error-ui`) has no effect today. Its nav bar styles already moved to `app.css` in #108. The Static SSR `ReconnectModal` component is not referenced by any page or layout.

## Goals / Non-Goals

**Goals:** error headings on the existing danger token with the same markup in all three apps; stylesheets free of literal colours outside token definitions; no visible change elsewhere.

**Non-Goals:** new colour tokens, changes to the token blocks, the theme switch or `theme.js`; linking the scoped CSS bundle; adding a reconnect UI or a Blazor error bar.

## Decisions

1. **App-owned heading class instead of `text-danger`.** Replace `class="text-danger"` on the error `<h1>`/`<h2>` with `class="error-heading"` in all three error pages. Add one identical rule, `.error-heading { color: var(--danger-text); }`, to `site.css` and both `app.css` files, next to the other text-colour rules, not inside the token blocks.
   *Alternatives:* overriding `.text-danger` in `site.css` needs `!important` to beat Bootstrap and leaves the Blazor apps relying on a Bootstrap class name they do not load. Using Bootstrap's `--bs-danger-text-emphasis` exists only in Razor Pages. A shared app class gives identical markup and CSS in all three apps, and because the colour is a token, it follows `data-bs-theme` live.
2. **Blazor error content on the surface panel.** Wrap the body of both Blazor `Error.razor` pages (headings through the last paragraph) in `<div class="container">…</div>`, the same panel the list and form pages use. Only then does `#dc3545` reach 4.5:1 in Light while matching Razor Pages exactly. The wording and element order stay the same. See proposal Open question 1.
3. **Delete the dormant template files instead of re-tokening them.** Delete `Components/Layout/MainLayout.razor.css` in both Blazor apps and `Components/Layout/ReconnectModal.razor`, `.razor.css` and `.razor.js` in Static SSR. Their rules target elements no layout renders, so deleting them changes nothing visible and keeps the shared token blocks free of unused colours. See proposal Open question 2. If the WebAssembly host project ends up with no `*.razor.css`, its scoped bundle simply is not generated, which is harmless because nothing links it.
4. **Literal-colour check.** Treat a custom property (`--*`) in a light/dark token rule as a token definition. That includes the `header, footer` token rules in `_Layout.cshtml.css`. The verification grep over app-owned `.css` files (excluding `wwwroot/lib`, `bin`, `obj`) ignores those lines and must find no hex, `rgb(`/`rgba(`, `hsl(`/`hsla(` or named-colour value. `white-space` and other non-colour words must not count as matches. `currentColor` and the `CanvasText` system fallback are keywords, not literals.

## Risks / Trade-offs

- [The wrapping `.container` adds the panel's padding, rounded corners and shadow to the Blazor error page] → That is intended, to match Razor Pages. The text and its order are unchanged.
- [A future template update could reintroduce `MainLayout.razor.css`] → The literal-colour grep in the tasks catches it during review.
- [Browser checks cannot run in the agent container] → Contrast values are computed from the token hex values (see Context). Visual checks in both themes stay as human pre-merge tasks.
