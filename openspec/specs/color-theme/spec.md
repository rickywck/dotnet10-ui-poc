# color-theme Specification

## Purpose

Lets users view the Employee apps in a light or a dark colour theme, starting from their device's preference and remembering their explicit choice per browser, with identical behaviour in the Razor Pages, Blazor Static SSR and Blazor WebAssembly apps.

## Requirements

### Requirement: Theme switch in the navigation bar
Each of the three apps SHALL show a theme switch offering exactly two options, **Light** and **Dark**, in a top navigation bar on every page, and the switch SHALL indicate which theme is currently active.

#### Scenario: Switch visible on every page
- **GIVEN** any of the three apps
- **WHEN** the user opens the employee list, the create page, an edit page or a delete page
- **THEN** a top navigation bar is shown containing a theme switch with the options "Light" and "Dark"

#### Scenario: Active theme indicated
- **GIVEN** the page is shown in the dark theme
- **WHEN** the user looks at the switch (or an assistive technology reads it)
- **THEN** the "Dark" option is shown and exposed as selected/pressed and the "Light" option as not selected

#### Scenario: No other options
- **WHEN** the user inspects the switch
- **THEN** it offers only "Light" and "Dark" — no "System/Auto" or other theme

### Requirement: Immediate theme change
Selecting an option of the switch SHALL apply that theme to the whole page at once, without the user reloading the page and without losing page state.

#### Scenario: Switch to dark
- **GIVEN** the page is shown in the light theme
- **WHEN** the user selects "Dark"
- **THEN** the whole page (navigation bar, content, table, forms, buttons) turns dark immediately and the switch shows "Dark" as active

#### Scenario: Switch back to light
- **GIVEN** the page is shown in the dark theme
- **WHEN** the user selects "Light"
- **THEN** the whole page returns to the light appearance immediately and the switch shows "Light" as active

#### Scenario: Unsaved form input kept
- **GIVEN** the user has typed into the create or edit form without submitting
- **WHEN** the user changes the theme
- **THEN** the typed values, the current sort and the current department filter are unchanged

### Requirement: Initial theme from the OS preference
When no explicit choice is saved in the browser, the app SHALL use the dark theme if the OS/browser prefers a dark colour scheme, and the light theme otherwise.

#### Scenario: First visit with dark OS preference
- **GIVEN** no saved theme choice and the browser reports `prefers-color-scheme: dark`
- **WHEN** the user opens any page
- **THEN** the page is shown in the dark theme and the switch shows "Dark" as active

#### Scenario: First visit with light or no OS preference
- **GIVEN** no saved theme choice and the browser reports `prefers-color-scheme: light` or no preference
- **WHEN** the user opens any page
- **THEN** the page is shown in the light theme and the switch shows "Light" as active

#### Scenario: OS preference changes without a saved choice
- **GIVEN** no saved theme choice and the OS preference was light
- **WHEN** the user changes the OS preference to dark and then loads or navigates to a page
- **THEN** that page is shown in the dark theme

### Requirement: Remembered theme choice
After the user selects a theme, the app SHALL save that choice in the browser for the app's origin and SHALL apply it on every page, across reloads and browser restarts, in preference to the OS setting. Nothing is stored on the server.

#### Scenario: Choice applies on other pages
- **GIVEN** the user selected "Dark" on the employee list
- **WHEN** the user navigates to the create, edit or delete page, or back to the list
- **THEN** each page is shown in the dark theme

#### Scenario: Choice survives browser restart
- **GIVEN** the user selected "Light" while the OS prefers dark
- **WHEN** the user closes and reopens the browser and opens the app again
- **THEN** the app is shown in the light theme

#### Scenario: Choice is per app origin
- **GIVEN** the user selected "Dark" in one of the three apps
- **WHEN** the user opens another of the three apps (different port/origin) with no saved choice there
- **THEN** that app follows its own default (the OS preference)

