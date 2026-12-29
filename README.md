# Smart Macro Recorder

A lightweight, offline Windows x64 macro recorder built with C# and Windows Forms.

## Features
- User-initiated mouse recording and optional keyboard recording within a selected foreground window.
- Save and load XML macros; timed playback at 0.25×–4× speed.
- Repeat a selected number of times or continuously.
- Emergency stop: **Ctrl + Shift + F11**.
- Playback stops if the target window loses focus, changes size, or is covered at an intended click location.
- Includes a separate demo window for safe trials.

## Build and run
Windows x64 with the built-in .NET Framework compiler is required. Open PowerShell in this repository and run:

```powershell
.\build.ps1
.\SmartMacroRecorder.exe
```

The build script runs a self-test automatically. It validates XML round-trip, invalid coordinates, unmatched inputs, native input structure and form construction. Real recording and playback need manual verification.

## Vietnamese / Hướng dẫn tiếng Việt
1. Mở `SmartMacroRecorder.exe`, chọn cửa sổ đích hoặc **Mở cửa sổ thử**.
2. Bấm **Ghi mới**, chuyển focus sang cửa sổ đã chọn trong 4 giây. Tùy chọn ghi bàn phím mặc định tắt.
3. Thực hiện thao tác cần ghi. Nhấn **Ctrl + Shift + F11** để dừng.
4. Lưu macro bằng **Lưu macro** hoặc mở macro đã lưu.
5. Chọn số vòng/tốc độ, bấm **Phát**, chuyển sang đúng cửa sổ đích. 

## Privacy and limitations
Macros can contain keyboard activity. Record only your own authorized workflows, never enter passwords or sensitive data during recording, and never publish recorded macro files. Native password detection is not comprehensive. This repository contains source, build instructions and documentation only, not recordings or credentials. V1 is limited to one selected window; image recognition, step editing and pause/resume are not implemented. No network, AI, GPU or background startup is required. The compiled executable is not code-signed.

## Status
V1.0 prototype. Build and automated self-tests passed on two Windows PCs; end-to-end real desktop replay has not yet been verified.

No reuse license has been selected. Public visibility does not by itself grant an open-source license.
