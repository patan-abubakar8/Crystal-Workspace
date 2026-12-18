$root = "d:/ProdActive/Crystal-Workspace/Frontend/web/crystal"
$patterns = @("*.tsx","*.ts","*.jsx","*.js")
$files = Get-ChildItem -Path $root -Recurse -Include $patterns -File
foreach ($f in $files) {
    $content = Get-Content $f.FullName -Raw
    $new = $content `
        -replace '\btext-5xl\b','text-4xl' `
        -replace '\btext-4xl\b','text-3xl' `
        -replace '\btext-3xl\b','text-2xl' `
        -replace '\btext-2xl\b','text-xl' `
        -replace '\btext-xl\b','text-lg' `
        -replace '\btext-lg\b','text-base' `
        -replace '\btext-base\b','text-sm' `
        -replace '\btext-sm\b','text-xs'
    if ($new -ne $content) {
        Set-Content $f.FullName -Value $new -Encoding UTF8
        Write-Host "Updated $($f.FullName)"
    }
}