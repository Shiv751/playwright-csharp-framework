# AutomationFramework

A robust, extensible .NET automation framework for end-to-end testing, supporting modern test practices, reporting, and configuration management.

---

## Table of Contents

- [Features](#features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Writing Tests](#writing-tests)
- [Running Tests](#running-tests)
- [Test Reporting](#test-reporting)
- [Helpers & Utilities](#helpers--utilities)
- [Extending the Framework](#extending-the-framework)

---

## Features

- Modular base classes for pages and tests
- Centralized configuration and test data management
- Integrated Allure reporting
- Driver management abstraction
- Utilities and helpers for common automation tasks
- Supports .NET 8.0 and modern test runners

---

## Project Structure

```
dotnet-projects.sln
AutomationFramework/
  app.config
  AutomationFramework.csproj
  Main.cs
  Properties.json
  Testdata.json
  Base/
    BasePage.cs
    BaseTest.cs
  DriverManager/
    DriverManager.cs
  Helpers/
    AllureHelper.cs
    ConfigHelper.cs
  Pages/
  TestReport/
  Tests/
  Utils/
```

- **Base/**: Core base classes for pages and tests.
- **DriverManager/**: WebDriver or browser driver management.
- **Helpers/**: Utility classes for configuration, reporting, etc.
- **Pages/**: Page Object Model implementations.
- **TestReport/**: Allure and other test reports.
- **Tests/**: Test cases.
- **Utils/**: General utilities.

---

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (if using Playwright or similar tools)
- [Allure CLI](https://docs.qameta.io/allure/) for report generation

### Installation

Clone the repository:

```sh
git clone <your-repo-url>
cd dotnet-projects
```

Restore dependencies:

```sh
dotnet restore
```

---

## Configuration

- **app.config**: Application-level configuration.
- **Properties.json**: Framework and environment properties.
- **Testdata.json**: Test data for parameterized tests.

Update these files as needed for your environment and test data.

---

## Writing Tests

- Inherit from [`Base.BaseTest`](AutomationFramework/Base/BaseTest.cs) for your test classes.
- Use Page Object Model by extending [`Base.BasePage`](AutomationFramework/Base/BasePage.cs).
- Place your test classes in the [`Tests/`](AutomationFramework/Tests/) directory.

Example:

```csharp
using AutomationFramework.Base;

namespace AutomationFramework.Tests
{
    public class SampleTest : BaseTest
    {
        [Fact]
        public void MyTest()
        {
            // Arrange

            // Act

            // Assert
        }
    }
}
```

---

## Running Tests

You can run the tests and generate reports using the main entry point or directly via CLI.

### Using Main.cs

The [`Main`](AutomationFramework/Main.cs) class provides an entry point that:

- Cleans and builds the solution
- Runs smoke tests (`Category=Smoke`)
- Generates and serves Allure reports

Run:

```sh
dotnet run
```

### Direct CLI

To run all tests:

```sh
dotnet test
```

To run with filters:

```sh
dotnet test --filter Category=Smoke
```

---

## Test Reporting

- Allure is integrated for rich test reports.
- After test execution, reports are generated in the `TestReport/` directory.
- To generate and view the report:

```sh
allure generate <allure-results-dir> -o TestReport --clean
allure serve <allure-results-dir>
```

See [`Helpers/AllureHelper.cs`](AutomationFramework/Helpers/AllureHelper.cs) for integration details.

---

## Helpers & Utilities

- **ConfigHelper**: Loads and manages configuration ([`Helpers/ConfigHelper.cs`](AutomationFramework/Helpers/ConfigHelper.cs))
- **AllureHelper**: Allure reporting integration ([`Helpers/AllureHelper.cs`](AutomationFramework/Helpers/AllureHelper.cs))
- **DriverManager**: WebDriver/browser management ([`DriverManager/DriverManager.cs`](AutomationFramework/DriverManager/DriverManager.cs))
- **Utils/**: Additional utilities for automation

---

## Extending the Framework

- Add new page objects in [`Pages/`](AutomationFramework/Pages/)
- Add new helpers in [`Helpers/`](AutomationFramework/Helpers/)
- Add utilities in [`Utils/`](AutomationFramework/Utils/)
- Add new tests in [`Tests/`](AutomationFramework/Tests/)
