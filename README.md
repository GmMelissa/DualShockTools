# DualShock Calibration Tools

A Windows Forms calibration and testing utility for PlayStation controllers. Built with .NET 9 (WinForms), this is a port of the classic DualShock Tools web-based calibration suite.

## Supported controllers

- DualShock 4 (DS4)
- DualSense (DS5)
- DualSense Edge
- PS VR2 Sense controllers

## Features

- **Controller detection & connection** — automatic HID detection with manual device picker fallback
- **Center calibration** — calibrate stick center point and deadzone
- **Range calibration** — calibrate stick range for each axis
- **Fine-tune mode** — precision adjustment of stick center/range via D-pad or face buttons, with circularity analysis
- **Circularity analysis** — polar map of stick movement maxima with error percentage, shown live on the stick dials
- **Quick hardware test** — guided pass/fail/skip wizard testing USB, buttons, haptics, adaptive triggers, lights, and the speaker
- **Button/analog monitoring** — live view of all buttons, analog sticks, triggers, and touchpad input
- **Flash utility** — flash the controller firmware (see caution below)
- **Calibration history** — view and restore previously saved calibration profiles
- **Battery monitoring** — live battery status display

## Requirements

- Windows 10/11
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (to build)
- A supported controller connected via USB

## Build & run

```sh
dotnet build DualShockTools.csproj -c Release
dotnet run --project DualShockTools.csproj -c Release
```

## Project layout

```
Core/     HID communication, controller implementations, calibration logic
Forms/    Dialog forms (calibration, quick test, history, device picker, etc.)
MainForm  Main controller-monitoring and stick-dial view
```

## Caution

The firmware flash utility writes to the controller's internal memory. Flashing with the wrong firmware or interrupting the process can brick your controller. Use it at your own risk and only with firmware you trust.

## License

[MIT](LICENSE)
