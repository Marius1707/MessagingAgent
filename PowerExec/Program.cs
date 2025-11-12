using System.Diagnostics;
using Common;

namespace PowerExec;

internal abstract class Program
{
    private static void Main()
    {
        ConsoleExtensions.WriteInfo("Starting...");
        const string script = @"D:\Projects-PAD\MessagingAgent\PowerExec\RunAll.ps1";

        Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoExit -ExecutionPolicy Bypass -File \"{script}\"",
            UseShellExecute = true  
        });
    }
}

/*

if (!(Test-Path $brokerBuildPath))c\
{
    Write-Host "Broker build path is invalid!" - ForegroundColor Red; exit
}
if (!(Test-Path $publisherBuildPath))
{
    Write-Host "Publisher build path is invalid!" - ForegroundColor Red; exit
}
if (!(Test-Path $subscriberBuildPath))
{
    Write-Host "Subscriber build path is invalid!" - ForegroundColor Red; exit
}

Set-Location -Path $brokerBuildPath
dotnet build

Set-Location -Path $publisherBuildPath
dotnet build

Set-Location -Path $subscriberBuildPath
dotnet build

*/