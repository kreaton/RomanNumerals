# Roman Numerals

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/RomanNumerals?style=flat&logo=github&color=yellow)](https://github.com/kreaton/RomanNumerals/stargazers)

⭐ If Roman Numerals helps you read the year on an old building, [star it on GitHub](https://github.com/kreaton/RomanNumerals). It's free, made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![Roman Numerals: a numeral carved in a marble slab, with a field for the answer](images/banner.png)

**Read and write Roman numerals carved in marble, and look them up both ways.**

▶️ **Try it:** <https://kreaton.github.io/RomanNumerals/>

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend. Your range and best streaks are saved in the browser.

## What's in it

- Two exercises. **Lege** (read): a numeral is carved into the slab, and you write it in ordinary digits. **Scribe** (write): the digits are carved, and you write the numeral.
- Four ranges: **1–99**, **100–999**, **1000–1899** and **1900–2100**.
- **Converte numerum**: a lookup both ways, from 1 to 3999. Type in either field and the other fills in. It also reads old forms such as IIII, and shows the usual one.
- The app itself speaks Latin. Only the explanation at the bottom is in English.
- A right answer is painted with red, as the Romans did with the letters of their inscriptions, and taken apart: `MCMLXXXIV` is M 1000, CM 900, LXXX 80, IV 4.
- A wrong answer shows what you typed in the other notation, so you can compare the two and try again. You can also ask for the answer.
- Solved numerals, answers in a row (first try only) and your best streak in each exercise and range.
- **The seven letters**: the values and the subtraction rule, when you need them.
- `Enter` checks the answer and goes on to the next numeral.

## Caveats

- It uses the standard form taught today, with subtraction (4 is IV, 900 is CM). Real inscriptions are freer: IIII and VIIII are common on old stones and clock faces.

## Project layout

```
RomanNumerals.slnx
src/RomanNumerals/
  Models/            Writing and reading numerals, and the exercise with its ranges and streaks (plain C#, no Blazor)
  Components/        The carved inscription, and the lookup
  Layout/            Page frame, and the SVG filters that carve and paint the letters
  Pages/             The trainer
  BuildInfo.cs       Version, build time and commit shown in the footer
  wwwroot/
    index.html       Host page, <base href>
    css/app.css      All styling
    fonts/           Cinzel and its licence
    img/             Marble and wall textures, made by tools/make-marble.py
    manifest.webmanifest
    icons/           App icons and favicon, rendered from art/icon.svg
tests/RomanNumerals.Tests/
  Program.cs         Checks the model code without a browser
art/icon.svg         Source of the app icon
tools/
  make-marble.py     Makes the stone textures from noise
  make-icons.ps1     Renders the PNG icons from art/icon.svg
  make-banner.ps1    Takes the README banner (images/banner.png) from the running app
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/RomanNumerals
```

Then open http://localhost:5217.

Stop the app before building it again. A running dev server keeps the list of files it started with, and after a rebuild the page can hang while loading.

## Tests

```bash
dotnet run --project tests/RomanNumerals.Tests
```

The test runner reads every numeral from 1 to 3999 back with an independent rule and with the app's own, and checks the ranges, the streak and what is saved in the browser. The exit code is the number of failed checks.

## Publishing

Pushing to `main` runs the tests, builds the app and deploys it to GitHub Pages (<https://kreaton.github.io/RomanNumerals/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). The version is `1.0.<run number>`, set in [`Directory.Build.props`](Directory.Build.props).

Pages serves the app from `/RomanNumerals/`, so the workflow rewrites `<base href="/" />` in `index.html` to match.

## Icons, banner and textures

The icons and the banner are made with Windows PowerShell and headless Edge:

```bash
powershell -File tools/make-icons.ps1
powershell -File tools/make-banner.ps1   # with the app running on localhost:5217
```

The stone textures need Python with numpy and Pillow:

```bash
python tools/make-marble.py
```

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/RomanNumerals/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

RomanNumerals is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons, images, audio and video came from and how they are licensed.
<!-- notices:end -->
