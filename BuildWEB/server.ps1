# Kleiner lokaler Webserver fuer den Unity-WebGL-Build (kein Python noetig)
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$port = 8000
$listener = $null
while ($true) {
    try {
        $listener = New-Object System.Net.HttpListener
        $listener.Prefixes.Add("http://localhost:$port/")
        $listener.Start()
        break
    } catch {
        $port++
        if ($port -gt 8100) { Write-Host "Kein freier Port gefunden."; Read-Host "Enter zum Beenden"; exit 1 }
    }
}

$mime = @{
    ".html" = "text/html; charset=utf-8"
    ".js"   = "application/javascript"
    ".css"  = "text/css"
    ".png"  = "image/png"
    ".ico"  = "image/x-icon"
    ".json" = "application/json"
    ".wasm" = "application/wasm"
    ".data" = "application/octet-stream"
    ".unityweb" = "application/octet-stream"
}

$url = "http://localhost:$port/"
Write-Host ""
Write-Host "  Spiel laeuft auf: $url"
Write-Host "  Zum Beenden einfach dieses Fenster schliessen."
Write-Host ""
Start-Process $url

$rootFull = [System.IO.Path]::GetFullPath($root)
while ($listener.IsListening) {
    $ctx = $listener.GetContext()
    $res = $ctx.Response
    try {
        $rel = [System.Uri]::UnescapeDataString($ctx.Request.Url.AbsolutePath).TrimStart('/')
        if ($rel -eq "") { $rel = "index.html" }
        $path = [System.IO.Path]::GetFullPath((Join-Path $rootFull $rel))
        if ($path.StartsWith($rootFull) -and (Test-Path $path -PathType Leaf)) {
            $ext = [System.IO.Path]::GetExtension($path).ToLower()
            if ($mime.ContainsKey($ext)) { $res.ContentType = $mime[$ext] } else { $res.ContentType = "application/octet-stream" }
            $bytes = [System.IO.File]::ReadAllBytes($path)
            $res.ContentLength64 = $bytes.Length
            $res.OutputStream.Write($bytes, 0, $bytes.Length)
        } else {
            $res.StatusCode = 404
        }
    } catch {
        $res.StatusCode = 500
    } finally {
        $res.OutputStream.Close()
    }
}
