# NewtunLibs - My Nuget packages

## Newtun Nugets

- [NewTun.WebUISharp](WebUISharp/README_WebUISharp.md) - [nuget.org](https://www.nuget.org/packages/NewTun.WebUISharp)
- [NewTun.CaesiumSharp](CaesiumSharp/README_CaesiumSharp.md) - [nuget.org](https://www.nuget.org/packages/NewTun.CaesiumSharp)

## How to build Nuget

### Build

- Create empty solution
- Add Class library project, wraper native

```txt
WebUISharp/
│
├── native/
│   ├── linux-x64/
│   │   └── libwebui-2.so
│   │
│   └── win-x64/
│       └── webui-2.dll
│
├── obj/
│
├── .gitignore
├── Enums.cs
├── MarshalHelper.cs
├── NativeMethods.cs
├── README_WebUISharp.md
├── Structs.cs
├── WebUI.cs
├── WebUIBinder.cs
└── WebUISharp.csproj
```

- Add properties in .csproj

```xml
<PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>

    <PackageId>NewTun.WebUISharp</PackageId>
    <Version>1.0.0</Version>
    <Authors>VinhTin-AQUA</Authors>
    <Description>C# wrapper for C++ WebUI</Description>

    <PackageRequireLicenseAcceptance>false</PackageRequireLicenseAcceptance>
    <GeneratePackageOnBuild>true</GeneratePackageOnBuild>

    <RepositoryUrl>https://github.com/VinhTin-AQUA/newtun-libs</RepositoryUrl>
    <PackageReadmeFile>README_WebUISharp.md</PackageReadmeFile>
</PropertyGroup>

<ItemGroup>
    <Folder Include="native\" />
</ItemGroup>

<ItemGroup>

    <!-- Linux x64 -->
    <None Include="native\linux-x64\libwebui-2.so"
            Pack="true"
            PackagePath="runtimes\linux-x64\native" />

    <!-- Windows x64 -->
    <None Include="native\win-x64\webui-2.dll"
            Pack="true"
            PackagePath="runtimes\win-x64\native" />

    <!-- README -->
    <None Include="README_WebUISharp.md"
            Pack="true"
            PackagePath="" />

</ItemGroup>
```

- build

```bash
dotnet clean
rm -rf bin/ obj/
dotnet build -c Release

dotnet pack WebUISharp/WebUISharp.csproj -c Release -o ./packages --no-build
dotnet pack CaesiumSharp/CaesiumSharp.csproj -c Release -o ./packages --no-build
```

### Import nuget to project

- need to clean cache if nuget of pre-version exists

```bash
dotnet nuget locals all --clear

dotnet clean
dotnet restore
dotnet build
```

- add nuget to project

```bash
dotnet add package <package id> --version <version> --source ../MyCompany/packages

cd examples/WebUISharpExample/WebUISharpExample
dotnet add package NewTun.WebUISharp --version 1.0.0 --source ../../../packages

cd examples/CaesiumSharpExample/CaesiumSharpExample
dotnet add package NewTun.CaesiumSharp --version 1.0.0 --source ../../../packages
```

## Publish nuget to nuget.org

- .github/workflows/publish-nuget.yml

## Gitflow

- WebUISharp

```bash
git add .
git commit -m "Add new WebUI API"

git push origin main

# add tag
git tag NewTun.WebUISharp-v1.0.3
git push origin NewTun.WebUISharp-v1.0.3

# delete tag
git push origin --delete NewTun.WebUISharp-v1.0.3
git tag -d NewTun.WebUISharp-v1.0.3
```

- CaesiumSharp

```bash
git add .
git commit -m "Add new CaesiumSharp"

git push origin main

# add tag
git tag NewTun.CaesiumSharp-v1.0.0
git push origin NewTun.CaesiumSharp-v1.0.0

# delete tag
git push origin --delete NewTun.CaesiumSharp-v1.0.0
git tag -d NewTun.CaesiumSharp-v1.0.0
```
