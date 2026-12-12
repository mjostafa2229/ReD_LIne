# Building from source

The repository has `engine/` (Rust, based on LARP) and `launcher/` (C#, Avalonia, .NET 8). Both are GPL-3.0-or-later.

**Engine** (needs Rust per `engine/rust-toolchain.toml`, a Windows target, and the DirectX Shader Compiler for the replacement shaders):
```
cargo xwin build --target x86_64-pc-windows-msvc -p larp --profile zen2
```
`zen2` is the author's profile (fat LTO, one codegen unit); the code generation target comes from the build command, for example `-C target-cpu=znver2`. Use `--profile release` for a general build. The output `larp.exe` is the engine; it is named `ReD_LIne-engine.exe` in the release.

**Launcher:**
```
dotnet publish launcher/src/UniLauncher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true
```
Use `-r linux-x64` for Linux. `launcher/test` is a test project that also renders every page to an image.

**Linux folder:** `tools/make-linux-package.sh <a Windows install folder> <output folder>` joins the Linux launcher with the engine and its DLLs.
