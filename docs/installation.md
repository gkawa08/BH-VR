# Install BH-VR on Meta Quest

[Back to the README](../README.md) · [Use your own data](custom-data.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

## Install with SideQuest on Windows or macOS

You’ll need a Quest headset, a computer and a USB data cable. The app includes a sample simulation, so you can start without Python or Unity.

1. Enable **Developer Mode** using [Meta’s setup guide](https://developers.meta.com/horizon/documentation/unity/unity-env-device-setup/). On Windows, check whether you need a USB driver.
2. Install the [SideQuest Advanced Installer](https://sidequestvr.com/setup-howto). Download the `.apk` file under **Assets** in the [latest BH-VR release](https://github.com/gkawa08/BH-VR/releases/latest).
3. Open SideQuest and connect the unlocked headset. On macOS, allow the accessory to connect if prompted.
4. Put on the headset and approve **USB debugging**. If SideQuest cannot see your Quest, check the cable and the debugging prompt. Allowing file access alone is insufficient.
5. In SideQuest, select **Install APK file from folder on computer**, choose the downloaded file and wait for installation to finish.

## Launch and try the sample

Open **Unknown Sources** in the Quest app library and launch **BH-VR**. If you built from the v5.0 source tag, look for **NBodyVis** as well.

Choose **EN** or **JP**, follow the tutorial and select **Start Exploring** (探索を始める). Press **Play** to start the simulation. See [Basic controls](../README.md#basic-controls) to explore an event.

To return to the sample after importing data, close the app and move your dataset out of [the Quest data folder](custom-data.md#3-transfer-the-dataset-to-quest). Restart BH-VR.

## Other installation methods

### Install from the headset

If your headset offers a package installer, allow USB file access and copy the APK to `Download` using Windows File Explorer or [OpenMTP](https://github.com/ganeshrvel/openmtp) on macOS. Open **Files → Downloads** on Quest, select the APK and choose **Install**. If no installer appears, use SideQuest.

### Install with ADB

Install [Android SDK Platform Tools](https://developer.android.com/tools/releases/platform-tools), enable Developer Mode and approve USB debugging. In the download folder, run `adb devices` and confirm the Quest appears as `device`.

On Windows, replace `BH-VR_*.apk` with the downloaded filename. On macOS, the wildcard works if exactly one file matches.

```bash
adb install BH-VR_*.apk
```

For an update signed with the same key, use `adb install -r BH-VR_*.apk`. Back up imported data before uninstalling if the signatures differ.
