# Building for RimWorld 1.7

Use the .NET 10 SDK and pass the RimWorld installation and 1.7 Harmony DLL paths explicitly.

```powershell
dotnet build 1.7/Source/Source.csproj -c Release "-p:RimWorldDir=C:\Games\RimWorld" "-p:HarmonyDll=C:\Games\RimWorld\Mods\Harmony\1.7\Assemblies\0Harmony.dll"
```

The build writes to `1.7/Assemblies`. It does not run the legacy deployment script. For local testing, copy the mod's About and 1.7 folders into a separate mod directory and activate Ideology and Harmony.
