## ADDED Requirements

### Requirement: Error page headings in both themes
In each of the three apps, the error page's "Error." heading and its sub-heading SHALL be shown in red in both the Light and the Dark theme, with a text/background contrast ratio of at least 4.5:1. The colour per theme SHALL be identical in all three apps: `#dc3545` in Light and `#ea868f` in Dark. The error page's wording and error handling SHALL NOT change.

#### Scenario: Light theme headings
- **GIVEN** the Light theme is active in any of the three apps
- **WHEN** the error page is shown (via the exception handler outside Development, or by requesting `/Error`)
- **THEN** the "Error." heading and the sub-heading are shown in `#dc3545`, each with a contrast ratio of at least 4.5:1 against the background directly behind it

#### Scenario: Dark theme headings
- **GIVEN** the Dark theme is active in any of the three apps
- **WHEN** the error page is shown
- **THEN** the "Error." heading and the sub-heading are shown in `#ea868f`, each with a contrast ratio of at least 4.5:1 against the background directly behind it

#### Scenario: Identical across the apps
- **GIVEN** the same theme in all three apps
- **WHEN** the user compares the three error pages side by side
- **THEN** the headings have the same colour in every app

#### Scenario: Razor Pages Light unchanged
- **GIVEN** the Light theme in the Razor Pages app
- **WHEN** the error page is shown
- **THEN** the headings look exactly as they did before this change

#### Scenario: Theme switch on the error page
- **GIVEN** the error page is shown in one theme
- **WHEN** the user selects the other theme with the theme switch
- **THEN** the heading colour changes to that theme's red together with the rest of the page, with no reload beyond what the switch already does

#### Scenario: JavaScript disabled
- **GIVEN** JavaScript is disabled, so the page renders in the Light theme
- **WHEN** the error page is shown
- **THEN** the headings are shown in the Light red with a contrast ratio of at least 4.5:1

### Requirement: Theme-aware app stylesheets
No stylesheet owned by the apps SHALL contain a literal colour value outside the `:root` and `[data-bs-theme="dark"]` colour-token blocks. Every other colour SHALL come from a colour token. This cleanup SHALL NOT change anything that is currently rendered.

#### Scenario: Which stylesheets and values count
- **GIVEN** every `.css` file under `src/`, including component-scoped `*.razor.css` / `*.cshtml.css`, but not files under `wwwroot/lib/`
- **WHEN** they are checked for literal colours
- **THEN** hex values, `rgb()`/`rgba()`/`hsl()`/`hsla()` and named colours (such as `white` or `lightyellow`) count as literal colours, and `currentColor`, `inherit` and CSS system colours such as `CanvasText` do not

#### Scenario: Grep finds no stray literal colours
- **WHEN** the app stylesheets are searched for hex, `rgb(`/`rgba(`/`hsl(`/`hsla(` and named colour values
- **THEN** every match is a custom-property declaration inside a `:root` or `[data-bs-theme="dark"]` block

#### Scenario: Removed template items not referenced
- **GIVEN** unused template stylesheets or components were removed
- **WHEN** the solution is built and every app is run
- **THEN** the build succeeds and no page, component or asset reference points at a removed item

#### Scenario: Other pages unchanged
- **GIVEN** either theme in any of the three apps
- **WHEN** the user opens the employee list (including sort and department filter), the create, edit and delete pages, and uses the navigation bar with its theme switch
- **THEN** every page looks and behaves exactly as before this change
