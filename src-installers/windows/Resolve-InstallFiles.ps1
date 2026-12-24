class FileData
{
    [string]$Folders
    [string]$Name
    [string]$Path
    [System.IO.FileSystemInfo]$File

    FileData([string]$Folders, [string]$Name, [string]$Path, [System.IO.FileInfo]$File) 
    {
        $this.Folders = $Folders
        $this.Name = $Name
        $this.Path = $Path
        $this.File = $File
    }
} 

function Get-Files {
    param (
        [object[]]$FilesArr,
        [string]$PublishDirectory,
        [System.Collections.Generic.List[FileData]]$FilesList
    )

    foreach ($File in $FilesArr)
    {
        if ($File -is [System.IO.DirectoryInfo]) 
        {
            $Files = Get-ChildItem -Path $File
            Get-Files -FilesArr $Files -PublishDirectory $PublishDirectory -FilesList $FilesList
        }
        elseif ($File -is [System.IO.FileInfo]) 
        {
            $Name = $File.Name
            $FullPath = $File.FullName
            $Path = Resolve-Path -Path $FullPath -RelativeBasePath $PSScriptRoot -Relative #this will get path relative to installer directory
            $Folders = $FullPath.Replace($PublishDirectory, "").Replace($Name, "") #remove file name and non-full path
            
            $Data = [FileData]::new($Folders, $Name, $Path, $File)
            $FilesList.Add($Data)
        }
    }
    
}


$PublishDirectory = (Resolve-Path "$PSScriptRoot\..\..\src\Chronometer\Chronometer\bin\Wpf\Release\net10.0-windows\publish\win-x64").Path

$Files = Get-ChildItem -Path $PublishDirectory
$FilesList = [System.Collections.Generic.List[FileData]]::new()

Get-Files -FilesArr $Files -PublishDirectory $PublishDirectory -FilesList $FilesList

#write install data
$InstallHeader = [System.Text.StringBuilder]::new()

foreach ($File in $FilesList)
{
    [void]$InstallHeader.Append("SetOutPath `"`$INSTDIR")
    [void]$InstallHeader.Append($File.Folders)
    [void]$InstallHeader.Append("`"")
    [void]$InstallHeader.Append("`n")
    [void]$InstallHeader.Append("File ")
    [void]$InstallHeader.Append($File.Path)
    [void]$InstallHeader.Append("`n")
}

Set-Content -Path "$PSScriptRoot\install.nsh" -Value $InstallHeader.ToString()

#write uninstall data
$UninstallHeader = [System.Text.StringBuilder]::new()
$UninstallFolders = [System.Collections.Generic.List[string]]::new("$INSTDIR") #will delete directory only if it is empty

foreach ($File in $FilesList)
{
    if (($File.Folders -ne "") -and (-not $UninstallFolders.Contains($File.Folders)))
    {
        $UninstallFolders.Add($File.Folders)
    }

    [void]$UninstallHeader.Append("Delete `"`$INSTDIR")
    [void]$UninstallHeader.Append($File.Folders)
    [void]$UninstallHeader.Append($File.Name)
    [void]$UninstallHeader.Append("`"")
    [void]$UninstallHeader.Append("`n")
}

foreach ($Folder in $UninstallFolders) #makes sure foldes are deleted last
{
    [void]$UninstallHeader.Append("RMDir  `"`$INSTDIR")
    [void]$UninstallHeader.Append($Folder)
    [void]$UninstallHeader.Append("`"")
    [void]$UninstallHeader.Append("`n")
}

Set-Content -Path "$PSScriptRoot\uninstall.nsh" -Value $UninstallHeader.ToString()
