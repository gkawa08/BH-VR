# Edit and build the Unity project

[Back to the README](../README.md) · [Install the app](installation.md) · [Use your own data](custom-data.md) · [Science Mode](science-mode.md)

To run the published app, use the [installation guide](installation.md). To change the app itself, open the Unity project below, then [build for Quest](#build-for-quest).

## Development environment

In [Unity Hub](https://unity.com/download), install **Unity 6000.0.57f1** with **Android Build Support**, **Android SDK & NDK Tools** and **OpenJDK**. If the editor is missing from Hub, use the [Unity archive](https://unity.com/releases/editor/archive).

The Android build targets API 34 with a minimum of API 32. The project records its [editor version](../ProjectSettings/ProjectVersion.txt) and [package versions](../Packages/manifest.json). Check these first if Unity prompts you to upgrade or reports a missing dependency.

## Open the project

1. Download and extract the repository ZIP from GitHub or clone it with `git clone https://github.com/gkawa08/BH-VR.git`.
2. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Wait for Unity to import the assets. Open `Assets/Scenes/SampleScene.unity` and check the Console for errors.

The project includes a sample simulation. You can test it without Python or the original HDF5 files.

## Main project files

| Path | Role |
|---|---|
| `Assets/Scenes/SampleScene.unity` | Main XR scene and UI wiring. |
| `Assets/CsvVisualizer.cs` | Dataset loading, playback, event visualization, UI actions, follow modes, and Science Mode display. |
| `Assets/CsvVisualizer.Tabletop.cs` | Tabletop controls, display scaling and switching between tabletop and VR. |
| `Assets/QuestPassthroughBackground.cs` | Checks headset support and activates the passthrough layer. |
| `Assets/QuestTabletopPlacement.cs` | Right-controller placement and manual distance adjustment. |
| `Assets/ScienceModeData.cs` | Science CSV parsing and event/snapshot matching. |
| `Assets/TutorialController.cs` | Two-page English/Japanese tutorial, Help behaviour, layout, and legend graphics. |
| `Assets/VRExtraControls.cs` | Main-UI toggle and right-stick vertical movement. |
| `Assets/MainCanvasPlayerFacingGrab.cs` | Grabbable panel orientation. |
| `Assets/Editor/ScienceModeSetupEditor.cs` | Unity Editor command that creates or repairs the Science Mode scroll panel. |
| `Assets/StreamingAssets/NBODYVR_Data/` | Sample simulation included with the app. |
| `nbody_bh_data.py` | NBODY6-to-BH-VR conversion and optional ADB transfer. |

## Replace the bundled sample

To change the sample shipped with the app, copy `manifest.json` and its four CSV files from a [converted dataset](custom-data.md#generated-files) into `Assets/StreamingAssets/NBODYVR_Data/`, replacing the previous sample files. Rebuild the app.

To test a different simulation without rebuilding, [transfer it to the headset](custom-data.md#3-transfer-the-dataset-to-quest). External data take priority over the bundled sample.

## Edit visualization behaviour

Select the object containing `CsvVisualizer` and use its Inspector sections:

| Inspector section | Examples of configurable behaviour |
|---|---|
| **Settings** | History/event filenames, sphere prefab, scale multiplier, event pre-roll, size range, and XR origin. |
| **First Event Selection Size** | Whether and how much the first event selection reduces the sphere scale. |
| **Event Selection View** | Automatic event focus distance and whether the main panel follows the rig translation. |
| **Initial Demo Layout** | Initial playback rate, allowed rate range, view padding, minimum view distance, and panel placement. |
| **Scale Bar Settings** | Visibility, length, label, color, line width, and label placement. |
| **Colors** | Default, binary, interloper, post-merge, transient-exchange, and dim colors. |
| **Label & Callout Settings** | Label size, spread, screen-size compensation, and callout lines. |
| **Orbit Settings** | Past/future frame windows, line width, and smoothing. |
| **Science Mode Settings** | Units, pair lines, science filenames, matching tolerances, and KS/CHAIN mass tolerance. |
| **UI Linking / Follow Mode UI** | Scene references for sliders, buttons, text, dropdowns, and follow controls. |

## Edit the tutorial and panel

`TutorialController` stores separate English and Japanese pages, navigation text, black-hole legend labels, font sizes, and visual layout settings. The tutorial opens automatically when the scene starts, and **Help** reopens it.

The main panel is an XR grab interactable with `MainCanvasPlayerFacingGrab`. If its hierarchy or interaction components are replaced, reconnect the serialized references in `SampleScene`.

## Configure the Science Mode UI

With `SampleScene` open, use:

```text
Tools > BH-VR > Configure Science Mode
```

The editor command finds the scene's `CsvVisualizer` and `MainCanvas`, creates or updates `ScienceDataPanel`, adds its scroll viewport and TextMesh Pro content, reconnects the science references, and marks the scene dirty. Save the scene after running the command, then enter Play Mode to verify it.

The command sets legacy science filenames and playback defaults while configuring the scene; a loaded format-version-1 manifest overrides the runtime filenames and identifies playback time as Myr.

## Build for Quest

1. Enable Developer Mode and [authorize USB debugging](installation.md#install-with-adb) on the Quest. Unity can deploy directly over USB.
2. Open **File > Build Profiles** in the recorded Unity 6 editor and select **Android**. Switch to that platform and allow any reimport to finish.
3. Confirm that `Assets/Scenes/SampleScene.unity` is enabled in the scene list and that **Edit > Project Settings > Player > Product Name** is set to **BH-VR**.
4. Keep the package identifier `com.kawashima.bhvisualizer` consistent with the transfer path. If you change it, use the same value with the converter's `--package-name` option.
5. Select the connected Quest as the run device and choose **Build And Run**. Save the output as `BH-VR.apk` outside the source directories, for example as `Builds/BH-VR.apk`.

To install later, choose **Build** and use [SideQuest](installation.md#3-install-bh-vr) or [ADB](installation.md#install-with-adb).

Check that Unity uses its installed Android tools under **Settings/Preferences > External Tools** if it reports SDK, NDK, or JDK errors.

### Editor preview versus headset testing

On macOS, use **Build And Run** to test the Android app on Quest. Quest Link's direct Play-in-Editor VR workflow is Windows-only. On a compatible Windows PC, [Meta Quest Link](https://developers.meta.com/horizon/documentation/unity/unity-link/) can support faster iteration when the desktop XR configuration is set up. Android configuration alone does not guarantee a desktop VR preview.

Test the standalone build on Quest to verify controller input and sample loading.

### Signing and installed data

To update an installed Android app, sign the new build with the same key. A new development computer may have a different debug signing key from the one used for an existing installation.

If installation reports a signature mismatch, back up imported datasets before uninstalling anything. For repeated releases, use the project's established signing process and retain its signing key securely; do not commit private keystores or passwords. Alternatively, use a separate development package identifier to keep the test installation distinct, remembering that its external-data path also changes.

## Validate a clean setup

Use the GitHub source and bundled sample first, without copying untracked files or caches from the original machine:

1. Import the project without unresolved package or compilation errors.
2. Build and install the app.
3. Open the tutorial and start sample playback on the headset.
4. Select an exchange and a merger. In Science Mode, use the thumbstick to scroll to the middle of the output, stop, and scroll back. Test trigger dragging, Follow Mode, timeline controls, and camera reset.
5. Make one small visible UI change, rebuild, and confirm the changed build is running.
6. Separately convert and transfer a supported custom dataset, then restart the app and check that it takes priority over the sample.

Record the source commit, editor version, computer OS and architecture, headset model, and any errors. Mac and Windows validation should be recorded separately; this checklist is a test procedure, not a claim that both have already passed.
