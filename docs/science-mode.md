# Science Mode

[Back to the README](../README.md) · [Installation](installation.md) · [Use your own data](custom-data.md) · [Unity development](development.md)

Choose an event under **Select Event...** and turn on **Science**. Point at the panel and scroll with the thumbstick, or hold the trigger and drag. To inspect one snapshot at a time, press **Stop** during playback and use the previous and next buttons.

## Event display examples

Use the [bundled simulation](../Assets/StreamingAssets/NBODYVR_Data/science_events.csv) to follow two exchanges involving BH 108659, then inspect a separate merger. Select each event by its **log time**. The orbital elements come from the encounter log. **PRE** and **POST** identify the nearest complete snapshots on either side within the search window. Their measurements stay fixed as playback interpolates between snapshots.

| Panel label | Source |
|---|---|
| `[NBODY LOG]` | Event or orbital data from simulation logs |
| `[HDF5]` | Stored snapshot measurements |
| `[DERIVED]` | Quantities calculated by the [converter](../nbody_bh_data.py) or by Unity during playback |
| `[MODEL]` | An approximate physical prediction |
| `[LOG MATCH]` | An escape record matched by ID |

## 1. EXCHANGE at 469.209 Myr — Why does the binary soften?

Follow **108659**. Its companion 143871 leaves the binary and the red interloper 165870 takes its place. The panel calls these two objects **outgoing** and **incoming**, respectively.

| Before the exchange | After the exchange |
|---|---|
| ![Original binary and red interloper](../screenshots/Exchange_before.png) | ![Binary after the exchange](../screenshots/Exchange_after.png) |

| Quantity | PRE · 467.623 Myr | POST · 469.891 Myr |
|---|---:|---:|
| Binary IDs | 108659 + 143871 | 108659 + 165870 |
| Semimajor axis (AU) | 45.40 | 60.74 |
| Eccentricity | 0.659 | 0.343 |
| Pericentre (AU) | 15.48 | 39.91 |
| Logged binding energy magnitude (M☉ (km/s)²) | 1930.6 | 1544.5 |
| Derived binding energy magnitude (M☉ (km/s)²) | 1930.1 | 1541.6 |
| Binary–single relative speed (km/s) | 6.34 | 2.98 |

### Orbit and binding energy

The semimajor axis measures the scale of the orbit. Eccentricity describes its shape. Here the orbit grows wider and less eccentric, so the closest approach increases from 15.48 to 39.91 AU.

```math
r_{\mathrm{peri}}=a(1-e),\qquad
|E_b|=\frac{Gm_1m_2}{2a},\qquad
\Delta |E_b|=|E_{b,\mathrm{post}}|-|E_{b,\mathrm{pre}}|.
```

The new companion is slightly heavier (14.56 versus 13.62 M☉), but the increase in orbital size dominates. The logged binding energy magnitude falls by **20%**. This is **softening**.

The panel uses logged energies for the fractional change when available. The [converter](../nbody_bh_data.py) also calculates energies from the snapshot masses and logged semimajor axes. These two estimates can differ slightly.

**Reading the lines.** Magenta marks the PRE pair and cyan the POST pair. The line length shows the displayed separation. Reconstructed KS/CHAIN members may share a centre-of-mass position, so a zero separation alone cannot establish a merger or determine the semimajor axis. In a **TRANSIENT EXCHANGE**, the original pair reforms and its line is orange.

## 2. EXCHANGE at 505.983 Myr — Does the outgoing BH escape?

BH **165870**, the interloper in Example 1, is now the outgoing BH. It leaves **108659** paired with **3838**. Compare the PRE and POST values for this encounter. The orbit evolved between the two examples.

