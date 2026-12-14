# Install BH-VR on Meta Quest

[Back to the README](../README.md) · [Use your own data](custom-data.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

Download the **BH-VR app** from [GitHub Releases](https://github.com/gkawa08/BH-VR/releases/latest). Under **Assets**, choose the file ending in `.apk`. The app includes a sample simulation.

| How do you want to install the app? | What you need |
|---|---|
| [Install from your computer](#1-prepare-the-headset-and-computer) | SideQuest on Windows or macOS |
| [Copy the file and install from the headset](#install-from-the-headset) | File Explorer on Windows or OpenMTP on macOS, if your Quest can open the installer |
| [Use the command line](#install-with-adb) | Android SDK Platform Tools |

## 1. Prepare the headset and computer

1. Enable **Developer Mode** using [Meta’s headset setup instructions](https://developers.meta.com/horizon/documentation/unity/unity-env-device-setup/). On Windows, check the USB driver requirements.
2. Install the [SideQuest Advanced Installer](https://sidequestvr.com/setup-howto) on your computer.

## 2. Connect the headset

1. Open SideQuest and connect your unlocked Quest with a USB data cable. On a Mac, allow the accessory to connect if prompted.
2. Put on the headset and approve **USB debugging** for your computer.
3. Check that SideQuest shows your Quest as connected.

Allowing file access alone does not authorize USB debugging.

## 3. Install BH-VR

In SideQuest, select **Install APK file from folder on computer** and choose the BH-VR file you downloaded. Wait for the installation to finish.

## 4. Launch and try the sample

1. In the Quest app library, open **Unknown Sources** and launch **BH-VR**.
2. Choose **EN** or **JP** and follow the tutorial.
3. Select **Start Exploring**, then **Play**.

[Basic controls](../README.md#basic-controls) · [Science Mode](science-mode.md) · [Use your own NBODY6 data](custom-data.md)

## Other ways to install BH-VR

### Install from the headset

1. Connect your Quest by USB and allow **file access** in the headset.
2. Use **File Explorer** on Windows or [OpenMTP](https://github.com/ganeshrvel/openmtp) on macOS to copy the app file to the Quest’s `Download` folder.
3. In the headset, open **Files** → **Downloads** and select the file. If prompted, choose **Package Installer** and then **Install**.
4. [Launch BH-VR](#4-launch-and-try-the-sample).

If your Quest does not offer an installer, [use SideQuest](#1-prepare-the-headset-and-computer).

### Install with ADB

Install [Android SDK Platform Tools](https://developer.android.com/tools/releases/platform-tools). Enable Developer Mode, connect the headset by USB and approve USB debugging. SideQuest is optional for this method.

From the folder containing the downloaded file, run `adb devices`. Once the Quest appears as `device`, run the following command with your downloaded filename.

```bash
adb install BH-VR_v5.apk
```

To update an existing installation signed with the same key, use `adb install -r BH-VR_v5.apk`. [Launch BH-VR](#4-launch-and-try-the-sample) when the installation finishes.

## Return to the bundled sample

Close BH-VR, move your imported dataset out of `files/NBODY_data/` to a backup location, then restart the app. If a previous dataset still appears, check the [older dataset locations](custom-data.md#dataset-selection-and-fallback).

## Troubleshooting installation and startup

| Problem | What to check |
|---|---|
| SideQuest cannot find the headset | Check the data cable, Developer Mode, USB debugging prompt and any required Windows driver. |
| `adb` is not found | Add Platform Tools to your PATH or use the full path to the executable. |
| `adb devices` shows `unauthorized` | Put on the headset and approve USB debugging for this computer. |
| An update reports a signature mismatch | Back up your imported datasets before uninstalling. See [signing and installed data](development.md#signing-and-installed-data). |
| The wrong simulation loads or a dataset error appears | Check the **Data** label and the [dataset troubleshooting guide](custom-data.md#troubleshooting). |
