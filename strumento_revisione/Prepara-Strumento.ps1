# Prepara i dati per lo strumento di revisione (index.html).
# - traduzione.js : la traduzione italiana (da traduzione\traduzione_it.json)
# - dati_locali.js: i testi originali (inglese + francese/spagnolo/tedesco/portoghese come riferimento)
#   letti dalla TUA copia del gioco. Questo file resta sul tuo PC e non va condiviso.
param([string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Cuisineer")
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$utf8 = New-Object Text.UTF8Encoding($false)

$json = [IO.File]::ReadAllText((Join-Path $root "traduzione\traduzione_it.json"), $utf8)
[IO.File]::WriteAllText((Join-Path $PSScriptRoot "traduzione.js"), "window.TRADUZIONE = " + $json + ";", $utf8)

# i file originali: prima il backup fatto dall'installer (non modificato), altrimenti il gioco
$assets = Join-Path $root "backup_originali\resources.assets"
$originale = $true
if (-not (Test-Path $assets)) { $assets = Join-Path $GameDir "Cuisineer_Data\resources.assets"; $originale = $false }
if (-not (Test-Path $assets)) { throw "Non trovo il gioco in $GameDir. Usa: Prepara-Strumento.ps1 -GameDir ""percorso\Cuisineer""" }

Add-Type -Path (Join-Path $root "mod\CuisineerITPatcher.cs")
$out = [ordered]@{}
$lingue = [ordered]@{ en = "LOC_EN"; fr = "LOC_FR"; es = "LOC_ES"; de = "LOC_DE"; pt = "LOC_BRPT" }
foreach ($k in $lingue.Keys) {
    if ($k -eq "pt" -and -not $originale) { continue }   # nel gioco gia' patchato il portoghese e' stato sostituito
    $a = [CuisineerITPatcher]::ReadLanguage($assets, $lingue[$k])
    if ($a -ne $null) { $out[$k] = $a }
}
$js = "window.LOCALE = " + ($out | ConvertTo-Json -Compress -Depth 3) + ";"
[IO.File]::WriteAllText((Join-Path $PSScriptRoot "dati_locali.js"), $js, $utf8)
Write-Host "Strumento di revisione pronto: apri strumento_revisione\index.html nel browser." -ForegroundColor Green
