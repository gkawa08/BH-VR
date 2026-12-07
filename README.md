# BH-VR

BH-VR is a virtual reality app for exploring black-hole dynamics in globular cluster simulations on a Meta Quest headset. Watch the black-hole population evolve, revisit individual encounters and mergers in 3D, and inspect the simulation data behind each event. See [Kawashima, McNeill & Lee (2026)](https://arxiv.org/abs/2611.37586) for the scientific background.

The [released APK](https://github.com/gkawa08/BH-VR/releases) includes a sample dataset ready to explore after installation.

## Contents

- [What can you explore?](#what-can-you-explore)
- [Quick Play](#quick-play)
- [Basic controls](#basic-controls)
- [Installation and useful tools](#installation-and-useful-tools)
- [Science Mode](#science-mode)
- [Use your own NBODY6 data](#use-your-own-nbody6-data)
- [Unity development](#unity-development)
- [Future extensions](#future-extensions)
- [Citation](#citation)
- [Support and contributing](#support-and-contributing)

![Black holes moving through the BH-VR scene](screenshots/default_video.gif)

## What can you explore?

| What to explore | What to look for |
| --- | --- |
| **Black holes in the cluster** | Play the simulation snapshots to see where black holes of different masses are located and how they move through the cluster. |
| **Three-body encounters** | Select an `EXCHANGE` event to follow the original binary and an incoming black hole before and after a change of companion. A `TRANSIENT EXCHANGE` entry shows an encounter whose grouped records return to the original pair. |
| **Binary black-hole mergers** | Select a `MERGE` event to inspect the two black holes before a recorded merger and the remnant afterward. |

BH-VR uses stored simulation snapshots for black-hole positions and velocities and NBODY6 output logs for event times. The [Science Mode guide](docs/science-mode.md) explains how to interpret the data and graphics.

![Workflow from APK download and tutorial to exploring cluster dynamics, exchanges, and mergers](docs/images/workflow-overview.png)

## Quick Play

1. Download the APK from [GitHub Releases](https://github.com/gkawa08/BH-VR/releases).
2. Install the APK on your Meta Quest using the [installation guide](docs/installation.md).
3. Open **BH-VR** from **Unknown Sources**. Choose **EN** or **JP** and select **Start Exploring** at the end of the tutorial.
4. Press **Play** to see the black holes move. The bundled sample loads automatically when no custom dataset is installed.

## Basic controls

### Controller and panel

| To do this | Use this control |
| --- | --- |
| Activate a button or slider | Point the controller ray at it and press the **trigger**. |
| Hide or reopen the main panel | Press **A**. |
| Move around the scene | Use the **left thumbstick** to move forward, backward, or sideways. |
| Move up or down in the scene | Hide the panel with **A**, then push the **right thumbstick** up or down. |
| Reposition the panel | Point the left controller at the panel and hold its **grip button** while you move it. Release the grip to place the panel. It stays upright and faces you. |
| Restore your starting view | Select **Reset Camera** to reset your position and the panel. |

### Playback and event selection

![BH-VR main panel with playback, event selection, Science, and Follow controls](screenshots/Panel.png)

| Control | Action |
| --- | --- |
| **Play / Stop**, **Timeline**, **&lt; / &gt;** | Start or stop playback, jump to a time, or step through stored frames. |
| **Select Event...** | Choose an exchange, transient exchange, or merger. The timeline jumps to shortly before the event and the participants are highlighted. |
| **Speed / Size** | Adjust playback speed or the display size of black-hole markers. |
| **Pos: CoM / Pos: Raw** | Switch between cluster-centred and raw simulation coordinates. |
| **Follow Mode / Exit Follow** | Follow a black hole or an available binary centre of mass, then leave the follow view. |
| **Science: ON/OFF** | Show or hide the data display when compatible science data are available. |
| **Help** | Reopen the tutorial. |

### Event colours

| Colour | Black hole shown |
| --- | --- |
| **Black** | Any black hole when no event is selected. |
| **Magenta** | A member of the selected binary. |
| **Red** | The incoming black hole in an `EXCHANGE` event. |
| **Cyan** | The remnant after a `MERGE` event. |
| **Orange** | A participant in a `TRANSIENT EXCHANGE` event. |

Other black holes are dimmed while an event is selected.

## Installation and useful tools

Set up the headset and install the released APK from Windows or macOS. The guide covers USB permissions, file transfer with Windows File Explorer or OpenMTP, installation with ADB or SideQuest, troubleshooting, and how to return to the bundled sample after using custom data.

[Read the installation guide](docs/installation.md)

## Science Mode

Turn **Science** on after selecting an event. Depending on the available data, you can inspect participant IDs and masses, compare measurements before and after the event, and examine quantities such as orbital parameters and binding energy. The guide explains the difference between simulation logs, snapshot measurements, derived quantities, model references, and matched records, with worked exchange and merger examples.

[Read the Science Mode guide](docs/science-mode.md)

## Use your own NBODY6 data

Use the Python converter with compatible HDF5 snapshots and event logs from the same run. Copy the generated dataset folder to your Quest and restart BH-VR to explore it in the installed app. The guide includes the supported input layouts, a worked conversion example, the transfer location, and troubleshooting.

[Read the custom data guide](docs/custom-data.md)

## Unity development

Open the Unity project to edit the scene, controls, or visualisation and build your own APK. The development guide covers the Unity version and Android setup, the main scripts, Quest builds, and a checklist for verifying a clean setup.

[Read the Unity development guide](docs/development.md)

## Future extensions

## Citation

If you use BH-VR in research, please cite [Kawashima, McNeill & Lee (2026), *Investigating encounters between black holes in gravitational NBODY simulations of globular clusters using BH-VR*](https://arxiv.org/abs/2611.37586).

## Support and contributing

Use [GitHub Issues](https://github.com/gkawa08/BH-VR/issues) to ask a question, report a bug, or suggest a change. For bug reports, include the app version, Quest model, and steps to reproduce the issue. Contributions to the code and documentation are welcome through [pull requests](https://github.com/gkawa08/BH-VR/pulls).
