# Project rules for Claude

## What this is

PrimeCalculator is a small Windows Forms application that checks whether an entered number is a
prime number. The window has a language combo box, a text box for the number, a button and a read
only rich text box for the answer. The prime check itself lives in `PrimeCalc`, a class of four
dozen lines behind the interface `IPrimeCalc`, which is what the `README.md` advertises as a "kind
of library". The repository is **not** published as a NuGet package: no `GeneratePackageOnBuild`,
no push script. What it ships is an Inno Setup installer.

One solution `src/PrimeCalculator.sln` with exactly two projects:

- `src/PrimeCalculator/PrimeCalculator.csproj`, `OutputType` `WinExe`, `UseWindowsForms`,
  `RuntimeIdentifiers` `win-x64`, target framework `net10.0-windows`, the actual application.
- `src/PrimeCalculator.Tests/PrimeCalculator.Tests.csproj`, MSTest, added in version 1.0.8.0.

Layout inside `src/PrimeCalculator`:

- `Program.cs`: `Main` with `[STAThread]`, `EnableVisualStyles`, `Application.Run`.
- `PrimeCalculator.cs` plus `PrimeCalculator.Designer.cs` and `PrimeCalculator.resx`: the only
  form. The class and the namespace carry the same name `PrimeCalculator`, the designer file uses
  the old block scoped namespace, the hand written file uses a file scoped one. Do not reformat the
  designer file, Visual Studio owns it.
- `PrimeCalc.cs` plus `IPrimeCalc.cs`: the prime check. One method `bool Calc(int n)`, no state, no
  dependencies.
- `GlobalUsings.cs`: all usings of the project.
- `languages/de-DE.xml` and `languages/en-US.xml`: the translations, copied to the output directory
  with `CopyToOutputDirectory=Always`.
- `Calculator.ico` and `License.txt`: the application icon and the license the installer shows.
  Both exist a second time in the repository root, the copies below `src` are the ones the build and
  the installer use.

Layout inside `src/PrimeCalculator.Tests`:

- `PrimeCalcTests.cs`: everything below two, small and large primes, small and large composites, the
  squares of primes, and a comparison against a sieve of Eratosthenes over the numbers up to
  100000. The sieve is built inside the test so that the expected values do not come from the class
  under test.
- `GlobalUsings.cs`: all usings of the test project.

There is nothing to test in the form: the window is wired up in the designer file and every method
of `PrimeCalculator.cs` touches a control. `PrimeCalc` is the part with logic, and it has no
dependencies at all.

Repository root: `README.md` (the only user documentation, with the usage sample and the
screenshot), `Changelog.md`, `License.txt` (MIT), `Screenshot.PNG`, `Calculator.ico`,
`.gitattributes` and `.gitignore`. `Setup/` holds the Inno Setup script, the build batch and the
committed installer. There is no `Updating.md` and no `HowToUse.md`.

## Build

```powershell
dotnet build src/PrimeCalculator.sln -c Release
```

```powershell
dotnet test src/PrimeCalculator.sln
```

- Single target framework `net10.0-windows` in both projects, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64` in the application project. The test project is
  `net10.0-windows` as well and sets `UseWindowsForms`, because it references a project that does.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/PrimeCalculator.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/PrimeCalculator.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 23
  tests, they need no network and no fixture outside the repository and they write nothing to disk.
  Never claim a test run happened without running it.
- Beyond the tests, a behaviour change in the form is verified by running the built executable and
  using it: enter a number, press the button, read the answer, switch the language.

## Code conventions

Follow the surrounding code, it is consistent in every hand written file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members and event handlers included, no
  exceptions. Implementations of an interface member additionally carry `<inheritdoc cref="..."/>`
  and `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is German
  because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- Event handler methods are named after the control and the event without underscores
  (`ButtonPrimeCalcClick`, `ComboBoxLanguageSelectedIndexChanged`, `MaskedTextBoxPrimeKeyDown`) and
  are wired up in the designer file, not with `+=` in code.
- Strings that reach a control use verbatim interpolated strings (`$@"..."`), which is what the
  designer and the existing handlers do.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Translations

Every visible string comes from `languages/de-DE.xml` and `languages/en-US.xml` through
`HaemmerElectronics.SeppPenner.Language`. Both files must always carry the same set of keys:
`ILanguageManager.GetWord` returns `null` for an unknown key and never falls back to another
language, so a key that exists only in one file silently produces an empty text in the other.

The files are UTF-8 **without** BOM with CRLF line endings and a mix of tabs and spaces that goes
back to their first commit. Edit them so that this stays untouched, an editor that reindents the
file produces a diff over the whole file for a two line change.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The installer is not in the repository.** Up to version 1.0.8.0 it was committed with
  `git add -f`, against the `*.exe` rule in `.gitignore`, and it grew the history by its full size
  with every release. Since 1.0.9.0 it is attached to the GitHub release of the tag instead. Never
  bring it back with `git add -f`, and do not try to remove the old copies from the history either,
  that would rewrite the commits the existing tags point at.
- **Two ways to reach a word.** `ButtonPrimeCalcClick` uses `this.languageManager.GetWord(key)`,
  `OnLanguageChanged` uses `this.languageManager.GetCurrentLanguage().GetWord(key)`. Both end up in
  the same place, the manager just forwards to the current language. Keep using the short form in
  new code.
