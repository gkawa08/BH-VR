# Use your own NBODY6 data

[Back to the README](../README.md) · [Installation](installation.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

Download `nbody_bh_data.py` from the [same release](https://github.com/gkawa08/BH-VR/releases/latest) as your app. The script converts one simulation into a dataset you can transfer to Quest.

## 1. Locate your simulation files

Use snapshots and event logs from **the same run**. For example, if your first log is `NBODY6/outputs/0_output/output.dat`, select the folder above `0_output`.

| Prompt | Example | What to enter |
|---|---|---|
| Snapshot directory or HDF5 file | `NBODY6/snapdata.hdf5` | The file or its parent folder |
| Event log directory | `NBODY6/outputs` | The folder containing `0_output`, `1_output`, etc. |
| Dataset folder | `MyCluster` | A new output folder. Its name appears in BH-VR. |

Relative paths start in the script’s folder. Both input paths default to that folder independently. The output defaults to `NBODY_data`. Use ASCII letters, digits, underscores or hyphens for the folder name.

## 2. Run the converter

Install Python 3 and open a terminal in the folder containing the script.

**macOS**

```bash
python3 -m venv .venv
source .venv/bin/activate
python -m pip install numpy h5py
python nbody_bh_data.py
```

**Windows (PowerShell)**

```powershell
py -3 -m venv .venv
.\.venv\Scripts\python.exe -m pip install numpy h5py
.\.venv\Scripts\python.exe nbody_bh_data.py
```

1. Enter the three paths and choose **Y** to create the dataset or **N** to check the inputs only.
2. Review the filenames. At **Are these files correct?**, type **y**. Pressing Enter cancels.
3. Check the printed mass, length, velocity and time conversions against your simulation. If the log lacks `PHYSICAL SCALING`, the script can fall back to defaults.
4. At **Ready**, check the snapshot, black hole and event counts. See `nbody_pipeline_report.json` for warnings and missing measurements.

The script asks before replacing an existing dataset and keeps a backup. Run `python nbody_bh_data.py --help` for all options, including `--check-only` and `--no-transfer`. In PowerShell, use `.\.venv\Scripts\python.exe` in place of `python`.

## 3. Transfer the dataset to Quest

Launch BH-VR once and close it. This creates the following folder on Quest.

```text
/sdcard/Android/data/com.kawashima.bhvisualizer/files/NBODY_data/
```

At **Transfer this dataset folder to Quest?**, choose one method.

- **Y — automatic.** Connect the headset and [authorize USB debugging](installation.md#install-with-adb). The script uses ADB and asks before backing up and replacing existing data.
- **N — manual.** In SideQuest, move any previous data to a backup location. Copy `manifest.json`, `bh_history.csv`, `bh_events.csv`, `science_events.csv` and `science_cluster_dynamics.csv` directly into `NBODY_data/`. Keep the report on your computer.

Restart BH-VR. For the example above, the panel should show **Data: MyCluster**. The folder on Quest stays named `NBODY_data`.

If transfer fails, check `adb devices` and retry without converting again.

```bash
python nbody_bh_data.py --transfer-only --output-dir MyCluster
```

If an older simulation still loads after you remove the dataset, check for legacy data in `files/datasets/` or directly under `files/`.

## Input format

- **Snapshots.** The script looks for `snapdata.hdf5` or `snapsdata.hdf5`. For another filename, enter the file path. Each `snap_*` group needs a single time `t` and equal-length arrays `id`, `m`, `kw`, `x`, `y`, `z`, `vx`, `vy` and `vz`. A valid `N` limits physical particles to rows `0:N`.
- **Particle selection.** Use positive integer IDs and finite positions and velocities. The default black hole type is `kw = 14`. Cluster statistics use stellar types 0–15 and positive masses. **The converter filters out masses above 1 (within numerical tolerance) before applying the mass conversion.** If your file already uses solar masses, `--mass-conv 1` cannot recover excluded particles.
- **Logs.** The script reads `*_output/output.dat` in numeric order. If absent, it tries `*_output.dat`, then `output.dat`. Only the first matching layout is used.

See [Science Mode](science-mode.md) for the meaning and limitations of the measurements.
