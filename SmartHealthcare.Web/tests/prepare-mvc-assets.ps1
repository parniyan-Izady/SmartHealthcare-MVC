$ErrorActionPreference = 'Stop'
$assetDirectory = Join-Path $PSScriptRoot '../.mvc-parity/assets'
New-Item -ItemType Directory -Path $assetDirectory -Force | Out-Null
$assets = @{
    'tailwind.js' = 'https://cdn.tailwindcss.com'
    'fontawesome.css' = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css'
    'fa-solid-900.woff2' = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/webfonts/fa-solid-900.woff2'
    'fa-regular-400.woff2' = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/webfonts/fa-regular-400.woff2'
    'fa-brands-400.woff2' = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/webfonts/fa-brands-400.woff2'
}
foreach ($asset in $assets.GetEnumerator()) {
    Invoke-WebRequest -Uri $asset.Value -OutFile (Join-Path $assetDirectory $asset.Key) -UseBasicParsing
}
