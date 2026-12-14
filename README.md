# BH-VR

BH-VR is a virtual reality app for exploring black-hole dynamics in globular cluster simulations on a Meta Quest headset. Watch the black-hole population evolve, revisit individual encounters and mergers in 3D, and inspect the simulation data behind each event. See [Kawashima, McNeill & Lee (2026)](https://arxiv.org/abs/2611.37586) for the scientific background.

The [BH-VR app](https://github.com/gkawa08/BH-VR/releases/latest) comes with a sample simulation you can explore as soon as you install it.

## Contents

- [What can you explore?](#what-can-you-explore)
- [Quick Play](#quick-play)
- [Basic controls](#basic-controls)
- [Installation and useful tools](#installation-and-useful-tools)
- [Science Mode](#science-mode)
- [Use your own NBODY6 data](#use-your-own-nbody6-data)
- [Unity development](#unity-development)
- [Citation](#citation)
- [Support and contributing](#support-and-contributing)

![Black holes moving through the BH-VR scene](screenshots/default_video.gif)

## What can you explore?

| What to explore | What to look for |
| --- | --- |
| **Black holes in the cluster** | Play the simulation snapshots to see where black holes of different masses are located and how they move through the cluster. |
| **Three-body encounters** | A single black hole, called the **interloper**, encounters a binary. In an `EXCHANGE`, the interloper replaces one member of the binary. In a `TRANSIENT EXCHANGE`, the original pair ends up together again. |
| **Binary black hole mergers** | Select `MERGE` to see the two black holes before the merger and the merger remnant afterwards. |

BH-VR uses stored simulation snapshots for black-hole positions and velocities and NBODY6 output logs for event times. The [Science Mode guide](docs/science-mode.md) explains how to interpret the data and graphics.

![Workflow from app download and tutorial to exploring cluster dynamics, exchanges, and mergers](docs/images/workflow-overview.png)

## Quick Play

1. Download the BH-VR app (the file ending in `.apk`) from [GitHub Releases](https://github.com/gkawa08/BH-VR/releases/latest).
2. Install the app on your Meta Quest using the [installation guide](docs/installation.md).
3. Open **BH-VR** from **Unknown Sources**. Choose **EN** or **JP** and select **Start Exploring** at the end of the tutorial.
4. Press **Play** to see the black holes move. The bundled sample loads automatically when no custom dataset is installed.

## Basic controls

For a first encounter, open **Select Event...**, choose an **EXCHANGE**, and press **Play**. Watch the red interloper approach the two magenta members of the binary. Press **Stop** to pause. Use the `<` button to go back one snapshot or the `>` button to go forward one snapshot.

### Controller and panel

| To do this | Use this control |
| --- | --- |
| Activate a button or slider | Point the controller ray at it and press the **trigger**. |
| Hide or reopen the main panel | Press **A**. |
| Move around the scene | Use the **left thumbstick** to move forward, backward, or sideways. |
| Move up or down in the scene | Hide the panel with **A**, then push the **right thumbstick** up or down. |
| Reposition the panel | Point the right controller at the panel’s grab bar. Hold the **right trigger** and move the controller to reposition the panel. Release the trigger to place it. The panel stays upright and faces you. |
| Restore your starting view | Select **Reset Camera** to reset your position and the panel. |

### Playback, display and event selection

![BH-VR main panel with playback, event selection, Science, and Follow controls](screenshots/Panel.png)

| Control | Action |
| --- | --- |
| **Play / Stop** | Start or pause playback. Playback loops after the final snapshot. |
| **Timeline** | Drag the slider to jump to a specific time. |
| `<` (previous snapshot) | Go back one snapshot. |
| `>` (next snapshot) | Go forward one snapshot. |
| **Select Event...** | Choose an exchange, transient exchange, or merger. The timeline jumps to shortly before the event and the participants are highlighted. |
| **Speed** | Adjust the playback rate. The slider uses a logarithmic scale, with the initial speed at the midpoint. |
| **Size** | Resize the black-hole spheres. Their diameters are scaled for visibility. |
| **Opacity** | Lower the opacity to see objects behind a sphere. A faint green grid marks the surface when you move inside one. |
| **Sky** | Choose a background from **Starfield**, **Galactic Band**, **White Room**, or **Passthrough** (on supported headsets). Passthrough shows your surroundings behind the simulation. |
| **Place on Table** / **AR Size** | With **Passthrough** selected, choose **Place on Table**, aim the right controller and press the right trigger to show the simulation. If no table is detected, adjust the distance with the right thumbstick. **AR Size** scales the whole display in centimetres. Choose another background to restore movement and Follow Mode. |
| **Pos: CoM / Pos: Raw** | Switch between cluster-centred and raw simulation coordinates. Exit Follow Mode first. |
| **Follow Mode / Exit Follow** | Follow a black hole or an available binary centre of mass, then leave the follow view. |
| **Science: ON/OFF** | Show or hide the data display when compatible science data are available. |
| **Help** | Reopen the tutorial. |

### Event colours

| Colour | Black hole shown |
| --- | --- |
| **Black** | Any black hole when no event is selected. |
| **Magenta** | A member of the original binary in an exchange or a pre-merger pair. |
| **Red** | The interloper in an `EXCHANGE` or any temporary interloper in a `TRANSIENT EXCHANGE`. |
| **Cyan** | The merger remnant after a `MERGE` event. |
| **Orange** | A member of the original pair in a `TRANSIENT EXCHANGE`. |

Selecting an event can bring you closer to the participants and move the panel with you. The first selection can also reduce the sphere size. The trajectory lines show smoothed paths around the selected event.

Other black holes are dimmed while an event is selected. If you hide the panel, the event countdown remains visible in the scene.

## Installation and useful tools

On Windows or macOS, use [SideQuest](https://sidequestvr.com/) to check your USB connection and install BH-VR. Open **Unknown Sources** in your Quest app library to launch the app. The guide also covers USB permissions, troubleshooting and how to return to the sample after loading your own data.

[Read the installation guide](docs/installation.md)

## Science Mode

Select an event and turn **Science** on. Point at the output and scroll with the thumbstick, or hold the trigger and drag. Depending on the available data, you can inspect participant IDs and masses, compare measurements before and after the event, and examine quantities such as orbital parameters and binding energy. The guide explains the difference between simulation logs, snapshot measurements, derived quantities, model references, and matched records, with worked exchange and merger examples.

[Read the Science Mode guide](docs/science-mode.md)

## Use your own NBODY6 data

Use the Python converter with compatible HDF5 snapshots and event logs from the same run. Download [`nbody_bh_data.py`](https://github.com/gkawa08/BH-VR/releases/latest) and run `python3 nbody_bh_data.py`. Follow the prompts to select your files and name the dataset.

Launch BH-VR once to create `files/NBODY_data/` on Quest. Use the converter’s ADB transfer option or copy `manifest.json` and the CSV files it lists directly into that directory. Restart BH-VR and check the **Data** label for the name you chose.

[Read the custom data guide](docs/custom-data.md)

## Unity development

Open this repository in Unity **6000.0.57f1** with Android Build Support to edit the scene, controls, or visualisation and build your own version of the app. The development guide covers the Unity version and Android setup, the main scripts, Quest builds, and a checklist for verifying a clean setup.

[Read the Unity development guide](docs/development.md)

## Citation

If you use BH-VR in research, please cite [Kawashima, McNeill & Lee (2026), *Investigating encounters between black holes in gravitational NBODY simulations of globular clusters using BH-VR*](https://arxiv.org/abs/2611.37586).

## Support and contributing

Use [GitHub Issues](https://github.com/gkawa08/BH-VR/issues) to ask a question, report a bug, or suggest a change. For bug reports, include the app version, Quest model, and steps to reproduce the issue. Contributions to the code and documentation are welcome through [pull requests](https://github.com/gkawa08/BH-VR/pulls).
