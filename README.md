# LocaleForge Public

A Unity sample project for experimenting with Unity Localization, Google Sheets synchronization, and a custom TextMeshPro-based UI text component.

This project demonstrates a workflow where localized string tables are managed through Unity Localization, while UI labels are rendered through a `CustomText` component that inherits from `TextMeshProUGUI`. It also includes the asset structure needed to connect Unity Localization tables with Google Sheets.

## Features

- Multi-language string tables powered by Unity Localization
- Google Sheets extension setup for Unity Localization
- `CustomText`, a custom UI text component based on `TextMeshProUGUI`
- Runtime text updates through `LocalizeStringEvent` and Smart Format variables
- Custom editor menu: `GameObject > Custom UI > Text`
- Charset exporter that extracts used characters from Localization String Tables
- Sample locales and string tables for English, Korean, and Japanese

## Environment

- Unity: `6000.4.3f1`
- Main packages:
  - `com.unity.localization`
  - `com.unity.ugui`
  - `com.unity.render-pipelines.universal`
  - `com.unity.inputsystem`

## Key Files

- `Assets/Scripts/CustomText.cs`
  - A custom UI text component that inherits from `TextMeshProUGUI`.
  - Requires `LocalizeStringEvent`.
  - Provides `Set(string key, int/float/string/bool/Object value)` helpers for updating Smart Format variables.

- `Assets/Scripts/Editor/CustomTextMenu.cs`
  - Adds the `GameObject > Custom UI > Text` editor menu.
  - Creates a UI text object with `CustomText` and `LocalizeStringEvent` already attached.

- `Assets/Scripts/Editor/LocalizationCharsetExporter.cs`
  - Adds the `Tools > Localization > Export Charset` editor menu.
  - Extracts characters used in localized string tables for each locale.
  - Output paths:
    - `Assets/Localization/Charset/en.txt`
    - `Assets/Localization/Charset/kr.txt`
    - `Assets/Localization/Charset/jp.txt`

- `Assets/Localization`
  - Contains Unity Localization settings, locales, and sample string tables.

## Google Sheets Setup

This repository is a public sample project, so credentials linked to a personal Google account are intentionally not included.

To use the Google Sheets synchronization workflow in your own local environment, you need to configure the following values yourself:

1. Open `Assets/Localization/GoogleSheetsService.asset` in Unity.
2. Enter your Google OAuth information in the Google Sheets Service Provider.
   - Client ID
   - Client Secret
   - API Key, if needed
3. Open the Google Sheets Extension settings in `Assets/Localization/Tables/Common.asset`.
4. Enter your target sheet information.
   - Spreadsheet ID
   - Sheet ID
5. Use the Unity Localization window to verify that Pull and Push work correctly.

In other words, the local string table sample can be inspected as-is after cloning this repository, but Google Sheets Pull/Push will not work until you add your own Google OAuth and spreadsheet information.

## How to Run

1. Open this project folder through Unity Hub.
2. Use Unity `6000.4.3f1` or a compatible Unity 6 version.
3. Wait for Unity to restore packages.
4. Open `Assets/Scenes/SampleScene.unity`.
5. Inspect the UI text objects and their `CustomText`, `LocalizeStringEvent`, and Localization Table Reference settings.

To test Google Sheets synchronization, complete the Google Sheets setup first. Without those settings, you can still inspect the basic Localization sample that uses the local string tables.

## Usage Example

`CustomText` provides a small API for updating Smart Format variables:

```csharp
customText.Set("lv", 10);
customText.Set("exp", 75.5f);
customText.Set("name", "Player");
```

If a String Table entry contains a Smart Format string like this:

```text
Lv. {lv} (exp.{exp}%)
```

Calling `Set` updates the variable and refreshes the localized text through `LocalizeStringEvent.RefreshString()`.

## License Note

Before redistributing this project, check the license terms of any included fonts, sample assets, and external resources. Font redistribution terms may differ from source code licenses.
