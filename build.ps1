# PowerShell构建脚本
Write-Host "Building VirtualKeysMod..." -ForegroundColor Green

# 确保src目录存在
if (!(Test-Path "src")) {
    New-Item -ItemType Directory -Path "src"
}

# 复制必要的文件
if (Test-Path "manifest.json") {
    Copy-Item manifest.json src/
}

# 构建
dotnet restore
dotnet build --configuration Release

# 创建发布目录
$releaseDir = "VirtualKeysMod"
if (Test-Path $releaseDir) {
    Remove-Item $releaseDir -Recurse -Force
}
New-Item -ItemType Directory -Path $releaseDir

# 复制文件
Copy-Item "src/manifest.json" -Destination $releaseDir/
Copy-Item "bin/VirtualKeysMod.dll" -Destination $releaseDir/

# 创建配置文件
$configContent = @'
{
  "PageUpButtonX": 20,
  "PageUpButtonY": 200,
  "PageDownButtonX": 20,
  "PageDownButtonY": 280,
  "ShowLabels": true,
  "ShowOnlyInMenu": false
}
'@
$configContent | Out-File -FilePath "$releaseDir/config.json" -Encoding UTF8

Write-Host "Build complete! Mod files are in the '$releaseDir' folder." -ForegroundColor Green
Write-Host "Copy this folder to your Stardew Valley/Mods directory." -ForegroundColor Yellow
