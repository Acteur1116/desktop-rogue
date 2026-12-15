param(
    [string]$Baseline = 'v1.8.0',
    [string]$Results = (Join-Path $PSScriptRoot '../Logs')
)
$ErrorActionPreference = 'Stop'
$different = $false
foreach ($group in 'playthrough', 'hero-routes', 'holdout') {
    $reference = @(Get-Content -LiteralPath (Join-Path $PSScriptRoot "../docs/$Baseline-$group.csv"))
    $actual = @(Get-Content -LiteralPath (Join-Path $Results "$group.csv"))
    $count = if ($group -eq 'playthrough') { 18 } else { 96 }
    if ($reference.Count -ne ($count + 1)) { throw "Invalid baseline size for $group" }
    $changes = 0
    for ($i = 0; $i -lt [Math]::Max($reference.Count, $actual.Count); $i++) {
        if ($reference[$i] -cne $actual[$i]) {
            $changes++
            if ($changes -le 3) {
                Write-Output "$group line $($i+1) expected [$($reference[$i])] actual [$($actual[$i])]"
            }
        }
    }
    Write-Output "$group vs $Baseline : $($actual.Count - 1) runs, $changes differing lines"
    if ($changes) { $different = $true }
}
if ($different) { throw 'Review simulation differences before updating the baseline.' }
