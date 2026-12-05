# AS3 – Optimization and Evaluation Report

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 / Jayson S. Nacorda, MIT |
| Week / assessment | Week 16 / AS3 completed report (module deadline: Friday, 20 November 2026) |
| Baseline build | 1.0.0, commit `16dd60c`, APK 51,509,787 bytes |
| Status | **No optimization change has been made or measured yet.** The table structure below is ready. Every value must come from your own captures, using the same device, resolution, quality level and input sequence (SA6 sections 1–3). |

## 1. Optimization Change Log

| Change ID | Bottleneck (SA6) | Change | Branch / commit | Date | Status |
|---|---|---|---|---|---|
| OPT-01 | B2 unused service SDKs | Remove `com.unity.purchasing`, `com.unity.analytics` | _one dedicated commit_ | | PENDING (needs instructor approval after feature freeze) |
| OPT-02 | B1 code size | Managed stripping level Medium | _separate commit_ | | PENDING |

## 2. Before-and-After Measurement Table (raw values, then the difference)

| Metric | Unit | Baseline (median of 3) | After OPT-01 | After OPT-02 | Difference (raw) | Difference (%) |
|---|---|---|---|---|---|---|
| APK size | bytes | 51,509,787 (measured) | | | | |
| `libil2cpp.so` (compressed) | bytes | 21,058,951 (measured) | | | | |
| `classes.dex` (compressed) | bytes | 2,864,912 (measured) | | | | |
| Permissions | list | INTERNET, BILLING, ACCESS_NETWORK_STATE, DYNAMIC_RECEIVER_NOT_EXPORTED (measured) | | | | |
| Average frame time | ms | PENDING (device) | | | | |
| Total memory | MB | PENDING (device) | | | | |
| Cold start to menu | s | PENDING (device) | | | | |

## 3. Optimization Evidence

Store in `../Evidence/`: Profiler `.data` captures (baseline_run1-3, opt01_run1-3 …), APK size CSVs produced the same way as
`W16_apk_size_breakdown.csv`, aapt2 permission dumps, and screenshots of the Profiler modules with captions.

## 4. Regression Results

After each change: run *Tools > Chinese Garter > Run EditMode Tests* (expect 30/30). Then repeat the AS3 Play-mode
sequence: five levels, CARTWHEEL, SIRKO, hit, game over, retry, pause, profile (`../../Week_15/AS3_Testing/`).
Record the results here. **PENDING.**

## 5. Trade-Off Analysis

| Change | Benefit | Cost / risk | Decision |
|---|---|---|---|
| OPT-01 | Fewer permissions and smaller APK | No in-app purchases or analytics in the future without re-adding the packages | PENDING |
| OPT-02 | Smaller code | Possible stripping of reflection-only types; longer testing | PENDING |

## 6. Final Performance Evaluation

PENDING. It can only be written after the device baseline and at least one measured change, or a justified finding that
the tested area already meets its target (for example, a stable frame time on the phone). The module accepts either.

## 7. Repository Commit References

| Item | Commit |
|---|---|
| Baseline (measured APK) | `16dd60c` (APK tag `v1.0.0-rc1` → `a346cb3`) |
| OPT-01 | _to be recorded_ |
| OPT-02 | _to be recorded_ |
