# Install, launch, and explore

[Back to the README](../README.md) · [Use your own data](custom-data.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

Install BH-VR from a Mac or Windows computer and explore the sample simulation on your Quest. The app includes everything you need to run the sample.

## 1. Prepare the headset and computer

These steps use [SideQuest](https://sidequestvr.com/) on Windows or macOS. You can also [install from the headset](#install-from-the-headset) or [use ADB](#install-with-adb).

1. Enable **Developer Mode** on your Quest using [Meta’s headset setup instructions](https://developers.meta.com/horizon/documentation/unity/unity-env-device-setup/). On Windows, check whether you need the USB driver listed there.
2. Install the **SideQuest Advanced Installer** on your computer. This version lets you install an app from a local file.
3. Download the BH-VR app from [GitHub Releases](https://github.com/gkawa08/BH-VR/releases/latest). Under **Assets**, choose the file ending in `.apk`. For v5.0, this is `BH-VR_v5.apk`.

## 2. Connect the headset

1. Open SideQuest on your computer. Turn on your Quest and unlock it.
2. Connect the headset with a USB cable that supports data transfer. On a Mac, allow the accessory to connect if prompted.
3. Put on the headset and select **Allow** when asked to allow USB debugging for your computer.
4. Check that SideQuest shows your headset as connected. If it doesn’t, check Developer Mode, the cable and any pending prompts in the headset.

USB file access and USB debugging are separate permissions. SideQuest needs USB debugging. On macOS, you can continue even if the headset does not appear in Finder.

## 3. Install BH-VR

In SideQuest, choose **Install APK file from folder on computer** and select the file you downloaded. Wait for the installation to finish before disconnecting your Quest.

## 4. Launch and try the sample

1. In the Quest app library, open **Unknown Sources** and launch **BH-VR**. Older versions may appear as **NBodyVis**.
2. Choose **EN** or **JP** in the two-page tutorial.
3. Select **Start Exploring**.
4. Press **Play**.
5. Select an event, inspect its participants, then try **Science** and **Follow Mode**.

BH-VR automatically loads the sample simulation when you have no custom dataset installed.

## Other ways to install BH-VR

### Install from the headset

1. Connect your Quest by USB and allow file access in the headset. On Windows, use File Explorer to copy the downloaded `.apk` file to the headset's `Download` folder. On Mac, use an Android file-transfer tool such as **ADB**, **OpenMTP**, or **SideQuest**.
2. Put on the headset, open its **Files** app, and find the file in **Downloads**.
3. Select the file. If the installer does not open, use the file’s three-dot menu and choose **Open with** → **Package Installer** or **Package Manager**.
4. Select **Install** and follow the headset's permission prompts.
5. After installation finishes, open the app from the sideloaded/unknown-source applications section.

The available menus depend on your headset software. If you cannot open the installer, use the SideQuest or ADB.

The Files-app installation route is described in [SideQuest's headset-installation instructions](https://sidequestvr.com/app/9473/sidequest-inside-); see also [AnExplorer's Meta Quest System Files instructions](https://anexplorer.io/install/apk-on-vr-headset).

### Install with ADB

Enable Developer Mode and authorize USB debugging as described above. You can check the connection from the terminal without opening SideQuest.

Install [Android SDK Platform Tools](https://developer.android.com/tools/releases/platform-tools). Open a terminal in the folder where you downloaded BH-VR and run these commands for v5.0, one at a time.

```bash
adb devices
adb install BH-VR_v5.apk
```

Check that `adb devices` lists your Quest as `device` before running the install command. If it shows `unauthorized`, approve the request in the headset.

Substitute the filename of your release if it differs. On Windows, PowerShell users running ADB from its extracted folder may need `./adb.exe` in place of `adb`. If Platform Tools is not on PATH on macOS, use `./adb` from its folder or its full path.

For an update signed with the same key, use:

```bash
adb install -r BH-VR_v5.apk
```

If installation reports an incompatible signature, do not uninstall the existing app before backing up any imported data you want to keep. A build made on another computer may use a different signing key; see [signing and installed data](development.md#signing-and-installed-data).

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
