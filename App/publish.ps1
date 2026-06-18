$serviceName = "LedController"

$publishDir = "D:\Services\LEDController"

Write-Host "Publishing..."

dotnet publish `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -o "$publishDir"

if ($LASTEXITCODE -ne 0)
{
    throw "Publish failed."
}

$service = Get-Service -Name $serviceName -ErrorAction SilentlyContinue

if ($service)
{
    Write-Host "Stopping service..."

    Stop-Service $serviceName -Force -ErrorAction SilentlyContinue

    Start-Sleep -Seconds 2
}
else
{
    Write-Host "Creating service..."

    sc.exe create $serviceName `
        binPath= "$publishDir\App.exe"

    sc.exe config $serviceName `
        start= auto
}

Write-Host "Starting service..."

Start-Service $serviceName

Write-Host "Done."