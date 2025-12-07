#!/bin/bash

echo "Building VirtualKeysMod..."

# 确保src目录存在
mkdir -p src

# 复制必要的文件
if [ -f "manifest.json" ]; then
    cp manifest.json src/
fi

# 构建
dotnet restore
dotnet build --configuration Release

# 创建发布目录
RELEASE_DIR="VirtualKeysMod"
rm -rf "$RELEASE_DIR"
mkdir -p "$RELEASE_DIR"

# 复制文件
cp "src/manifest.json" "$RELEASE_DIR/"
cp "bin/VirtualKeysMod.dll" "$RELEASE_DIR/"

# 创建配置文件
cat > "$RELEASE_DIR/config.json" << EOF
{
  "PageUpButtonX": 20,
  "PageUpButtonY": 200,
  "PageDownButtonX": 20,
  "PageDownButtonY": 280,
  "ShowLabels": true,
  "ShowOnlyInMenu": false
}
EOF

echo "Build complete! Mod files are in the '$RELEASE_DIR' folder."
echo "Copy this folder to your Stardew Valley/Mods directory."
