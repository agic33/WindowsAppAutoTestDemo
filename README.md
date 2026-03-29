# FlaUI Automation Test Demo – Windows Calculator

## Overview

This project is a demo automation testing solution built using **FlaUI**.
It demonstrates how to set up a basic solution to automate UI interactions on a native Windows application.

Target software: **built-in Windows Calculator** on **Windows 11**, using the **English language version**.

## What This Project Does

* Launches the Windows Calculator
* Interacts with the UI elements using FlaUI
* Validates results

## Tested Environment

* OS: Windows 11
* Application: Windows Calculator (English)
* IDE: Visual Studio 2026
* Test Framework: NUnit

## Project Structure

```
/ProjectRoot
 ├── Handlers
 │    └── MainWindowHandler.cs
 │    └── StandardViewHandler.cs
 ├── Repository
 │    └── CalculatorMainWindow.cs
 │    └── StandardWindow.cs
 ├── Tests
 │    └── LaunchAndClose.cs
 │    └── StandardWindow.cs
 ├── README.md
 └── <solution files>
```

### Prerequisites

* Windows 11
* .NET SDK installed
* Windows Calculator available (default app)


## Important Notes

* The tests are designed specifically for the **English version** of the Calculator.
* UI element selectors may break if:
  * The app language is different
  * The UI layout changes
* Make sure the Calculator is not already running before executing tests.
  

## Future Improvements

* **Detailed logging**
  Replace the current console-based logging with a structured logging solution that creates a dedicated log folder for each test execution, containing detailed logs and screnshots.

* **Screenshot creation**
  Capture screenshots during test execution (especially on failures) and store them in the corresponding execution log folder.

* **Improved robustness**
  Enhance test stability by introducing proper exception handling and reducing flakiness in UI interactions.


