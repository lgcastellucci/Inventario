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

    # Detecta a codificacao atual. $inicio = bytes do BOM a pular na leitura
    $inicio = 0
    $destino = $utf8Bom
    if ($b.Length -ge 3 -and $b[0] -eq 0xEF -and $b[1] -eq 0xBB -and $b[2] -eq 0xBF) {
        $origem = $utf8Estrito; $inicio = 3
    }
    elseif ($b.Length -ge 2 -and $b[0] -eq 0xFF -and $b[1] -eq 0xFE) {
        $origem = [System.Text.Encoding]::Unicode; $destino = $origem; $inicio = 2
    }
    elseif ($b.Length -ge 2 -and $b[0] -eq 0xFE -and $b[1] -eq 0xFF) {
        $origem = [System.Text.Encoding]::BigEndianUnicode; $destino = $origem; $inicio = 2
    }
    else {
        $origem = $utf8Estrito
    }

    try   { $texto = $origem.GetString($b, $inicio, $b.Length - $inicio) }
    catch { $texto = $ansi.GetString($b, $inicio, $b.Length - $inicio) }   # arquivo salvo em ANSI

    # Troca LF ou CR isolados por CRLF (o que ja e CRLF continua igual)
    $novoTexto = $texto -replace "`r`n|`r|`n", "`r`n"

    $faltaBom = $inicio -eq 0
    $faltaCrlf = -not [string]::Equals($texto, $novoTexto, [System.StringComparison]::Ordinal)
    if (-not $faltaBom -and -not $faltaCrlf) { return }   # ja esta correto

    [System.IO.File]::WriteAllText($_.FullName, $novoTexto, $destino)

    $motivos = @()
    if ($faltaBom)  { $motivos += 'BOM' }
    if ($faltaCrlf) { $motivos += 'CRLF' }
    Write-Host "Convertido ($($motivos -join ' + ')): $relativo"
    $total++
}

# ForEach-Object roda no mesmo escopo, entao o contador e mantido
Write-Host "Arquivos convertidos: $total"
