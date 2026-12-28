#Requires -Version 5.1
param([Parameter(Mandatory, Position = 0)][string]$ZipPath)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$package = Get-Item -LiteralPath $ZipPath
$installer = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root 'Installer.cs')
$version = [regex]::Match($installer, 'AssemblyVersion\("(\d+\.\d+\.\d+)\.0"\)').Groups[1].Value
$build = [regex]::Match($installer, 'data\.win\.YanSGod\.(\d+)\.bak').Groups[1].Value
if (!$version -or !$build) { throw 'Missing installer version or Steam build in Installer.cs' }

$name = "SocialismSimulator-SimplifiedChinese-$version-$build.zip"
if ($package.Name -cne $name) { throw "Expected package $name" }
$sha = (Get-FileHash -LiteralPath $package.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
$releases = 'https://github.com/YanSGod/SocialismSimulator-ZH/releases'
$url = "$releases/download/v$version/$name"

# Check the actual player download, even if a newer URL appears only in metadata.
foreach ($path in 'README.md', 'docs/README.md', 'docs/index.html') {
    $text = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root $path)
    $links = [regex]::Matches($text, 'https://github\.com/YanSGod/SocialismSimulator-ZH/releases/download/[^"\s)]+')
    if (!$links.Count) { throw "$path is missing the player download" }
    foreach ($link in $links) {
        if ($link.Value -cne $url) { throw "$path has a stale link: $($link.Value)" }
    }
    if ($path -eq 'README.md' -and !$text.Contains($sha)) { throw 'README.md ZIP digest mismatch' }
}

$page = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root 'docs/index.html')
$metadata = [regex]::Match($page, '(?s)<script type="application/ld\+json">(.*?)</script>').Groups[1].Value | ConvertFrom-Json
if ($metadata.softwareVersion -cne $version -or $metadata.downloadUrl -cne $url -or
    $metadata.releaseNotes -cne "$releases/tag/v$version") { throw 'Page metadata mismatch' }
foreach ($expected in @(
    ('href="{0}"' -f $url), ('href="{0}/tag/v{1}"' -f $releases, $version),
    "<b>v$version</b>", ('<data value="{0}">' -f $package.Length),
    ('class="sha256">{0}</code>' -f $sha)
)) {
    if (!$page.Contains($expected)) { throw "docs/index.html is missing $expected" }
}

# Read only the archive's metadata and patch file. Never launch the installer.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::OpenRead($package.FullName)
try {
    foreach ($entry in 'SS-ZH.exe', 'zh-Hans.sspatch', 'source/Installer.cs') {
        $item = $archive.GetEntry("SocialismSimulator-ZH/$entry")
        if (!$item -or !$item.Length) { throw "Missing or empty $entry" }
    }
    $stream = $archive.GetEntry('SocialismSimulator-ZH/zh-Hans.sspatch').Open()
    try { $delta = (Get-FileHash -Algorithm SHA256 -InputStream $stream).Hash.ToLowerInvariant() }
    finally { $stream.Dispose() }
    if (!$installer.Contains(('DeltaHash="{0}"' -f $delta))) { throw 'Installer.cs patch digest mismatch' }
} finally {
    $archive.Dispose()
}

Write-Output "OK: v$version / Steam $build / SHA-256 $sha"
