$PublishDirectory = "$PSScriptRoot/../../src/Chronometer/Chronometer/bin/Gtk/Release/net10.0-windows/publish/linux-x64"
$IconDirectory = "$PSScriptRoot/Chronometer.png"

$Params = @(
    "--directory", "$PublishDirectory",
    "--output", "$PSScriptRoot/Chronometer.AppImage",
    "--application-name", "Chronometer",
    "--version", "1.0.0",
    "--icon", "$IconDirectory",
    "--license", "MIT",
    "--homepage" ,"https://github.com/greywolfcode/Chronometer",
    "--summary", "Event countdown timer for streams",
    "--appId", "io.github.greywolfcode.Chronometer",
    "--main-category", "Video"
)

Set-Location "$PSScriptRoot/../../src/Chronometer/"

dotnet dotnetpackager appimage from-directory @Params