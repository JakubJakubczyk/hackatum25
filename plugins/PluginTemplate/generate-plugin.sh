#!/bin/bash

# Loupedeck Plugin Generator
# This script generates a new Loupedeck plugin from the template

set -e  # Exit on error

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check arguments
if [ $# -lt 2 ]; then
    echo -e "${RED}Error: Missing arguments.${NC}"
    echo "Usage: $0 targetAppName targetAppBundleId"
    exit 1
fi

targetAppName="$1"
targetAppBundleId="$2"

# Assign values
PLUGIN_NAME="$targetAppName"
APP_BUNDLE_ID="$targetAppBundleId"
APP_PROCESS_NAME="$targetAppName"
APP_DISPLAY_NAME="$targetAppName"
DESCRIPTION="A plugin to control ${targetAppName}"
AUTHOR="Logitech Studio"
VERSION="1.0"

# Create sanitized plugin name (remove spaces)
SAFE_PLUGIN_NAME=$(echo "$PLUGIN_NAME" | tr -d ' ')

echo -e "${BLUE}📖 Reading plugin configuration...${NC}"

echo -e "${GREEN}Plugin Name: ${SAFE_PLUGIN_NAME}${NC}"
echo -e "Bundle ID: ${APP_BUNDLE_ID}"
echo -e "Process Name: ${APP_PROCESS_NAME}"
echo -e "Display Name: ${APP_DISPLAY_NAME}"
echo ""

# Set output directory
OUTPUT_DIR="../${SAFE_PLUGIN_NAME}Plugin"

# Check if output directory already exists
if [ -d "$OUTPUT_DIR" ]; then
    echo -e "${YELLOW}Warning: $OUTPUT_DIR already exists${NC}"
    read -p "Do you want to overwrite it? (y/N): " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "Cancelled."
        exit 0
    fi
    rm -rf "$OUTPUT_DIR"
fi

echo -e "${BLUE}📂 Creating plugin directory...${NC}"
cp -r Template "$OUTPUT_DIR"

echo -e "${BLUE}🔄 Replacing placeholders...${NC}"

# Function to replace placeholders in a file
replace_placeholders() {
    local file=$1
    sed -i '' "s/{{PLUGIN_NAME}}/${SAFE_PLUGIN_NAME}/g" "$file"
    sed -i '' "s/{{APP_BUNDLE_ID}}/${APP_BUNDLE_ID}/g" "$file"
    sed -i '' "s/{{APP_PROCESS_NAME}}/${APP_PROCESS_NAME}/g" "$file"
    sed -i '' "s/{{APP_DISPLAY_NAME}}/${APP_DISPLAY_NAME}/g" "$file"
    sed -i '' "s/{{DESCRIPTION}}/${DESCRIPTION}/g" "$file"
    sed -i '' "s/{{AUTHOR}}/${AUTHOR}/g" "$file"
    sed -i '' "s/{{VERSION}}/${VERSION}/g" "$file"
}

# Find and replace in all files
find "$OUTPUT_DIR" -type f \( -name "*.cs" -o -name "*.csproj" -o -name "*.sln" -o -name "*.yaml" -o -name "*.yml" \) | while read file; do
    replace_placeholders "$file"
done

echo -e "${BLUE}📝 Renaming files...${NC}"

# Rename files with placeholders in their names
find "$OUTPUT_DIR" -depth -name "*{{PLUGIN_NAME}}*" | while read file; do
    newname=$(echo "$file" | sed "s/{{PLUGIN_NAME}}/${SAFE_PLUGIN_NAME}/g")
    mv "$file" "$newname"
done

echo -e "${GREEN}✅ Plugin generated successfully at: $OUTPUT_DIR${NC}"
echo ""
echo -e "${BLUE}🔨 Next steps:${NC}"
echo "1. cd $OUTPUT_DIR"
echo "2. /usr/local/share/dotnet/dotnet build src/"
echo "3. Restart Loupedeck"
echo ""
echo -e "${YELLOW}💡 Tip: You can add more commands by creating new files in src/Actions/${NC}"
