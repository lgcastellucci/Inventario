param([string]$Path = (Get-Location).Path)

$extensoes = '.aspx','.ascx','.master','.asax','.cs','.cshtml','.config','.css','.js','.html','.sql','.md','.csproj','.sln'
$utf8Estrito = New-Object System.Text.UTF8Encoding($false, $true)
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$ansi = [System.Text.Encoding]::GetEncoding(1252)
$raiz = (Resolve-Path -LiteralPath $Path).Path.TrimEnd('\')
$total = 0

Get-ChildItem -LiteralPath $raiz -Recurse -File | ForEach-Object {
    $relativo = $_.FullName.Substring($raiz.Length)
    if ($relativo -match '\\(bin|obj|packages|\.git|\.vs)\\') { return }
    if ($extensoes -notcontains $_.Extension.ToLower()) { return }

    $b = [System.IO.File]::ReadAllBytes($_.FullName)
    # Ignora arquivos que ja tem BOM (UTF-8 ou UTF-16)
    if ($b.Length -ge 3 -and $b[0] -eq 0xEF -and $b[1] -eq 0xBB -and $b[2] -eq 0xBF) { return }
    if ($b.Length -ge 2 -and (($b[0] -eq 0xFF -and $b[1] -eq 0xFE) -or ($b[0] -eq 0xFE -and $b[1] -eq 0xFF))) { return }

    try   { $texto = $utf8Estrito.GetString($b) }
    catch { $texto = $ansi.GetString($b) }   # arquivo salvo em ANSI

    [System.IO.File]::WriteAllText($_.FullName, $texto, $utf8Bom)
    Write-Host "Convertido: $relativo"
    $total++
}

# ForEach-Object roda no mesmo escopo, entao o contador e mantido
Write-Host "Arquivos convertidos: $total"
