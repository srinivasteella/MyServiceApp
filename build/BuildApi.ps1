Param(
    [switch]
    $Test,

    [switch]
    $Publish = $true,

    [string]
    $Configuration = 'Release',

    [string]
    $BuildNumber = 'local'
)

$ErrorActionPreference = "Stop"

$sourceDir = [System.IO.Path]::Combine($PSScriptRoot, '..', 'src')
$outputDir = [System.IO.Path]::Combine($PSScriptRoot, '..', 'output')
$webAppSourceDir = [System.IO.Path]::Combine($sourceDir, 'MyService.Api');
$e2eSourceDir = [System.IO.Path]::Combine($sourceDir, 'MyService.E2E.Test');
$apiSolutionFile = 'MyService.sln'
$functionsDirectoryName = '*Functions*'

Push-Location $sourceDir

# Restore packages
& dotnet restore $apiSolutionFile
if($LASTEXITCODE -ne 0) { exit 1 }

# Run builds
& dotnet build --no-restore --configuration $Configuration --version-suffix $BuildNumber $apiSolutionFile
if($LASTEXITCODE -ne 0) { exit 2 }

# Run tests
if ($Test -eq $true)
{
    $testProjects = Get-ChildItem -Filter '*.Test' -Exclude '*.E2E.Test' -Directory -Recurse | Where-Object {$_.PSParentPath -notlike $functionsDirectoryName}

    foreach ($project in $testProjects)
    {
        & dotnet test --no-restore --no-build --configuration $Configuration $($project.FullName) --logger "trx;LogFileName=Results.trx"
        if($LASTEXITCODE -ne 0) { exit 3 }
    }
}

Pop-Location

# Run publish steps
if ($Publish -eq $true)
{
    # Clean output directory
    if (Test-Path $outputDir) 
    {
        Remove-Item $outputDir -Recurse -Force
    }

    New-Item -ItemType Directory -Force -Path $outputDir | Out-Null

    Push-Location $webAppSourceDir

    # Publish web app
    & dotnet publish --no-restore --no-build --configuration $Configuration --output $outputDir/app
    if($LASTEXITCODE -ne 0) { exit 4 }

    Pop-Location

    # Zip web app
    Compress-Archive -Path "$outputDir/app/*" -DestinationPath "$outputDir/app.zip" -Force

    # Copy E2E tests
    if (Test-Path $e2eSourceDir)
    {
        Copy-Item $e2eSourceDir -Destination "$outputDir/test" -Recurse -Force
    }

    Write-Host "Build completed successfully. Artifacts created in: $outputDir"
}