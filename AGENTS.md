# Development Guidelines

- Follow the applicable skills located in `.agents/skills/`.
- Read the relevant skills before designing, implementing or modifying functionality.
- Preserve the existing solution configuration.
- Do not suppress warnings or disable analyzers to resolve build failures.
- Run `dotnet build` and `dotnet test` after implementing changes.
- Resolve build and test failures introduced by the changes.
- Report any inconsistencies or shortcomings in the skills or project configuration.

## File organization

- Declare at most one top-level type per C# source file.
- Name the primary declaration file after its top-level type.
- Declare nested types in files belonging to their containing type.
- Name additional partial declaration files `{TypeName}.{Purpose}.cs`.

## References

- Reference files and inline examples may consolidate multiple types for illustrative purposes.
- Follow the defined conventions regardless of how examples are organized.
