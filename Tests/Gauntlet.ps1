$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot '../EchoFist/Assets/Combat'
Add-Type -Path "$src/ThrustDetector.cs","$src/RunicGauntlet.cs"
$item = [EchoFist.Combat.RunicGauntlet]::new()
function Assert-CastSample([float]$reach, [float]$time, [bool]$expected) {
    if ($item.TryCast($reach, $time) -ne $expected) {
        throw "Unexpected cast state at $time seconds"
    }
}
Assert-CastSample 0.2 0 $false
Assert-CastSample 0.4 0.15 $true
Assert-CastSample 0.5 0.20 $false
Assert-CastSample 0.2 0.30 $false
Assert-CastSample 0.4 0.45 $false
Assert-CastSample 0.4 0.65 $false
Assert-CastSample 0.4 0.80 $false
Assert-CastSample 0.2 0.90 $false
Assert-CastSample 0.4 1.05 $true
Assert-CastSample 0.2 1.65 $false
$item.TrackingLost()
Assert-CastSample 0.5 1.75 $false
Assert-CastSample 0.2 1.85 $false
Assert-CastSample 0.3 2.05 $false
Assert-CastSample 0.4 2.25 $false
'Gauntlet tests passed'
