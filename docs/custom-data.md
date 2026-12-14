# Use your own NBODY6 data

[Back to the README](../README.md) · [Installation](installation.md) · [Unity development](development.md) · [Science Mode](science-mode.md)

Download [`nbody_bh_data.py` from GitHub Releases](https://github.com/gkawa08/BH-VR/releases/latest). The converter reads your simulation files and creates a separate folder for BH-VR.

## 1. Locate your simulation files

Use snapshots and logs from the **same run**. For example, if your files are `NBODY6/snapdata.hdf5` and `NBODY6/outputs/0_output/output.dat`, enter these paths when prompted.

| Prompt | Example | What to select |
|---|---|---|
| Snapshot directory or HDF5 file | `NBODY6/snapdata.hdf5` | The file itself or its parent folder |
| Event log directory | `NBODY6/outputs` | The folder containing `0_output`, `1_output`, etc. |
| Dataset folder | `MyCluster` | A new output folder. Its name appears on the Quest panel. |

Relative paths start in the folder containing the script. Each input defaults independently to that folder (`.`). You can also enter absolute paths.

## 2. Run the converter

Open a terminal in the folder containing the script. With Python 3 installed, run the commands for your computer.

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

1. Enter the three paths above, substituting your own.
2. Choose **Y** to create the dataset or **N** to check the input format only.
3. Review the HDF5 file and log list. At **Are these files correct?**, type **y** to proceed. Pressing Enter cancels.
4. When **Ready** appears, check the snapshot, black hole and event counts. If detailed records are missing, see `nbody_pipeline_report.json`.

If the output folder already exists, the converter asks before backing it up and replacing it. Your simulation files are unchanged.

## 3. Transfer the dataset to Quest

Launch BH-VR once, then close it. The app creates this folder on the headset:

```text
/sdcard/Android/data/com.kawashima.bhvisualizer/files/NBODY_data/
```

At **Transfer this dataset folder to Quest?**, choose one of these options.

| Choice | What to do |
|---|---|
| **Y** — automatic transfer | Connect your Quest and [authorize USB debugging](installation.md#install-with-adb). The converter looks for ADB on PATH, in Android SDK locations and in Unity Hub installations on macOS. It asks before backing up and replacing an existing dataset. |
| **N** — manual transfer | In SideQuest, move any previous dataset aside. Copy `manifest.json` and the four CSV files directly into `NBODY_data/`. Keep `nbody_pipeline_report.json` on your computer. |

The folder on Quest stays named **NBODY_data**. For the example above, restart BH-VR and check that the panel shows **Data: MyCluster**.

### Retry a transfer

If conversion succeeded but transfer failed, reuse the local folder. Run this command with the same Python interpreter as in step 2.

```bash
python nbody_bh_data.py --transfer-only --output-dir MyCluster
```

On Windows, replace `python` with `.\.venv\Scripts\python.exe` if you used the PowerShell setup above.

## Input format

- **Snapshots:** `snapdata.hdf5`. The converter also recognizes `snapsdata.hdf5`. For another filename, enter its full path or use `--hdf5`.
- **Event logs:** select the parent directory containing `0_output/output.dat`, `1_output/output.dat`, and any further `*_output/output.dat` files. The converter reads those files in numeric order. If there are no such files, it reads `*_output.dat` files in the selected directory, or falls back to a single `output.dat`. It uses the first matching layout to avoid reading duplicate copies of the logs.

The converter validates that the HDF5 file contains `snap_*` groups. Each snapshot group must provide `id`, `m`, `kw`, `x`, `y`, `z`, `vx`, `vy`, `vz`, and a scalar `t`. If a valid `N` value is present, rows `0:N` are treated as physical particles; otherwise the array length is used.

By default, the converter selects `kw == 14` as black holes. Use `--bh-type` only if the stellar-type convention in your data is different.

## Generated files

| File | Purpose |
|---|---|
| `manifest.json` | Dataset format version, filenames, units, source filename, counts, and warnings. |
| `bh_history.csv` | Black-hole time, ID, mass, velocity, position, and representation. |
| `bh_events.csv` | Parsed merger, escape-log, net exchange, and transient-exchange records. The Unity event menu currently displays only merger and exchange-family records. |
| `science_events.csv` | Resolved exchange, transient-exchange, and merger measurements used by Science Mode. |
| `science_cluster_dynamics.csv` | Snapshot time, tidal radius, half-mass radius, centre, centre velocity, RMS speed, dispersion, and quality fields. |
| `nbody_pipeline_report.json` | Local conversion diagnostics. The automatic Quest transfer sends the manifest and the CSV files it lists. |

The current Unity loader accepts dataset format version `1` with these exact units:

| Quantity | Manifest value |
|---|---|
| Time | `Myr` |
| Length | `pc` |
| Mass | `M_sun` |
| Velocity | `km/s` |

Check the scaling factors, warnings and skipped records in `nbody_pipeline_report.json`. An event can appear in BH-VR even when detailed Science Mode measurements are unavailable.

## Optional command-line settings

You can also supply paths and conversion settings as command-line options. This remains a guided operation: the current script still asks you to confirm the input-file list.

For example, to build locally without the transfer prompt, run this command in a Bash shell:

```bash
python nbody_bh_data.py \
  --data-dir NBODY6 \
  --log-dir NBODY6/outputs \
  --output-dir MyCluster \
  --no-transfer
```

Relative input and output paths are resolved relative to the directory containing `nbody_bh_data.py`. The output folder's basename may contain letters, numbers, underscores, and hyphens. It must not contain the input directory.

Useful options are:

| Option | Purpose |
|---|---|
| `--data-dir PATH` | Select the HDF5 file or its containing directory. |
| `--log-dir DIR` | Select the parent of the `*_output` folders or the directory containing flat `.dat` logs. Its default is the script directory, including when `--data-dir` points elsewhere. |
| `--output-dir DIR` | Name the generated dataset folder. |
| `--hdf5 FILE` | Select a particular HDF5 filename inside `--data-dir`. Without it, the script looks for `snapdata.hdf5` and then `snapsdata.hdf5`. |
| `--check-only` | Validate the HDF5 structure and parse the logs without writing or transferring a dataset. |
| `--no-transfer` | Build locally without offering the ADB transfer step. |
| `--transfer-only` | Transfer an existing dataset folder selected with `--output-dir`. The default folder is `NBODY_data`. |
| `--force` | Skip the local dataset-replacement confirmation; the previous folder is still retained as a timestamped backup. The input-file confirmation still applies. |
| `--max-time-myr VALUE` | Include only snapshots and parsed log records at or before this physical time. |
| `--workers N` | Set the number of snapshot-processing worker processes. The automatic default is at most four. |
| `--bh-type N` | Select the stellar type to export; the default is `14`. |
| `--mass-conv VALUE` | Override the detected mass conversion to solar masses. |
| `--length-conv VALUE` | Override the detected length conversion to parsecs. |
| `--velocity-conv VALUE` | Override the detected velocity conversion to kilometres per second. |
| `--time-conv VALUE` | Override the detected time conversion to Myr. |
| `--science-search-window VALUE` | Set the maximum PRE/POST event-search window in Myr; the default is `50`. |
| `--exchange-group-tolerance VALUE` | Set the time tolerance used to group exchange diagnostics; the default is `0.001` Myr. |
| `--composite-mass-tolerance VALUE` | Set the relative mass tolerance for conservative KS/CHAIN proxy reconstruction; the default is `0.02`. |
| `--package-name NAME` | Override the Android package used for ADB transfer; the default is `com.kawashima.bhvisualizer`. |

The script first searches the output logs for a `PHYSICAL SCALING` record. If none is found and no conversion overrides are supplied, it uses the fallback values defined in the script and reports `defaults` as the scaling source. Always check the printed scaling and the generated report before using the result scientifically.

## Dataset selection and fallback

At startup, the application:

1. Checks for a custom dataset directly in `files/NBODY_data/`.
2. Checks the legacy `files/datasets/` directory, where the first eligible subfolder in sorted path order is selected.
3. Checks for the older root-level CSV layout under `files/`.
4. Loads the bundled `StreamingAssets/NBODYVR_Data/` sample if no external dataset is selected.

An invalid manifest in the selected dataset produces an on-screen error.

## Troubleshooting

| Message or symptom | What to check |
|---|---|
| `Input path check failed` | Check the `Snapshot` and `Event logs` lines separately. Correct each path marked `ERROR`. |
| `No event logs were found` | Point `--log-dir` to the parent containing `*_output/output.dat`, `*_output.dat`, or `output.dat`. Select the snapshot directory separately. |
| `No snapdata.hdf5 or snapsdata.hdf5 found` | Supply the expected filename or use `--hdf5`. |
| `No snap_* snapshots were found` | Check the HDF5 group layout. |
| `missing datasets` or `inconsistent particle array sizes` | Compare the snapshot structure with the required fields listed above. |
| `No BH records found` | Check `kw`, `--bh-type`, masses, and the HDF5 format. |
| `Unsupported dataset format` | Regenerate the dataset with the converter shipped with this application version. |
| `Unsupported dataset units` | Use the units written by the current converter. |
| `adb was not found` | Install Android Platform Tools or copy the dataset files with SideQuest. |
| An `_uploading` folder remains | Move it aside with SideQuest before retrying; the converter will not overwrite an unfinished upload. |
| Science button is disabled | Confirm that `science_events.csv` or `science_cluster_dynamics.csv` contains readable records and that the manifest names them correctly. |

For the origin, definitions, and limitations of the generated measurements, see the [Science Mode guide](science-mode.md).
