param(
    [Parameter(Mandatory=$true, Position=0)]
    [string]$Prompt,
    
    [Parameter(Mandatory=$false)]
    [string]$Output = "generated_asset.png",
    
    [Parameter(Mandatory=$false)]
    [int]$Width = 512,
    
    [Parameter(Mandatory=$false)]
    [int]$Height = 512,
    
    [Parameter(Mandatory=$false)]
    [int]$Seed = -1,
    
    [Parameter(Mandatory=$false)]
    [string]$Model = "flux"
)

Write-Host "Generating image with Pollinations..."
Write-Host "Prompt: $Prompt"

$EncodedPrompt = [Uri]::EscapeDataString($Prompt)

$ApiUrl = "https://image.pollinations.ai/prompt/$EncodedPrompt"
if ($Seed -ge 0) {
    $ApiUrl += "?seed=$Seed"
}
$ApiUrl += "&width=$Width&height=$Height&model=$Model"

$FullPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$OutputDir = Split-Path $FullPath -Parent
if ($OutputDir -and -not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
}

try {
    Invoke-WebRequest -Uri $ApiUrl -OutFile $FullPath
    Write-Host "Image saved to: $FullPath"
} catch {
    Write-Error "Error: $_"
    Write-Error $_.Exception.Message
    exit 1
}
