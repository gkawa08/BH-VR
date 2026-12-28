# Science Mode

[Back to the README](../README.md) · [Installation](installation.md) · [Use your own data](custom-data.md) · [Unity development](development.md)

Choose an event under **Select Event...** and turn on **Science**. Point at the panel and scroll with the thumbstick, or hold the trigger and drag. To inspect one snapshot at a time, press **Stop** during playback and use the previous and next buttons.

## Event display examples

Compare **PRE** and **POST** in the [bundled simulation](../Assets/StreamingAssets/NBODYVR_Data/science_events.csv). The event time comes from the NBODY6 log. PRE and POST show the nearest complete snapshots on either side within the search window. Their values stay fixed as playback interpolates between snapshots.

### Three-body encounter with an exchange

Select **EXCHANGE at 469.209 Myr**. Black hole 108659 stays in the binary. The red interloper 165870 replaces 143871.

| PRE · 467.623 Myr | POST · 469.891 Myr |
|---|---|
| ![Original binary and red interloper](../screenshots/Exchange_before.png) | ![Binary after the exchange](../screenshots/Exchange_after.png) |
| 108659 + 143871 | 108659 + 165870 |

The panel calls the interloper **incoming** and the displaced member **outgoing**. Magenta and cyan lines identify the PRE and POST pairs. In a **TRANSIENT EXCHANGE**, the original pair reforms. Its line is orange and there is no net incoming or outgoing member.

### Binary black hole merger

Select **MERGE at 539.579 Myr**. The magenta pair becomes a cyan remnant that retains ID 178606.

| PRE · 537.992 Myr | POST · 540.262 Myr |
|---|---|
| ![Two black holes before merger](../screenshots/Merge_before.png) | ![Cyan merger remnant](../screenshots/Merge_after.png) |
| 86307 + 178606 | 178606 |

A merger requires a `COAL` log record. Detailed measurements require both IDs before the event and exactly one surviving ID afterwards. The velocity change between snapshots includes motion over the sampling interval and cannot isolate a gravitational-wave kick.

## Sources of displayed values

| Panel label | Source |
|---|---|
| `[NBODY LOG]` | Event or orbital data from simulation logs |
| `[HDF5]` | Stored snapshot measurements |
| `[DERIVED]` | Quantities calculated by the [converter](../nbody_bh_data.py) or by Unity during playback |
| `[MODEL]` | An approximate physical prediction |
| `[LOG MATCH]` | An escape record matched by ID |

**Raw** uses the converted simulation coordinates. **Cluster CoM** subtracts the cluster centre position and velocity. If the nearest cluster record is missing or fails its quality check, BH-VR uses the black holes’ mass-weighted centre for that frame. **Follow** uses the selected black hole or binary centre of mass. Changing the view leaves PRE and POST measurements unchanged.

## Cluster quantities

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

The half-mass radius encloses half the selected mass around this centre. The RMS speed weights each selected particle equally.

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

A large $v/\sigma_{\mathrm{1D}}$ indicates fast motion relative to the cluster dispersion. To check for escape, look for a log match.

## Orbit and binding energy

The logged semimajor axis $a$ and eccentricity $e$ give the pericentre $r_{\mathrm{peri}}=a(1-e)$. For masses $m_1$ and $m_2$, the Newtonian binding-energy magnitude and its change are

```math
|E_b|=\frac{Gm_1m_2}{2a},\qquad
\Delta|E_b|=|E_{b,\mathrm{post}}|-|E_{b,\mathrm{pre}}|.
```

A positive change means the binary became more tightly bound. The pair line shows separation from displayed coordinates. KS/CHAIN components can share a centre-of-mass position when the converter reconstructs missing members. Zero displayed separation alone cannot establish a merger or determine $a$.

## Spherical escape-speed reference

```math
v_{\mathrm{esc,sph}}(r)
=
\sqrt{2G\sum_i\frac{m_i}{\max(r,r_i)}}.
```

Here $r$ is the target’s cluster-centric radius and $r_i$ is each contributing particle’s radius. The sum excludes the target or target pair and uses valid physical particles without the tidal-radius cut applied to cluster statistics.

This model includes only cluster self-gravity. Even $v/v_{\mathrm{esc,sph}}>1$ does not confirm escape in an external tidal field. BH-VR matches `BH ESCAPE` records by ID, requiring both binary members in the same record. Prompt exchange matches cover 100 N-body time units after the event. The longer search extends through the available logs. A match alone cannot establish the cause of escape.

## Three-body recoil model

For a resolved exchange with $\Delta|E_b|>0$, assume the released binding energy goes entirely into translational motion in the final triple centre-of-mass frame. Let $M_b$ be the final binary mass, $m'_3$ the outgoing mass and $M_{123}=M_b+m'_3$. Momentum and energy conservation give

```math
v_{b,\mathrm{pred}}
=
\sqrt{\frac{2\Delta|E_b|\,m'_3}{M_bM_{123}}},
\qquad
v_{3,\mathrm{pred}}
=
\sqrt{\frac{2\Delta|E_b|\,M_b}{m'_3M_{123}}}.
```

Compare these predictions with the POST speeds in the same frame. Incoming kinetic energy, the cluster potential and the delay to the snapshot can all affect the comparison. The model omits these effects.

## Missing measurements

An event can appear even if a participant is missing, an orbit is unresolved or the log lacks orbital data. For custom datasets, check `nbody_pipeline_report.json` and the [input requirements](custom-data.md#input-format).

## Scientific references

- **Cluster dynamics and potentials** — [Binney & Tremaine (2008)](https://doi.org/10.1515/9781400828722) and [Spitzer (1987)](https://doi.org/10.1515/9781400858736)
- **Binary encounters and hardening** — [Heggie (1975)](https://doi.org/10.1093/mnras/173.3.729) and [Heggie & Hut (2003)](https://doi.org/10.1017/CBO9781139164535)
- **N-body methods** — [Aarseth (1999)](https://doi.org/10.1086/316455) and [Wang et al. (2015)](https://doi.org/10.1093/mnras/stv817)
