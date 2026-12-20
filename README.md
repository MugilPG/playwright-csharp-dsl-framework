# Playwright C# DSL Framework

A layered end-to-end test framework for **C# (.NET 8)**, **Playwright** and **NUnit**. It has a **fluent DSL** for UI and REST API tests, a base fixture that is safe for parallel runs, layered configuration per environment, a **workflow engine** where journeys are driven from JSON specs, and a **risk-based quality gate** for pipelines. The examples run against public demo sites ([saucedemo.com](https://www.saucedemo.com) and [jsonplaceholder.typicode.com](https://jsonplaceholder.typicode.com)), so anyone can clone and run it.

## Layout
```
src/PlaywrightDsl.Core/
  Dsl/          UiDsl (+ FrameDsl) and ApiDsl: fluent builders
  Fixtures/     PlaywrightFixture: shared browser; per-test context, page and API client; screenshot on failure
  Config/       Settings + ConfigLoader (appsettings.json -> appsettings.{ENV}.json -> environment variables)
  Pages/        page objects (selectors only)
  Workflows/    IJourney, JourneyRegistry, WorkflowSpec, WorkflowRunner, Journeys/
tests/PlaywrightDsl.Tests/
  UiTests/ ApiTests/ WorkflowTests/   tests;  Specs/*.json = workflow specs
config/         appsettings*.json and quality-gate.json
tools/          Quality-Gate.ps1
.github/workflows/tests.yml, azure-pipelines.yml
```

## The DSL
```csharp
await UiDsl.On(Page)
    .NavigateTo(Settings.BaseUrl)
    .Fill("#user-name", "standard_user")
    .Fill("#password", "secret_sauce")
    .Click("#login-button")
    .ShouldHaveUrl("inventory")
    .ExecuteAsync();                 // steps run in order; a failure names the step

await ApiDsl.Request(Api).Post("/posts", new { title = "hello", userId = 1 })
    .ShouldHaveStatus(201).ShouldHaveJson("title", "hello").ExecuteAsync();
```

## Workflow specs
Add an entry to `tests/PlaywrightDsl.Tests/Specs/*.json` and a test appears, with no C# code:
```json
{ "name": "Order Checkout Happy Path",
  "steps": [ { "journey": "Login" },
             { "journey": "AddToCart", "args": { "items": ["sauce-labs-backpack"] } },
             { "journey": "OpenCart" }, { "journey": "Checkout" } ],
  "expect": { "selector": ".complete-header", "text": "Thank you for your order" } }
```
Journeys are small classes that implement `IJourney`; the registry finds them by name.

## Run
```powershell
dotnet build
pwsh tests/PlaywrightDsl.Tests/bin/Debug/net8.0/playwright.ps1 install chromium
dotnet test
$env:ENV = "qa"; dotnet test                                     # pick an environment
dotnet test --filter "SuiteType=smoke"                           # one suite
dotnet test --logger "trx;LogFileName=results.trx" --results-directory TestResults
pwsh tools/Quality-Gate.ps1 -TrxPath TestResults/results.trx -MaxMajor 0 -MaxMinor 5
```
Settings can be overridden with environment variables, for example `BaseUrl`, `Headless=false`, `Users__Valid`. On a network that replaces HTTPS certificates, set `IgnoreHttpsErrors=true`.

## Quality gate
`tools/Quality-Gate.ps1` reads a TRX file, labels each failed test **Major** or **Minor** from regex patterns in `config/quality-gate.json`, and fails the run when failures pass the limits (default 0 Major, 5 Minor).

## A3-style generator
`a3-generator/` turns a user story into reviewed test cases and Playwright C# tests (see its README). Run offline: `cd a3-generator; node a3.mjs --story examples/user-story-checkout.md --mock --write`.

## Flows (journeys and workflow specs)
Journeys are reusable steps in `Workflows/Journeys/Journeys.cs`: `Login`, `AddToCart`, `RemoveFromCart`, `OpenCart`, `SortProducts`, `Checkout`, `Logout`. A workflow is a JSON list of journeys plus one expectation, in `tests/PlaywrightDsl.Tests/Specs/*.json`. Each entry becomes one test, no C# needed:

```
Login -> AddToCart -> OpenCart -> Checkout -> expect "Thank you for your order"
```
To add a flow: write an `IJourney` class (found automatically by name), then use it in a spec.

### Payment lifecycle flows (API)
Journeys in `Workflows/Journeys/Payments`: `CreateOrder`, `Authorize`, `Capture`, `Refund`, the composite `CreateAndCapture`, and `VerifyOrderStatus` (polls until the status matches, like checking an asynchronous settlement). Steps share state: `CreateOrder` saves `orderId`, later steps use it, and args may contain `{orderId}` placeholders. Any step takes `expectStatus` for negative cases (for example capture before authorize = 409, refund above captured = 422). Specs are in `Specs/payments.json`; the tests run against a small built-in mock API (`tests/.../Support/MockPaymentsApi.cs`) unless `PaymentsApiBaseUrl` is set in the config.