- **The startup order in the constructor matters.** `InitializeLanguageManager` sets `de-DE` and
  only afterwards attaches `OnLanguageChanged`, so that first call does not update any control. The
  button gets its text because `LoadLanguagesToCombo` ends with `SelectedIndex = 0`, which raises
  `SelectedIndexChanged`, which calls `SetCurrentLanguageFromName`, which fires the event. The
  language manager fires it on every call, even when the language does not actually change. Reorder
  those three calls and the button keeps the English designer text `Calculate prime`.
- **The answer is stored as a word key, not as finished text.** `ButtonPrimeCalcClick` remembers the
  number in `lastNumber` and the word key (`IsPrime`, `IsntPrime`, `NoNumber`) in `lastResultKey`,
  and `ShowLastResult` builds the sentence from those two. That is what lets `OnLanguageChanged`
  write the same answer again in the other language. An empty `lastResultKey` means the button was
  never pressed, and the rich text box stays empty. A new answer needs a new key, not a new string
  in the code.
- **The language combo box shows names, not identifiers.** It is filled from `ILanguage.Name`
  (`Deutsch`, `English (US)`) and read back with `SetCurrentLanguageFromName`. The identifiers
  (`de-DE`, `en-US`) never appear in the UI. Index 0 is `Deutsch` because the languages are loaded
  in file name order, which is what makes German the effective default.
- **The masked text box has no mask.** `maskedTextBoxPrime` sets `TextMaskFormat`, but no `Mask`, so
  it accepts any text. The input is filtered in code with `int.TryParse`, not by the control.
- **The window title comes from GitVersion.** `InitializeCaption` writes
  `Application.ProductName + " " + Application.ProductVersion`, and `ProductVersion` is the
  informational version, so an untagged build shows something like
  `PrimeCalculator 1.0.8-1+Branch.master.Sha...`. A release build shows the plain version.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/PrimeCalculator.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`H_00E4mmer`, `Isnt`). Leave it alone, the second entry is what keeps `IsntPrime`
  from being flagged.
- **`.gitattributes` sets `* text=auto`**, every rule of the Visual Studio template below it is
  commented out. Any binary file that must not be normalized needs its own rule.
- **The Inno Setup compile is warning free, keep it that way.** It used to print one warning,
  because `PrivilegesRequired` defaults to `admin` while the quick launch icon wrote below
  `{userappdata}`. Any new entry below `{userappdata}` or another per user area brings that warning
  back.
- **`Setup/PrimeCalculator-Setup.iss` is UTF-8 with BOM.** The BOM is what makes Inno Setup read the
  file as UTF-8, without it the system code page decides and the publisher name turns into
  `HÃ¤mmer Electronics` on a machine that is not on Windows-1252. An editor that saves "UTF-8
  without BOM" silently breaks this.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-15)** : Short description.`
3. Set `MyAppVersion` in `Setup/PrimeCalculator-Setup.iss` to the same four part version.
4. Commit that.
5. Tag the commit with the plain version number, no `v` prefix (`1.0.9`, `1.0.8`, ...). The existing
   tags are lightweight tags, create new ones the same way.
6. Push the commits and the tag.
7. Run `Setup/build-setup-files.bat`, then compile `Setup/PrimeCalculator-Setup.iss` with
   `ISCC.exe`.
8. Create the GitHub release for the tag and attach `Setup/PrimeCalculator-Setup.exe` to it. The
   installer is **not** committed, see the known quirks.

The tag has to exist **before** the publish, otherwise GitVersion burns a prerelease version such as
`1.0.9-3+Branch.master.Sha...` into the shipped executable and into the window title. The version in
the `Changelog.md` has four parts (`1.0.9.0`), the tag has three (`1.0.9`).

The GitHub CLI is not installed on this machine, so the release is created over the REST API. The
token is the one `git push` already uses, it lives in the Windows Credential Manager and must never
be written into a file or printed:

```powershell
$c = "protocol=https`nhost=github.com`n`n" | git credential fill
$tok = ($c | Select-String '^password=').ToString().Split('=', 2)[1]
$headers = @{ Authorization = "Bearer $tok"; 'User-Agent' = 'release'; Accept = 'application/vnd.github+json' }
```

`POST https://api.github.com/repos/SeppPenner/PrimeCalculator/releases` with `tag_name`, `name` and
`body` creates the release, the `upload_url` it returns takes the installer as
`application/octet-stream` under `?name=PrimeCalculator-Setup.exe`. Upload the file as raw bytes
(`-InFile`), not as a string, a 37 MB binary read through a string is corrupted.

`Setup/build-setup-files.bat` deletes every `bin` and `obj` below `src`, publishes to
`src/PrimeCalculator/bin/publish` and removes the `*.pdb` files. It ends with `pause`, so it waits
for a key press. The `cd ..\src` in its first line is relative to the working directory, so it has
to be started from the `Setup` folder.

The publish is **self contained** for `win-x64` (`-r win-x64 --self-contained true`), so the target
machine needs no installed .NET desktop runtime. That is what makes the publish folder about 118 MB
and 275 files and the installer about 36 MB, against 1,4 MB and 9 files for a framework dependent
build. Whether it worked is visible in `PrimeCalculator.runtimeconfig.json`: `includedFrameworks`
means self contained, a `frameworks` block means the runtime has to be installed on the target
machine.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
