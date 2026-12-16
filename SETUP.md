# Setup
1. Commit your project first, so you can undo anything.
2. Copy these files into the folder containing project.godot (`.claude` is hidden).
   If you already have any of them, merge rather than overwrite.
3. Install the .NET 10 SDK (required by Godot 4.8).
4. Add this inside <Project> in your game's .csproj:

       <ItemGroup>
         <Compile Remove="core/**;tests/**" />
         <ProjectReference Include="core/Core.csproj" />
       </ItemGroup>

   If you have a .sln, also run:
   `dotnet sln add core/Core.csproj tests/Core.Tests/Core.Tests.csproj`
5. Make sure `godot` on your PATH is the .NET build (or put the full path in CLAUDE.md).
6. Change the art/ and audio/ paths in .claude/settings.json to your real asset folders.
   This blocks Claude's file edit tools there; it is not a full sandbox for shell commands.
7. Add to .gitignore: .godot/  bin/  obj/  CLAUDE.local.md

## First session (run `claude` in the project folder)
> Read the project. Fill in the blanks in CLAUDE.md, describe what exists in
> docs/architecture.md, and ask me about docs/vision.md. Don't change any code.

## The loop
/spec <idea>  ->  /build <spec file>  ->  you playtest  ->  /wrap <spec> <notes>
Not sure it'll be fun? /spike <question>. Tiny fix? Just ask.
Start a fresh session for each feature.
