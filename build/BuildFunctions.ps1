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
$outputDir = [System.IO.Path]::Combine($PSScriptRoot, '..', 'functions', 'output')
$functionsSourceDir = [System.IO.Path]::Combine($sourceDir, 'MyService.Functions')
$functionsProjectFile = [System.IO.Path]::Combine($functionsSourceDir, 'MyService.Functions.csproj')

Push-Location $sourceDir

# Restore packages for Functions
& dotnet restore $functionsProjectFile
if($LASTEXITCODE -ne 0) { exit 1 }

# Build Functions
& dotnet build --no-restore --configuration $Configuration --version-suffix $BuildNumber $functionsProjectFile
if($LASTEXITCODE -ne 0) { exit 2 }

# Run Functions tests
if ($Test -eq $true)
{
    $functionsTestProject = [System.IO.Path]::Combine($sourceDir, 'MyService.Functions.Test', 'MyService.Functions.Test.csproj')
    
    if (Test-Path $functionsTestProject)
    {
        & dotnet test --no-restore --no-build --configuration $Configuration $functionsTestProject --logger "xunit;LogFileName=Results.xml"
        if($LASTEXITCODE -ne 0) { exit 3 }
    }
}

Pop-Location

# Publish Functions
if ($Publish -eq $true)
{
    # Clean output directory
    if (Test-Path $outputDir) 
    {
        Remove-Item $outputDir -Recurse -Force
    }

    New-Item -ItemType Directory -Force -Path $outputDir | Out-Null

    Push-Location $functionsSourceDir

    # Publish Functions app
    & dotnet publish --no-restore --no-build --configuration $Configuration --output $outputDir/functions
    if($LASTEXITCODE -ne 0) { exit 4 }

    Pop-Location

    # Zip Functions app
    Compress-Archive -Path "$outputDir/functions/*" -DestinationPath "$outputDir/MyService.Functions.zip" -Force

    Write-Host "Functions build completed successfully. Artifacts created in: $outputDir"
}