| Quantity | PRE · 503.946 Myr | POST · 506.216 Myr |
|---|---:|---:|
| Binary IDs | 108659 + 165870 | 3838 + 108659 |
| Semimajor axis (AU) | 24.30 | 11.51 |
| Eccentricity | 0.704 | 0.876 |
| Pericentre (AU) | 7.19 | 1.43 |
| Logged binding energy magnitude (M☉ (km/s)²) | 3861.1 | 8176.5 |
| Derived binding energy magnitude (M☉ (km/s)²) | 3854.1 | 8214.4 |
| Binary–single relative speed (km/s) | 3.08 | 24.23 |

The semimajor axis roughly halves and the logged binding energy magnitude more than doubles. This is **hardening**. The relative speed measures how fast the single BH moves with respect to the binary centre of mass. To assess escape, switch attention to **Reference Comparisons**, which uses the cluster frame.

### Cluster quantities

At POST the cluster’s one-dimensional velocity dispersion is 3.354 km/s. Divide each speed by this value to compare it with typical cluster motions, or by the local escape speed to compare it with the spherical model.

| POST quantity | Binary | Outgoing BH |
|---|---:|---:|
| Cluster-frame speed (km/s) | 8.30 | 15.95 |
| Speed / 1D dispersion | 2.47 | 4.76 |
| Spherical escape speed (km/s) | 14.31 | 12.73 |
| Speed / escape speed | 0.58 | 1.25 |

### Spherical escape-speed reference

```math
v_{\mathrm{esc,sph}}(r)
=
\sqrt{2G\sum_i\frac{m_i}{\max(r,r_i)}}.
```

The model sums spherical shells at radii r<sub>i</sub> around the cluster centre, excluding the target at radius r or both members of the target binary. It uses all valid physical particles without the tidal-radius cut used for cluster statistics.

**BH 165870 exceeds the model escape speed by 25%.** The model includes only cluster self-gravity and omits the external tidal field. The logs contain no matching `BH ESCAPE` record for this BH or the exact final pair through 1,000 Myr. Its escape therefore remains unconfirmed. The prompt search covers 100 N-body time units after the exchange. The longer search covers the remaining logs.

<!-- Future Science Mode panel feature. Restore this section when the app displays recoil measurements and predictions.

### Three-body recoil model

**CSV comparison.** Open [science_events.csv](../Assets/StreamingAssets/NBODYVR_Data/science_events.csv) and find `exchange_index` 2. The following comparison uses the final **three-body centre-of-mass frame**. The VR panel’s **Reference Comparisons** section reports cluster-frame speeds.

The derived binding energy magnitude increases by **4,360.4 M☉ (km/s)²**. Assume this entire gain becomes translational kinetic energy. Denote the final binary mass by M<sub>b</sub>, the outgoing BH mass by m<sub>out</sub> and their sum by M<sub>tot</sub>. Momentum and energy conservation then give

```math
v_{b,\mathrm{pred}}=\sqrt{\frac{2\,\Delta |E_b|\,m_{\mathrm{out}}}{M_b M_{\mathrm{tot}}}},
\qquad
v_{\mathrm{out,pred}}=\sqrt{\frac{2\,\Delta |E_b|\,M_b}{m_{\mathrm{out}} M_{\mathrm{tot}}}}.
```

| Speed in the three-body frame | Predicted | POST snapshot | Measured / predicted |
|---|---:|---:|---:|
| Binary | 9.97 km/s | 8.06 km/s | 0.809 |
| Outgoing BH | 19.99 km/s | 16.17 km/s | 0.809 |

The lighter single BH moves about twice as fast as the binary. Both measured speeds reach about 81% of the prediction. The model neglects incoming kinetic energy and the cluster potential. The POST snapshot also samples the system 0.233 Myr after the encounter.

-->

## 3. MERGE at 539.579 Myr — What survives the merger?

Select **MERGE** for **86307 + 178606**. The `COAL` log record identifies the merger. The magenta pair becomes a cyan remnant. Of the two original IDs, only **178606** remains in the POST snapshot.

