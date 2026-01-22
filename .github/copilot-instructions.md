# Copilot Instructions

## General Guidelines
- Follow best practices for code readability and maintainability.
- Use imperative mood for instructions (e.g., "Use X" instead of "You should use X").

## Project-Specific Rules
- Develop a multi-version Revit add-in using per-year projects (2024/2025/2026).
- Import Shared via projitems.
- Use `IFabricationService.AssignMaterialsByService` with `Autodesk.Revit.DB.Document`.
- Enable Strict Mode: if no exact material match is found, prompt the user for color via a WinForms helper and create a material with a duplicated appearance asset, ensuring 'Use Render Appearance' is enabled.
- Build target platforms include a mix of .NET Framework 4.8 and .NET 8.
- Versioned projects should target `net8.0-windows` with `<UseWindowsForms>true</UseWindowsForms>`.
- Ensure the solution platform is set to x64 and configure per-version solution settings accordingly.