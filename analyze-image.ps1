param(
    [Parameter(Mandatory=$true)]
    [string]$ImagePath
)

if (-not (Test-Path $ImagePath)) {
    Write-Error "Image not found: $ImagePath"
    exit 1
}

$absolutePath = (Resolve-Path $ImagePath).Path

Write-Host "Analyzing image: $absolutePath"

$prompt = "Describe what's in this image in detail."

opencode --image "$absolutePath" --prompt $prompt