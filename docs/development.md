# Edit and build the Unity project

[Back to the README](../README.md) · [Install the app](installation.md) · [Use your own data](custom-data.md) · [Science Mode](science-mode.md)

## Open the project

1. In [Unity Hub](https://unity.com/download), install **Unity 6000.0.57f1** with **Android Build Support**, **Android SDK & NDK Tools** and **OpenJDK**. The [Unity archive](https://unity.com/releases/editor/archive) lists older editors.
2. Download and extract the [repository](https://github.com/gkawa08/BH-VR) or run `git clone https://github.com/gkawa08/BH-VR.git`.
3. Add the folder containing `Assets`, `Packages` and `ProjectSettings` to Unity Hub. Open `Assets/Scenes/SampleScene.unity` and check the Console after import.

The bundled simulation runs without Python or the original HDF5 files. For version details, see [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt) and [Packages/manifest.json](../Packages/manifest.json).

## Where to make changes

| To change | Start here |
|---|---|
| Playback, event colours, trajectories or camera behaviour | Select the object with [CsvVisualizer](../Assets/CsvVisualizer.cs) in the scene and edit its Inspector settings. |
| Tutorial text and layout | [TutorialController.cs](../Assets/TutorialController.cs) |
| Science Mode | [ScienceModeData.cs](../Assets/ScienceModeData.cs) reads the tables. `CsvVisualizer.cs` displays the measurements. |
| Tabletop view and passthrough | [CsvVisualizer.Tabletop.cs](../Assets/CsvVisualizer.Tabletop.cs), [QuestTabletopPlacement.cs](../Assets/QuestTabletopPlacement.cs) and [QuestPassthroughBackground.cs](../Assets/QuestPassthroughBackground.cs) |
| Data conversion and transfer | [nbody_bh_data.py](../nbody_bh_data.py) |

To replace the bundled sample, copy `manifest.json` and the four CSV files from a [converted dataset](custom-data.md) into `Assets/StreamingAssets/NBODYVR_Data/` and rebuild. To test data without rebuilding, [transfer it to Quest](custom-data.md#3-transfer-the-dataset-to-quest). External data take priority.

## Build for Quest

1. [Connect the Quest and approve USB debugging](installation.md#install-with-adb).
2. In **File → Build Profiles**, select **Android** and switch platforms. Make sure `Assets/Scenes/SampleScene.unity` is enabled.
3. Under **Edit → Project Settings → Player**, check the [project settings](../ProjectSettings/ProjectSettings.asset). Use **BH-VR** as the product name, `com.kawashima.bhvisualizer` as the package identifier, minimum API 32 and target API 34.
4. Select the headset as the run device and choose **Build And Run**. Save the APK outside `Assets`, for example as `Builds/BH-VR.apk`. To install later, choose **Build** and follow the [installation guide](installation.md).
5. On Quest, start playback and select an event. Check controller input and Science Mode scrolling.

### Signing and installed data

Use the same signing key for updates. Back up imported data before uninstalling an existing build. For a separate test installation, change the package identifier and pass that same identifier to the converter with `--package-name`.
