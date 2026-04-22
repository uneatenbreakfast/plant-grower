param(
    [Parameter(Mandatory=$false, Position=0)]
    [string]$AssetType = "all",
    
    [Parameter(Mandatory=$false)]
    [string]$OutputDir = "assets/generated",
    
    [Parameter(Mandatory=$false)]
    [int]$Width = 512,
    
    [Parameter(Mandatory=$false)]
    [int]$Height = 512
)

$ScriptDir = Split-Path -Parent $MyInvocation.MyScript.Path
$OutputDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDir)

if (-not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
}

$AssetPrompts = @{
    seed = @{
        prompt = "pixel art brown seed, 32x32, top-down game asset, transparent background, simple design"
        filename = "seed.png"
    }
    root = @{
        prompt = "pixel art brown tree roots underground, 32x32, top-down game asset, transparent background, simple tile"
        filename = "root.png"
    }
    stem = @{
        prompt = "pixel art green plant stem, 32x32, top-down game asset, transparent background, simple tile"
        filename = "stem.png"
    }
    leaf = @{
        prompt = "pixel art bright green leaf, 32x32, top-down game asset, transparent background, simple tile"
        filename = "leaf.png"
    }
    flower = @{
        prompt = "pixel art colorful flower bloom pink white, 32x32, top-down game asset, transparent background, simple tile"
        filename = "flower.png"
    }
    water_source = @{
        prompt = "pixel art blue water pool underground, 32x32, top-down game asset, transparent background, tileable"
        filename = "water_source.png"
    }
    mineral_deposit = @{
        prompt = "pixel art purple crystal mineral deposit underground, 32x32, top-down game asset, transparent background"
        filename = "mineral_deposit.png"
    }
    soil_wet = @{
        prompt = "pixel art dark brown wet soil tile, 32x32, top-down game asset, damp earth, tileable"
        filename = "soil_wet.png"
    }
    soil_dry = @{
        prompt = "pixel art light brown dry soil tile cracked, 32x32, top-down game asset, tileable"
        filename = "soil_dry.png"
    }
    sun_icon = @{
        prompt = "pixel art yellow sun icon, 16x16, game UI icon, bright, simple"
        filename = "sun_icon.png"
    }
    rain_effect = @{
        prompt = "pixel art rain drops falling water droplets, 32x32, game effect, transparent background"
        filename = "rain_effect.png"
    }
    lawnmower = @{
        prompt = "pixel art red lawnmower machine, 48x32, game enemy, side view, simple design"
        filename = "lawnmower.png"
    }
    pest = @{
        prompt = "pixel art small brown pest insect bug, 16x16, game enemy, top view, simple"
        filename = "pest.png"
    }
    ui_button = @{
        prompt = "pixel art rounded UI button green, 64x32, game interface, simple design"
        filename = "ui_button.png"
    }
    ui_panel = @{
        prompt = "pixel art brown UI panel background wooden texture, 128x64, game UI, tileable"
        filename = "ui_panel.png"
    }
    background_sky = @{
        prompt = "pixel art light blue sky background soft clouds, 256x256, game background, tileable"
        filename = "background_sky.png"
    }
    background_ground = @{
        prompt = "pixel art brown ground surface layer grass earth, 256x64, game background, tileable"
        filename = "background_ground.png"
    }
    background_underground = @{
        prompt = "pixel art dark brown underground soil earth layers, 256x256, game background, tileable"
        filename = "background_underground.png"
    }
}

function Generate-Asset {
    param(
        [string]$Prompt,
        [string]$OutputPath,
        [int]$W = 512,
        [int]$H = 512
    )
    
    $EncodedPrompt = [Uri]::EscapeDataString($Prompt)
    $ApiUrl = "https://image.pollinations.ai/prompt/$EncodedPrompt`?width=$W&height=$H&model=flux"
    
    $MaxRetries = 3
    $RetryCount = 0
    
    while ($RetryCount -lt $MaxRetries) {
        try {
            Invoke-WebRequest -Uri $ApiUrl -OutFile $OutputPath -TimeoutSec 120
            Write-Host "Saved: $OutputPath" -ForegroundColor Green
            return $true
        } catch {
            $RetryCount++
            if ($RetryCount -lt $MaxRetries) {
                Write-Host "Retry $RetryCount/$MaxRetries for $OutputPath" -ForegroundColor Yellow
                Start-Sleep -Seconds 30
            }
        }
    }
    return $false
}

$AssetType = $AssetType.ToLower()

if ($AssetType -eq "all") {
    Write-Host "Generating all core assets..." -ForegroundColor Cyan
    Write-Host "Note: Free tier limits to 1 request at a time. Generating sequentially..." -ForegroundColor Yellow
    
    $CoreAssets = @("seed", "root", "stem", "leaf", "flower", "water_source", "mineral_deposit", "soil_wet", "soil_dry")
    
    foreach ($Key in $CoreAssets) {
        $Asset = $AssetPrompts[$Key]
        $OutputPath = Join-Path $OutputDir $Asset.filename
        
        Write-Host "`nGenerating $Key..." -ForegroundColor Cyan
        Generate-Asset -Prompt $Asset.prompt -OutputPath $OutputPath -W $Width -H $Height
        
        Start-Sleep -Seconds 5
    }
    
    Write-Host "`nAll core assets generated!" -ForegroundColor Green
} elseif ($AssetPrompts.ContainsKey($AssetType)) {
    $Asset = $AssetPrompts[$AssetType]
    $OutputPath = Join-Path $OutputDir $Asset.filename
    
    Generate-Asset -Prompt $Asset.prompt -OutputPath $OutputPath -W $Width -H $Height
} else {
    Write-Error "Unknown asset type: $AssetType"
    Write-Host "Available types: all, seed, root, stem, leaf, flower, water_source, mineral_deposit, soil_wet, soil_dry, sun_icon, rain_effect, lawnmower, pest, ui_button, ui_panel, background_sky, background_ground, background_underground"
    exit 1
}
