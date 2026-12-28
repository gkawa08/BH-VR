# Use your own NBODY6 data

[Back to the README](../README.md) · [Installation](installation.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

Download `nbody_bh_data.py` from the [same release](https://github.com/gkawa08/BH-VR/releases/latest) as your app. The script converts one simulation into a dataset you can transfer to Quest.

## 1. Locate your simulation files

Use snapshots and event logs from **the same run**. The example below assumes the script’s folder contains `NBODY6/snapdata.hdf5` and `NBODY6/outputs/0_output/output.dat`. For the event logs, enter the parent folder `NBODY6/outputs` so the script can also find `1_output`, `2_output`, and so on.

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

### Answer the prompts

Type your own paths after each prompt and press **Enter**. The example creates a dataset named `MyCluster`. Choose **N** to check the input format only.

```text
Enter snapshot directory or HDF5 file [default: .]: NBODY6/snapdata.hdf5
Enter event log directory (containing *_output folders or .dat logs) [default: .]: NBODY6/outputs
Dataset folder [default: NBODY_data]: MyCluster

Choose what to do:
  [Y] Create the visualization dataset
  [N] Check the input data format only
Enter Y or N [default: Y]: Y
```

Relative paths start in the script’s folder. Pressing **Enter** accepts the default shown in brackets. Use ASCII letters, digits, underscores or hyphens for the dataset name.

Review the HDF5 file, output folder and list of logs. Type **y** only if they are correct. Pressing **Enter** here cancels the run.

```text
Are these files correct? (y/n) [default: n]: y
```

Check the printed units and scaling factors against your simulation. If the log lacks `PHYSICAL SCALING`, the script can fall back to defaults. If the local dataset folder already exists, type **y** to back it up and replace it, or press **Enter** to cancel.

```text
Dataset folder exists. Keep a backup and replace? (y/n) [default: n]:
```

At **Ready**, check the snapshot, black hole and event counts. See `nbody_pipeline_report.json` for warnings and missing measurements.

Run `python nbody_bh_data.py --help` for all options, including `--check-only` and `--no-transfer`. In PowerShell, use `.\.venv\Scripts\python.exe` in place of `python`.

## 3. Transfer the dataset to Quest

Launch BH-VR once and close it. This creates the following folder on Quest.

```text
/sdcard/Android/data/com.kawashima.bhvisualizer/files/NBODY_data/
```

After conversion, the script offers to transfer the dataset. This example uses ADB.

```text
Transfer this dataset folder to Quest? (y/n) [default: y]: y
```

- **Y — automatic.** Connect the headset and [authorize USB debugging](installation.md#install-with-adb) before answering **y**.
- **N — manual.** In SideQuest, move any previous data to a backup location. Copy `manifest.json`, `bh_history.csv`, `bh_events.csv`, `science_events.csv` and `science_cluster_dynamics.csv` directly into `NBODY_data/`. Keep the report on your computer.

If the Quest folder already contains data, automatic transfer asks for confirmation. Type **y** to keep a backup and replace the dataset, or press **Enter** to cancel the transfer.

```text
Quest dataset already exists. Keep a backup and replace? (y/n) [default: n]:
```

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
