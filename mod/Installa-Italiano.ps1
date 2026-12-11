# Installa la traduzione italiana di Cuisineer.
# Uso: tasto destro > "Esegui con PowerShell", oppure doppio clic su Installa-Italiano.bat
# Opzioni: -Ripristina  rimette i file originali del gioco
param(
    [string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Cuisineer",
    [switch]$Ripristina
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$backup = Join-Path $root "backup_originali"
$data = Join-Path $GameDir "Cuisineer_Data"
$files = @(
    @{ Rel = "resources.assets"; Path = (Join-Path $data "resources.assets") },
    @{ Rel = "global-metadata.dat"; Path = (Join-Path $data "il2cpp_data\Metadata\global-metadata.dat") }
)

function Test-Admin { ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator) }

if (-not (Test-Path $data)) { throw "Cartella del gioco non trovata: $data" }
if (Get-Process -Name Cuisineer -ErrorAction SilentlyContinue) { throw "Chiudi Cuisineer prima di installare la traduzione." }

# verifica che si possa scrivere nella cartella del gioco
try { $t = Join-Path $data ".__test_scrittura"; Set-Content $t "x"; Remove-Item $t }
catch {
    if (-not (Test-Admin)) {
        Write-Host "Servono i permessi di amministratore per scrivere in Program Files. Riavvio come amministratore..." -ForegroundColor Yellow
        $a = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -GameDir `"$GameDir`""
        if ($Ripristina) { $a += " -Ripristina" }
        Start-Process powershell -Verb RunAs -ArgumentList $a -Wait
        exit
    }
    throw
}

New-Item -ItemType Directory -Force $backup | Out-Null
$stampFile = Join-Path $backup "versione_gioco.txt"
$sig = ($files | ForEach-Object { if (Test-Path (Join-Path $backup $_.Rel)) { (Get-Item (Join-Path $backup $_.Rel)).Length } }) -join ","

if ($Ripristina) {
    foreach ($f in $files) {
        $b = Join-Path $backup $f.Rel
        if (Test-Path $b) { Copy-Item $b $f.Path -Force; Write-Host "Ripristinato $($f.Rel)" }
    }
    Write-Host "File originali ripristinati. Il gioco e' di nuovo come prima." -ForegroundColor Green
    return
}

# 1) backup dei file originali (solo se non e' gia' stato fatto, o se il gioco e' stato aggiornato)
foreach ($f in $files) {
    $b = Join-Path $backup $f.Rel
    $isPatched = $false
    if (Test-Path $b) {
        # se il file del gioco e' diverso sia dal backup sia da una versione patchata, Steam lo ha aggiornato
        $cur = Get-Item $f.Path; $bk = Get-Item $b
        $marker = Join-Path $backup ($f.Rel + ".patched_size")
        if ((Test-Path $marker) -and ([int64](Get-Content $marker)) -eq $cur.Length) { $isPatched = $true }
        elseif ($cur.Length -ne $bk.Length) { Write-Host "Il gioco sembra aggiornato: rifaccio il backup di $($f.Rel)" -ForegroundColor Yellow; Copy-Item $f.Path $b -Force }
    } else {
        Write-Host "Backup di $($f.Rel)..."
        Copy-Item $f.Path $b -Force
    }
}

# 2) carica la traduzione; le righe non tradotte restano in inglese,
#    lette direttamente dalla copia del gioco installata (i testi originali non sono inclusi nella mod)
Add-Type -Path (Join-Path $PSScriptRoot "CuisineerITPatcher.cs")
$jsonPath = Join-Path $root "traduzione\traduzione_it.json"
if (-not (Test-Path $jsonPath)) { throw "File di traduzione non trovato: $jsonPath" }
$rows = [IO.File]::ReadAllText($jsonPath, [Text.Encoding]::UTF8) | ConvertFrom-Json
$en = [CuisineerITPatcher]::ReadLanguage((Join-Path $backup "resources.assets"), "LOC_EN")
if ($en -eq $null) { throw "Testi inglesi (LOC_EN) non trovati nel gioco." }
if ($rows.Count -ne $en.Length) { throw "La traduzione ha $($rows.Count) righe ma il gioco ne ha $($en.Length): probabilmente il gioco e' stato aggiornato e la traduzione va adeguata." }
$it = New-Object string[] ($en.Length)
for ($k = 0; $k -lt $en.Length; $k++) { $it[$k] = $en[$k] }
$tradotte = 0
foreach ($r in $rows) {
    if ($r.i -lt $it.Length -and $r.it -and $r.it.Trim() -ne "") { $it[$r.i] = $r.it; $tradotte++ }
}
Write-Host "Righe totali: $($it.Length), tradotte: $tradotte"

# 3) applica la patch partendo dai file originali
foreach ($f in $files) { Copy-Item (Join-Path $backup $f.Rel) $f.Path -Force }
Write-Host ([CuisineerITPatcher]::PatchAssets($files[0].Path, $it, "LOC_BRPT"))
Write-Host ([CuisineerITPatcher]::PatchMetadata($files[1].Path, ("Portugu" + [char]0xEA + "s"), "Italiano"))
foreach ($f in $files) { (Get-Item $f.Path).Length | Set-Content (Join-Path $backup ($f.Rel + ".patched_size")) }

Write-Host ""
Write-Host "Fatto! Avvia Cuisineer e scegli 'Italiano' in Impostazioni > Lingua (prende il posto del portoghese)." -ForegroundColor Green
