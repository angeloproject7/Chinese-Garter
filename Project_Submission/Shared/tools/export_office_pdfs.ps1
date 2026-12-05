# Export every DOCX (Word) and PPTX (PowerPoint) under a package folder to PDF.
# Files named *.__pdfonly__.docx are exported to *.pdf and then deleted (PDF-only deliverables).
# One Office instance per file, one retry: robust on machines with little free memory.
param([Parameter(Mandatory = $true)][string]$Root, [string]$Only = '')

function Export-Docx([string]$path, [string]$pdf) {
    $word = New-Object -ComObject Word.Application
    $word.Visible = $false
    $word.DisplayAlerts = 0
    try {
        $d = $word.Documents.Open($path, $false, $true)
        $d.ExportAsFixedFormat($pdf, 17, $false, 0, 0, 1, 1, 0, $true, $true, 0, $true, $true, $false)
        $pages = $d.ComputeStatistics(2)
        $d.Close(0)
        return $pages
    } finally {
        try { $word.Quit() } catch {}
        [System.Runtime.InteropServices.Marshal]::ReleaseComObject($word) | Out-Null
        [GC]::Collect(); [GC]::WaitForPendingFinalizers()
    }
}

function Export-Pptx([string]$path, [string]$pdf) {
    $ppt = New-Object -ComObject PowerPoint.Application
    try {
        $p = $ppt.Presentations.Open($path, $true, $false, $false)
        $p.SaveAs($pdf, 32)
        $n = $p.Slides.Count
        $p.Close()
        return $n
    } finally {
        try { $ppt.Quit() } catch {}
        [System.Runtime.InteropServices.Marshal]::ReleaseComObject($ppt) | Out-Null
        [GC]::Collect(); [GC]::WaitForPendingFinalizers()
    }
}

$failed = 0
foreach ($f in (Get-ChildItem -Path $Root -Recurse -Include *.docx, *.pptx | Where-Object { $_.FullName -like "*$Only*" })) {
    $pdf = $f.FullName -replace '\.__pdfonly__\.docx$', '.pdf' -replace '\.docx$', '.pdf' -replace '\.pptx$', '.pdf'
    $rel = $pdf.Substring($Root.Length + 1)
    $done = $false
    foreach ($attempt in 1, 2) {
        try {
            if ($f.Extension -eq '.pptx') { $n = Export-Pptx $f.FullName $pdf; Write-Output "PDF  $rel  slides=$n" }
            else { $n = Export-Docx $f.FullName $pdf; Write-Output "PDF  $rel  pages=$n" }
            $done = $true; break
        } catch {
            Write-Output "RETRY $rel ($($_.Exception.Message))"
            Get-Process WINWORD, POWERPNT -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
            Start-Sleep -Seconds 3
        }
    }
    if (-not $done) { Write-Output "FAILED $rel"; $failed++ }
    elseif ($f.Name -like '*.__pdfonly__.docx') { Remove-Item $f.FullName -Force }
}
Write-Output "failed=$failed"