### Requirement: Storage unavailable fallback
If browser storage cannot be read or written, the app SHALL keep working: the initial theme follows the OS preference, and the switch still changes the theme for the current page view without any error shown to the user.

#### Scenario: Storage blocked
- **GIVEN** the browser blocks access to storage
- **WHEN** the user opens a page and selects the other theme
- **THEN** the page uses the OS-preferred theme on load, switches to the selected theme for the current view, and no error is shown

### Requirement: Flash-free theme application
The active theme SHALL be in effect from the first rendered frame of every page load and navigation, so the other theme is never visibly shown first; this SHALL hold in the non-interactive apps and across Blazor enhanced navigation.

#### Scenario: Dark page load
- **GIVEN** the saved choice is "Dark"
- **WHEN** the user loads or reloads any page
- **THEN** the page is painted dark from the first frame, without a light flash

#### Scenario: Navigation keeps the theme
- **GIVEN** the saved choice is "Dark"
- **WHEN** the user navigates between pages (links, form submit + redirect, Blazor enhanced or client-side navigation)
- **THEN** every page is shown dark without a light flash and the switch still shows "Dark" as active

#### Scenario: Non-interactive apps
- **GIVEN** the Razor Pages or Blazor Static SSR app (no interactive Blazor circuit)
- **WHEN** the user selects a theme
- **THEN** the theme changes immediately and is remembered exactly as in the WebAssembly app

### Requirement: Legibility and contrast in both themes
In both themes every existing UI element SHALL remain legible, with normal-size text meeting a WCAG 2.1 AA contrast ratio of at least 4.5:1 against its background. The light theme SHALL look as it does today.

#### Scenario: Dark theme contrast
- **GIVEN** the dark theme is active
- **WHEN** the employee table (headers, sort controls, department filter dropdown and options, "no matches" text, row actions), create/edit/delete forms and inputs, validation messages and summary, buttons, nav bar, links, empty state and delete confirmation are shown
- **THEN** each text/background pair has a contrast ratio of at least 4.5:1 and no element keeps a light background with light text or a dark background with dark text

#### Scenario: Light theme unchanged
- **GIVEN** the light theme is active
- **WHEN** any existing page is shown
- **THEN** it looks as it did before this change (apart from the added switch and, in the Blazor apps, the added navigation bar) and meets the same 4.5:1 contrast

### Requirement: Accessible switch
The theme switch SHALL be operable with the keyboard alone and SHALL expose an accessible name identifying it as the colour theme control.

#### Scenario: Keyboard operation
- **WHEN** the user tabs to the switch and activates an option with Enter or Space
- **THEN** focus is visibly indicated on the option and the selected theme is applied

#### Scenario: Screen reader announcement
- **WHEN** a screen reader reaches the switch
- **THEN** it announces a name identifying the colour theme control, each option's label, and which option is selected/pressed

### Requirement: Existing functionality unaffected
Listing, sorting, department filtering, create, edit and delete SHALL behave exactly as before in both themes, and changing the theme SHALL NOT alter the URL's sort or filter state.

#### Scenario: Sort and filter in dark theme
- **GIVEN** the dark theme is active
- **WHEN** the user sorts by a column and filters by department
- **THEN** the results, URL and controls behave as in the light theme

#### Scenario: CRUD in dark theme
- **GIVEN** the dark theme is active
- **WHEN** the user creates, edits or deletes an employee (where that already works in the app)
- **THEN** the outcome and validation messages are the same as in the light theme

### Requirement: Identical behaviour across the three apps
The Razor Pages, Blazor Static SSR and Blazor WebAssembly apps SHALL offer the same switch (placement, options, labels, accessible name), the same initial-theme rule, the same persistence and the same dark appearance.

#### Scenario: Side-by-side comparison
- **GIVEN** the same browser with the same OS preference
- **WHEN** the user performs the same theme actions in each of the three apps
- **THEN** each app shows the switch in the same place with the same labels and ends up in the same theme

