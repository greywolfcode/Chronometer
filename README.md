![Usage Image](./docs/images/release.png)

# Chronometer
Event countdown timer for streams

## Installing

> [!IMPORTANT]
> None of the release builds are signed

[GitHub Releases](https://github.com/greywolfcode/Chronometer/releases) contains a portable Windows zip build, a Windows installer, a Linux zip build, a Linux AppImage, and a Mac OS zip build. All of them are standalone executables.

## Usage

The event name and host name can be set in the top, and the event start time set using the numeric steppers. Note that the hours use 0-11, and the minutes 0-59, as well as AM and PM being set by the time state button. Pressing "Show" and "Hide" will show and hide the timer window, which can be dragged around the screen be clicking in its window. The timer window has the name "Timer", which can be shared onto a stream.

## Building From Source

Chronometer requires [.Net 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and [PowerShell 7](https://learn.microsoft.com/en-us/powershell/scripting/install/install-powershell?view=powershell-7.6). PowerShell is used for the pre and post build scripts.

### Setup

1. Clone repo: `git clone https://github.com/greywolfcode/Chronometer`
2. Enter directory: `cd ./Chronometer/src/Chronometer`
3. Setup tools: `dotnet tool restore`

### Building Executable

1. Build Project: `dotnet build Chronometer.slnx`

### Publishing for Windows x64

1. Run Publish Command: `dotnet publish -c Release -p:PublishProfile=".\Chronometer\Properties\PublishProfiles\Windows-x64.pubxml"`

### Publishing for Mac arm64

1. Run Publish Command: `dotnet publish -c Release -p:PublishProfile="./Chronometer/Properties/PublishProfiles/Mac-arm64.pubxml"`

### Publishing for Linux x64

1. Run Publish Command: `dotnet publish -c Release -p:PublishProfile="./Chronometer/Properties/PublishProfiles/Linux-x64.pubxml"`

### Building Windows Installer

Follow the steps for building the project first.

This requires [NSIS](https://sourceforge.net/projects/nsis/) to be installed.

1. Publish Project: `dotnet publish -c Release -p:PublishProfile=".\Chronometer\Properties\PublishProfiles\Windows-x64.pubxml"`
2. Enter installer directory: `cd ../../src-installers/windows`
3. Build installer - Either:
   - Right click `install.nsi` and select `Compile NSIS script`
   - Run `makensis installer.nsi`, if avaliable in your install method

### Building Linux AppImage

1. Publish Project: `dotnet publish -c Release -p:PublishProfile="./Chronometer/Properties/PublishProfiles/Linux-x64.pubxml"`
2. Enter installer directory: `cd ../../src-installers/linux`
3. Run AppImage builder on PowerShell: `pwsh Build-AppImage.ps1`

## License

Chronometer is licenses under the [MIT License](./LICENSE). Chronometer uses [Eto.Forms](https://github.com/picoe/Eto) for graphics, which is licensed under the [BSD-3 License](https://github.com/picoe/Eto/blob/develop/LICENSE.txt). 3rd party licenses can also be found in [docs/licenses-3rd-party/](./docs/licenses-3rd-party/).
