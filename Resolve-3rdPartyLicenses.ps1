Set-Location "$PSScriptRoot\src\Chronometer\"
dotnet nuget-license -i ".\Chronometer\Chronometer.csproj" -d "../../docs/licenses-3rd-party"
Set-Location "$PSScriptRoot"