# Install, launch, and explore

[Back to the README](../README.md) · [Use your own data](custom-data.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

Install BH-VR from a Mac or Windows computer and explore the sample simulation on your Quest. The app includes everything you need to run the sample.

## 1. Prepare the headset and computer

You need:

- A Meta Quest headset with its controllers.
- A computer with an internet connection.
- A USB cable that supports data transfer; Thunderbolt is not required.
- The BH-VR app from [GitHub Releases](https://github.com/gkawa08/BH-VR/releases/latest). Under **Assets**, choose the file ending in `.apk`. For v5.0, this is `BH-VR_v5.apk`.

If you plan to install BH-VR inside the headset, use one of these tools to copy the installation file.

| Computer | File-transfer method |
|---|---|
| **Windows** | Use the built-in File Explorer after allowing USB file access on the headset. No additional file-transfer application is normally needed. |
| **Mac** | Use an Android file-transfer tool such as [ADB](https://developer.android.com/tools/adb), [OpenMTP](https://openmtp.ganeshrvel.com/), or [SideQuest](https://sidequestvr.com/). Finder alone does not provide this MTP file-transfer workflow. |

You can also [install BH-VR directly from your computer](#alternative-install-from-the-computer) with SideQuest or Android Debug Bridge (ADB).

For ADB-based installation, enable developer mode and follow Meta's current [headset setup instructions](https://developers.meta.com/horizon/documentation/unity/unity-env-device-setup/). Windows users should also check the ADB driver requirements in that guide. For the Files-app route, follow any installation-permission prompts shown by the headset; availability and menu names depend on its OS version and settings.

## 2. Connect the headset

1. Turn on and unlock the headset.
2. Connect it to the computer with the USB data cable.
3. Put on the headset and allow USB file/data access when prompted.
4. Open the headset's internal storage in Windows File Explorer or in your Mac transfer application.

If you use ADB or SideQuest instead, enable developer mode, approve this computer's USB-debugging authorization inside the headset, and check that the application recognizes the device. With ADB, run:

   ```bash
   adb devices
   ```

An authorized device is listed with status `device`. If it is `unauthorized`, approve the request inside the headset. If no device is listed, check the cable, developer mode, and, on Windows, the device driver.

USB file access and USB-debugging authorization are separate permissions. Allow file/data access inside the headset when using Windows File Explorer or OpenMTP. USB debugging is needed for ADB and SideQuest. On macOS, the headset does not need to appear in Finder for those tools to work.

## 3. Install BH-VR

### Install from the headset

1. On Windows, use File Explorer to copy the downloaded `.apk` file to the headset's `Download` folder. On Mac, use an Android file-transfer tool such as **ADB**, **OpenMTP**, or **SideQuest**.
2. Put on the headset, open its **Files** app, and find the file in **Downloads**.
3. Select the file. If the installer does not open, use the file’s three-dot menu and choose **Open with** → **Package Installer** or **Package Manager**.
4. Select **Install** and follow the headset's permission prompts.
5. After installation finishes, open the app from the sideloaded/unknown-source applications section.

The available menus depend on your headset software. If you cannot open the installer, use the computer-based method below.

The Files-app installation route is described in [SideQuest's headset-installation instructions](https://sidequestvr.com/app/9473/sidequest-inside-); see also [AnExplorer's Meta Quest System Files instructions](https://anexplorer.io/install/apk-on-vr-headset).

### Alternative: install from the computer

In **SideQuest**, choose **Install APK** and select the downloaded file.

If you prefer the command line, install [Android SDK Platform Tools](https://developer.android.com/tools/releases/platform-tools). Open a terminal in the folder where you downloaded BH-VR and run the following command for v5.0.

```bash
adb install BH-VR_v5.apk
```

Substitute the filename of your release if it differs. On Windows, PowerShell users running ADB from its extracted folder may need `./adb.exe` in place of `adb`. If Platform Tools is not on PATH on macOS, use `./adb` from its folder or its full path.

For an update signed with the same key, use:

```bash
adb install -r BH-VR_v5.apk
```

If installation reports an incompatible signature, do not uninstall the existing app before backing up any imported data you want to keep. A build made on another computer may use a different signing key; see [signing and installed data](development.md#signing-and-installed-data).

## 4. Launch and try the sample

1. Open the headset's sideloaded/unknown-source applications section and launch **BH-VR**. Older versions may appear as **NBodyVis**.
2. Choose **EN** or **JP** in the two-page tutorial.
3. Select **Start Exploring**.
4. Press **Play**.
5. Select an event, inspect its participants, then try **Science** and **Follow Mode**.

BH-VR automatically loads the sample simulation when you have no custom dataset installed.

## Return to the bundled sample

At startup, external data take priority over the bundled sample. Closing the app and moving your imported dataset out of the active location lets you return to the sample without deleting it.

The app checks these locations in order:

1. The custom dataset directly under:

   ```text
   /sdcard/Android/data/com.kawashima.bhvisualizer/files/NBODY_data/
   ```

2. Legacy dataset subfolders with a manifest under `files/datasets/`.

3. The older root-level CSV layout under:

   ```text
   /sdcard/Android/data/com.kawashima.bhvisualizer/files/
   ```

4. The bundled sample included with the app.

Close BH-VR and move active imported data from these locations to a separate storage location or a computer. Then restart the app. BH-VR recreates an empty `NBODY_data` directory if needed.

## Troubleshooting installation and startup

| Symptom | What to check |
|---|---|
| The computer cannot see the headset | Developer mode, USB-debugging authorization, a data-capable cable, and Windows drivers where required. |
| `adb` is not found | Add Platform Tools to PATH or use the executable's full path. SideQuest is an alternative. |
| `unauthorized` in `adb devices` | Put on the headset and approve this computer. |
| App update fails with a signature error | Use a consistently signed release or follow the backup-first instructions in the development guide. |
| Files does not offer a way to install the app | Menu availability varies by headset OS and settings. Use SideQuest or ADB from the computer instead. |
| The sample is not displayed | Check for an imported dataset or legacy root-level CSV files. |
| The wrong imported run loads | Check the `Data:` label and the manifest in `NBODY_data`. If you are using the legacy layout, the first eligible dataset subfolder in sorted path order is selected. |
| A dataset-format or units error appears | Use a complete dataset generated by the matching converter; see the custom-data guide. |
| Science details are unavailable | Select an event and check that its measurements exist in the dataset. Some events can be visualized without complete PRE/POST science measurements. |

When reporting a problem, include your computer’s operating system, Quest model, BH-VR version and the step where you got stuck.

## Controls reference

See [Basic controls](../README.md#basic-controls) for controller actions, playback, event colours, and tabletop placement.
