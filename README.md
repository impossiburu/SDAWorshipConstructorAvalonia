# SDAWorshipConstructorAvalonia

---

![Version](https://img.shields.io/badge/version-1.3.0-blue)
![Platform](https://img.shields.io/badge/platform-Linux-lightgrey)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)
![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![.Built with Avalonia](https://img.shields.io/badge/Built_with-Avalonia-blue)
![License](https://img.shields.io/badge/license-MIT-green)

## Overview

This app is one of the modules of the community management system. Free to distribute **(Attribution required)**.
It is designed to be deployed as a **Self-Contained** build.

There is a .NET Winforms version [here](https://github.com/impossiburu/SDAWorshipConstructor)

---

## Project Structure

After building the project, your output folder should look like this:

```

/your-application-folder
│
├── SDAWorshipConstructor.exe
├── appsettings.json
└── hymns.json

````

---

## Configuration

### 📁 `appsettings.json`

```json
{
  "Url": "<your_url>"
  "HymnFolderPath": "<folder_for_hymns>"
}
````

### Parameters

* `Url` — endpoint used by the application to fetch remote data (plan structure).
* `HymnFolderPath` — endpoint used by the application to get hymns list.

---

## Data

### 📁 `hymns.json`

```json
[
  "hymn1",
  "hymn2"
]
```

---

## Deployment Notes

* Build the project as **Self-Contained**
* Place `hymns.json` file next to the `.exe` (OS Windows)
* `appsettings.json` will be created in build folder after building
* Ensure JSON files are valid
* The application will fail to load data if configuration is missing or incorrect
* **For Visual Studio users** - the application will fail to load if project was build as Self-Contained with **Trim unused code** parameter

---

## Versioning

Current version: **1.3.0**

---

## Troubleshooting

### ❌ Application does not load data

Check:

* `appsettings.json` exists
* `Url` is a valid absolute URL
* `hymns.json` is valid JSON
* **For Visual Studio users** - make sure project was build as Self-Contained without **Trim unused code** parameter (`<PublishTrimmed>false</PublishTrimmed>`)

---
