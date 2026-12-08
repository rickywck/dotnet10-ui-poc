# Spec Delta

## ADDED Requirements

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