| PRE · 537.992 Myr | POST · 540.262 Myr |
|---|---|
| ![Two black holes before merger](../screenshots/Merge_before.png) | ![Cyan merger remnant](../screenshots/Merge_after.png) |
| Binary · 13.45 + 15.55 M☉ | Remnant · 22.28 M☉ |
| Centre-of-mass speed · 3.31 km/s | Remnant speed · 2.17 km/s |
| Cluster-centric radius · 0.513 pc | Cluster-centric radius · 0.423 pc |

**Mass.** The recorded total falls from 29.00 to 22.28 M☉, a decrease of 6.72 M☉ (23.2%). This snapshot comparison alone cannot determine how much energy was radiated in gravitational waves.

**Velocity.** The magnitude of the change in the cluster-frame velocity vector is 2.83 km/s. It includes changes in direction as well as speed. The snapshots span 2.27 Myr, so the measured change cannot isolate a gravitational-wave kick.

**Escape.** The remnant moves at just 0.14 times the spherical escape speed at POST. A `BH ESCAPE` record matches ID 178606 **284.658 Myr later**. The ID links the records, but the long interval leaves the cause of escape open.

## Reference frames and cluster measurements

**Raw** uses the converted simulation coordinates. **Cluster CoM** subtracts the cluster centre position and velocity. If the nearest cluster record is missing or fails its quality check, BH-VR uses the black holes’ mass-weighted centre for that frame. **Follow** uses the selected black hole or binary centre of mass. Changing the view leaves PRE and POST measurements unchanged.

### How the cluster averages are calculated

The converter starts with valid positive-mass physical particles of all stellar types. If at least two lie within the positive tidal radius around the initial mass-weighted centre, it uses that subset. Otherwise it keeps the full valid sample.

```math
\boldsymbol{R}_{\mathrm{cl}}
=
\frac{\sum_i m_i\boldsymbol{r}_i}{\sum_i m_i},
\qquad
\boldsymbol{V}_{\mathrm{cl}}
=
\frac{\sum_i m_i\boldsymbol{v}_i}{\sum_i m_i}.
```

The half-mass radius encloses half the selected mass around this centre. For example, the merger remnant lies 0.423 pc from the centre at POST, about 9.4% of the 4.49 pc half-mass radius. The RMS speed weights each selected particle equally.

```math
v_{\mathrm{rms,3D}}
=
\sqrt{\frac{1}{N}\sum_i
\left|\boldsymbol{v}_i-\boldsymbol{V}_{\mathrm{cl}}\right|^2},
\qquad
\sigma_{\mathrm{1D}}=\frac{v_{\mathrm{rms,3D}}}{\sqrt{3}}.
```

For a binary, the speed relative to the cluster is

```math
\boldsymbol{V}_{\mathrm{bin}}
=
\frac{m_1\boldsymbol{v}_1+m_2\boldsymbol{v}_2}{m_1+m_2},
\qquad
v_{\mathrm{cl,bin}}
=
\left|\boldsymbol{V}_{\mathrm{bin}}-\boldsymbol{V}_{\mathrm{cl}}\right|.
```

## Missing measurements

An event can appear even if a participant is missing, an orbit is unresolved or the log lacks orbital data. For custom datasets, check `nbody_pipeline_report.json` and the [input requirements](custom-data.md#input-format).

## Scientific references

- **Cluster dynamics and potentials** — [Binney & Tremaine (2008)](https://doi.org/10.1515/9781400828722) and [Spitzer (1987)](https://doi.org/10.1515/9781400858736)
- **Binary encounters and hardening** — [Heggie (1975)](https://doi.org/10.1093/mnras/173.3.729) and [Heggie & Hut (2003)](https://doi.org/10.1017/CBO9781139164535)
- **N-body methods** — [Aarseth (1999)](https://doi.org/10.1086/316455) and [Wang et al. (2015)](https://doi.org/10.1093/mnras/stv817)
