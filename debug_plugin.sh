#!/bin/bash
# Debug script for Logitech DemoPlugin installation

echo "================================="
echo "Logitech Plugin Debug Script"
echo "================================="
echo ""

echo "Step 1: Checking build output..."
echo "--------------------------------"
if [ -d ~/hackatum25/DemoPlugin/bin/Debug/bin/ ]; then
    echo "✅ Build output directory exists"
    echo ""
    echo "Files in build output:"
    ls -lh ~/hackatum25/DemoPlugin/bin/Debug/bin/
    echo ""

    # Check for critical files
    if [ -f ~/hackatum25/DemoPlugin/bin/Debug/bin/DemoPlugin.dll ]; then
        echo "✅ DemoPlugin.dll found"
    else
        echo "❌ DemoPlugin.dll NOT FOUND"
    fi

    if [ -f ~/hackatum25/DemoPlugin/bin/Debug/bin/LoupedeckPackage.yaml ]; then
        echo "✅ LoupedeckPackage.yaml found in build output"
    else
        echo "❌ LoupedeckPackage.yaml NOT FOUND in build output"
        echo "   This is CRITICAL - checking source..."
        if [ -f ~/hackatum25/DemoPlugin/DemoPlugin/package/metadata/LoupedeckPackage.yaml ]; then
            echo "   Found in source at: DemoPlugin/package/metadata/LoupedeckPackage.yaml"
        fi
    fi
else
    echo "❌ Build output directory does not exist!"
    echo "   Expected: ~/hackatum25/DemoPlugin/bin/Debug/bin/"
    echo "   You need to build first: cd ~/hackatum25/DemoPlugin && dotnet build"
    exit 1
fi

echo ""
echo "Step 2: Cleaning old installations..."
echo "--------------------------------"
rm -rf ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin
rm -f ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin.link
echo "✅ Removed old plugin files"

echo ""
echo "Step 3: Installing plugin manually..."
echo "--------------------------------"
mkdir -p ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/
echo "✅ Created plugin directory"

# Copy build output
cp -r ~/hackatum25/DemoPlugin/bin/Debug/bin/* ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/
echo "✅ Copied build output files"

# Copy metadata
cp ~/hackatum25/DemoPlugin/DemoPlugin/package/metadata/* ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/
echo "✅ Copied metadata files"

echo ""
echo "Step 4: Verifying installation..."
echo "--------------------------------"
echo "Files in plugin directory:"
ls -lh ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/
echo ""

# Check critical files
if [ -f ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/DemoPlugin.dll ]; then
    echo "✅ DemoPlugin.dll installed"
else
    echo "❌ DemoPlugin.dll NOT in plugin directory!"
fi

if [ -f ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/LoupedeckPackage.yaml ]; then
    echo "✅ LoupedeckPackage.yaml installed"
    echo ""
    echo "Contents of LoupedeckPackage.yaml:"
    echo "---"
    cat ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/LoupedeckPackage.yaml
    echo "---"
else
    echo "❌ LoupedeckPackage.yaml NOT in plugin directory! THIS IS THE PROBLEM!"
fi

if [ -f ~/Library/Application\ Support/Logi/LogiPluginService/Plugins/DemoPlugin/Icon256x256.png ]; then
    echo "✅ Icon256x256.png installed"
else
    echo "⚠️  Icon256x256.png missing (not critical)"
fi

echo ""
echo "Step 5: Checking Logi Options+ logs..."
echo "--------------------------------"
if [ -d ~/Library/Logs/Logi/LogiPluginService/ ]; then
    echo "Recent log entries related to plugins:"
    tail -100 ~/Library/Logs/Logi/LogiPluginService/*.log 2>/dev/null | grep -i -C 2 "demo\|plugin.*load\|error" | tail -30
else
    echo "⚠️  Log directory not found - Logi Options+ may not be installed"
fi

echo ""
echo "Step 6: Restarting Logi Options+..."
echo "--------------------------------"
echo "Killing existing processes..."
killall "logioptionsplus" 2>/dev/null
killall "LogiPluginService" 2>/dev/null
sleep 2
echo "Starting Logi Options+..."
open /Applications/logioptionsplus.app
echo "✅ Logi Options+ restarted"

echo ""
echo "================================="
echo "Installation Complete!"
echo "================================="
echo ""
echo "Next steps:"
echo "1. Wait 5-10 seconds for Logi Options+ to fully start"
echo "2. Open Logi Options+ and click on your device"
echo "3. Try to customize a button"
echo "4. Look for 'Demo' in the plugins/actions list"
echo ""
echo "If you still don't see it, run this to check logs:"
echo "tail -50 ~/Library/Logs/Logi/LogiPluginService/*.log | grep -i demo"
echo ""
echo "What device do you have? (MX Creative Console, MX Master, Loupedeck, etc.)"
