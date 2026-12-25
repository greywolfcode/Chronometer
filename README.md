# Chronometer
Event countdown timer for streams

## Installing

[GitHub Releases](https://github.com/greywolfcode/Chronometer/releases) contains a portable Windows zip build and a Windows installer. Both are standalone executables.

## Usage

> [!NOTE]
> Chronometer exclusively uses 24 hour time

The event name can be set in the top, and the event start time using the numeric steppers. Pressing "Show" and "Hide" will show and hide the timer window, which can be dragged around the screen be clicking in its window. The timer window has the name "Timer" which can be shared onto a stream.

## Build Executable

Building Chronometer requires [.Net 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and [PowerShell 7](https://learn.microsoft.com/en-us/powershell/scripting/install/install-powershell?view=powershell-7.6).  PowerShell is used for the pre and post build scripts.

1. Clone repo: `git clone https://github.com/greywolfcode/Chronometer`
2. Enter directory: `cd ./Chronometer/src/Chronometer`
3. Build Project: `dotnet build Chronometer.slnx`

## Building Windows Installer

Follow the steps for building the project first

This requires [NSIS](https://sourceforge.net/projects/nsis/) to be installed.

1. Publish Project: `dotnet publish -c Release -p:PublishProfile=".\Chronometer\Properties\PublishProfiles\Windows-x64.pubxml"`
2. Enter installer directory: `cd ../../src-installers/windows`
3. Build installer - Either:
   - Right click `install.nsi` and select `Compile NSIS script`
   - Run `makensis installer.nsi`, if avaliable in your install method

## License

Chronometer is licenses under the [MIT License](./LICENSE). Chronometer uses [Eto.Forms](https://github.com/picoe/Eto) for graphics, which is licensed under the [BSD-3 License](https://github.com/picoe/Eto/blob/develop/LICENSE.txt). 3rd party licenses can also be found in [docs/licenses-3rd-party/](./docs/licenses-3rd-party/).
