# BH-VR

BH-VR lets you explore black-hole dynamics in simulated globular clusters on Meta Quest. Watch encounters and mergers in 3D, then inspect the data behind each event. The app includes a sample simulation.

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
| **Black holes in the cluster** | Track how black holes of different masses move through the cluster. |
| **Three-body encounters** | A single black hole, called the **interloper**, encounters a binary. In an `EXCHANGE`, the interloper replaces one member of the binary. In a `TRANSIENT EXCHANGE`, the original pair ends up together again. |
| **Binary black hole mergers** | Select `MERGE` to see the binary before the merger and the remnant afterwards. |

BH-VR uses stored simulation snapshots for black-hole positions and velocities and NBODY6 output logs for event times. Trajectory lines show smoothed paths.

![Workflow from app download and tutorial to exploring cluster dynamics, exchanges, and mergers](docs/images/workflow-overview.png)

## Quick Play

1. Download the BH-VR app (the file ending in `.apk`) from [GitHub Releases](https://github.com/gkawa08/BH-VR/releases/latest).
2. Install the app on your Meta Quest using the [installation guide](docs/installation.md).
3. Open **BH-VR** from **Unknown Sources**. Choose **EN** or **JP** and select **Start Exploring** at the end of the tutorial.
4. Press **Play**.

## Basic controls

Try **Select Event...** → **EXCHANGE**, then press **Play**. Watch the red interloper approach the magenta binary.

### Controller and panel

| To do this | Use this control |
| --- | --- |
| Select a control | Point at it and press the **trigger**. |
| Show or hide the panel | Press **A**. |
| Reposition the panel | Aim at the grab bar and hold the **right trigger** to drag the panel. |
| Move around | Use the **left thumbstick**. |
| Move up or down | Hide the panel with **A**, then use the **right thumbstick**. |
| Reset your view and panel | Select **Reset Camera**. |

### Playback, display and event selection

![BH-VR main panel with playback, event selection, Science, and Follow controls](screenshots/Panel.png)

| Control | Action |
| --- | --- |
| **Play / Stop**, **Timeline** | Drag the timeline to jump to a time. Pause with **Stop**, then press `<` for the previous snapshot or `>` for the next. |
| **Select Event...** | Jump to just before an encounter or merger. |
| **Size** and **Opacity** | Adjust sphere size and transparency. Sphere sizes are exaggerated for visibility. |
| **Sky** | Choose **Starfield**, **Galactic Band**, **White Room**, or **Passthrough**. Passthrough shows your surroundings. |
| **Place on Table** | In **Passthrough**, select **Place on Table**, aim at a table and press the **right trigger**. **AR Size** scales the whole simulation. Switch backgrounds to resume movement and Follow Mode. |
| **Pos: CoM / Pos: Raw** | Exit Follow Mode to switch between cluster-centred and raw simulation coordinates. |
| **Follow Mode** | Follow a black hole or a binary’s centre of mass. |

### Event colours

| Colour | Black hole shown |
| --- | --- |
| **Magenta** | A member of the original binary in an exchange or a pre-merger pair. |
| **Red** | The interloper in an `EXCHANGE` or any temporary interloper in a `TRANSIENT EXCHANGE`. |
| **Cyan** | The merger remnant after a `MERGE` event. |
| **Orange** | A member of the original pair in a `TRANSIENT EXCHANGE`. |

## Installation and useful tools

Use [SideQuest](https://sidequestvr.com/) on Windows or macOS to install BH-VR. See the [installation guide](docs/installation.md) for USB setup and troubleshooting.

## Science Mode

Select an event and turn **Science** on to inspect available data such as masses, velocities and orbital properties. Point at the panel and scroll with the thumbstick, or hold the trigger and drag.

[See worked examples of an exchange and a merger](docs/science-mode.md)

## Use your own NBODY6 data

Run [`nbody_bh_data.py`](https://github.com/gkawa08/BH-VR/releases/latest) with HDF5 snapshots and event logs from the same simulation. Launch BH-VR once to create `files/NBODY_data/` on Quest, then transfer the dataset using ADB or SideQuest.

[Prepare and transfer your dataset](docs/custom-data.md)

## Unity development

To build BH-VR, open the project in Unity **6000.0.57f1** with Android Build Support. See the [Unity development guide](docs/development.md).

## Citation

If you use BH-VR in research, please cite [Kawashima, McNeill & Lee (2026), *Investigating encounters between black holes in gravitational NBODY simulations of globular clusters using BH-VR*](https://arxiv.org/abs/2611.37586).

## Support and contributing

Use [GitHub Issues](https://github.com/gkawa08/BH-VR/issues) to ask a question, report a bug, or suggest a change. For bug reports, include the app version, Quest model, and steps to reproduce the issue. Contributions to the code and documentation are welcome through [pull requests](https://github.com/gkawa08/BH-VR/pulls).