### Requirement: Red, readable error page headings
In each of the three apps, the error page's "Error." heading and its sub-heading ("An error occurred while processing your request.") SHALL be shown in red in both the Light and Dark themes, with a contrast ratio of at least 4.5:1 against the background directly behind them. In the Light theme the red SHALL be `#dc3545`, as Razor Pages shows it today.

#### Scenario: Light theme headings
- **GIVEN** the Light theme is active (including when JavaScript is disabled)
- **WHEN** the user opens the error page of any of the three apps (outside the Development environment, or by requesting `/Error` directly)
- **THEN** the "Error." heading and the sub-heading are shown in `#dc3545` on a background against which they reach at least 4.5:1

#### Scenario: Dark theme headings
- **GIVEN** the Dark theme is active
- **WHEN** the user opens the error page of any of the three apps
- **THEN** the "Error." heading and the sub-heading are shown in a red that reaches at least 4.5:1 against the background directly behind them

#### Scenario: Razor Pages Light unchanged
- **GIVEN** the Razor Pages app in the Light theme
- **WHEN** the error page is shown
- **THEN** its headings look as they did before this change

#### Scenario: Wording and behaviour unchanged
- **WHEN** the error page is shown in any app
- **THEN** its text, request ID display and error handling are the same as before this change

### Requirement: Identical error heading colour across the apps
For each theme, the error page headings SHALL have the same colour in the Razor Pages, Blazor Static SSR and Blazor WebAssembly apps.

#### Scenario: Side-by-side error pages
- **GIVEN** the same theme is active in all three apps
- **WHEN** the user opens the error page in each app
- **THEN** the "Error." heading and the sub-heading have the same colour in all three apps

### Requirement: Error headings follow the theme switch
Switching the theme while the error page is shown SHALL update the heading colour together with the rest of the page, with no reload beyond what the theme switch already does.

#### Scenario: Switch theme on the error page
- **GIVEN** the error page is shown in the Light theme
- **WHEN** the user selects "Dark" in the theme switch (and then "Light" again)
- **THEN** the headings change to the Dark red together with the page (and back to `#dc3545`), and still reach at least 4.5:1

### Requirement: Stylesheet colours come only from theme tokens
No stylesheet owned by the apps (every `.css` file under `src/` except `wwwroot/lib/`, including component-scoped `*.razor.css` and `*.cshtml.css` files) SHALL contain a literal colour value (hex, `rgb()`/`rgba()`, `hsl()`/`hsla()` or a named colour such as `white` or `lightyellow`), except as the value of a colour-token custom property declared in a light or dark theme token rule.

#### Scenario: Grep finds no literal colours outside token definitions
- **WHEN** the app-owned stylesheets are searched for hex, `rgb(`, `rgba(`, `hsl(`, `hsla(` and named-colour values, skipping custom-property (`--*`) declarations in the light/dark token rules
- **THEN** no match is found

#### Scenario: Removed template styles leave nothing dangling
- **GIVEN** unused template stylesheets or components were removed to meet this requirement
- **WHEN** the solution is built and every app is run
- **THEN** the build succeeds, nothing references the removed items, and no page that renders today looks or behaves differently

### Requirement: No other visible change from the error-heading and stylesheet cleanup
Apart from the error page, every page of each app SHALL look and behave exactly as before this change in both themes, and the solution SHALL still build and pass its tests.

#### Scenario: Other pages unchanged
- **GIVEN** either theme is active
- **WHEN** the user uses the employee list (sort and filter), create, edit and delete pages and the nav bar with its theme switch in any of the three apps
- **THEN** they look and behave exactly as before this change

#### Scenario: Build and tests
- **WHEN** `dotnet build EmployeeAppDemo.slnx` and `dotnet test EmployeeAppDemo.slnx` are run
- **THEN** both succeed
