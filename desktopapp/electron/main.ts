import { app, BrowserWindow, ipcMain } from 'electron';
import path from 'path';
import { exec } from 'child_process';
import fs from 'fs';

function createWindow() {
  const win = new BrowserWindow({
    width: 1200,
    height: 800,
    title: "Logitech Studio",
    backgroundColor: '#101010',
    webPreferences: {
      preload: path.join(__dirname, 'preload.js'),
      nodeIntegration: false,
      contextIsolation: true,
    },
    // titleBarStyle: 'hiddenInset', // Removed per user request
  });

  if (process.env.VITE_DEV_SERVER_URL) {
    win.loadURL(process.env.VITE_DEV_SERVER_URL);
  } else {
    win.loadFile(path.join(__dirname, '../dist/index.html'));
  }
  return win;
}

// Plugin System Logic
const PLUGINS_DIR = path.join(__dirname, '../../plugins');

interface PluginAction {
  name: string;
  path: string;
}

interface PluginApp {
  name: string;
  path: string;
  actions: PluginAction[];
}

function extractDisplayName(content: string): string | null {
  const match = content.match(/GetCommandDisplayName\s*\([^)]*\)\s*=>\s*"([^"]+)"/);
  if (match) return match[1];
  
  // Also try to match the constructor displayName parameter
  const constructorMatch = content.match(/displayName:\s*"([^"]+)"/);
  if (constructorMatch) return constructorMatch[1];

  // Match base constructor call: : base("Name", ...)
  const baseMatch = content.match(/:\s*base\s*\(\s*"([^"]+)"/);
  if (baseMatch) return baseMatch[1];

  return null;
}

function scanPlugins(): PluginApp[] {
  const plugins: PluginApp[] = [];
  
  if (!fs.existsSync(PLUGINS_DIR)) {
    console.warn(`Plugins directory not found: ${PLUGINS_DIR}`);
    return [];
  }

  const entries = fs.readdirSync(PLUGINS_DIR, { withFileTypes: true });
  
  for (const entry of entries) {
    if (entry.isDirectory() && (entry.name.endsWith('Plugin') || entry.name.includes('|Plugin'))) {
      const appName = entry.name.replace(/\|?Plugin$/, '').replace(/\|/g, ' ');
      const pluginPath = path.join(PLUGINS_DIR, entry.name);
      const actionsPath = path.join(pluginPath, 'src', 'Actions');
      
      const actions: PluginAction[] = [];
      
      if (fs.existsSync(actionsPath)) {
        const actionFiles = fs.readdirSync(actionsPath);
        for (const file of actionFiles) {
          if (file.endsWith('.cs')) {
            try {
              const content = fs.readFileSync(path.join(actionsPath, file), 'utf-8');
              const displayName = extractDisplayName(content);
              if (displayName) {
                actions.push({
                  name: displayName,
                  path: path.join(actionsPath, file)
                });
              }
            } catch (err) {
              console.error(`Error reading action file ${file}:`, err);
            }
          }
        }
      }

      if (actions.length > 0) {
        plugins.push({
          name: appName,
          path: pluginPath,
          actions: actions
        });
      }
    }
  }
  
  return plugins;
}

let mainWindow: BrowserWindow | null = null;

app.whenReady().then(() => {
  mainWindow = createWindow();

  // IPC Handler: Get Installed Apps
  ipcMain.handle('get-installed-apps', async () => {
    return new Promise((resolve) => {
      // Use system_profiler to get ALL installed applications
      exec('system_profiler SPApplicationsDataType -json', { maxBuffer: 10 * 1024 * 1024 }, (error, stdout) => {
        if (error) {
          console.error(`exec error: ${error}`);
          resolve([]);
          return;
        }
        
        try {
          const data = JSON.parse(stdout);
          const applications = data.SPApplicationsDataType || [];
          
          // Extract app names and paths, remove duplicates
          const seenNames = new Set<string>();
          const apps = applications
            .filter((app: any) => app._name && app.path)
            .map((app: any) => ({
              name: app._name,
              path: app.path
            }))
            .filter((app: { name: string; path: string }) => {
              if (seenNames.has(app.name)) {
                return false;
              }
              seenNames.add(app.name);
              return true;
            })
            .sort((a: { name: string; path: string }, b: { name: string; path: string }) => a.name.localeCompare(b.name));
          
          console.log(`Found ${apps.length} applications`);
          resolve(apps);
        } catch (parseError) {
          console.error('Failed to parse system_profiler output:', parseError);
          resolve([]);
        }
      });
    });
  });

  // IPC Handler: Get App Bundle ID
  ipcMain.handle('get-app-bundle-id', async (_, appName: string) => {
    return new Promise((resolve, reject) => {
      // Use osascript to get the bundle ID
      const command = `osascript -e 'id of app "${appName}"'`;
      exec(command, (error, stdout) => {
        if (error) {
          console.error(`osascript error for ${appName}: ${error}`);
          // Fallback or resolve null if not found/running (though id of app usually works if installed)
          resolve(null); 
          return;
        }
        resolve(stdout.trim());
      });
    });
  });

  // IPC Handler: Get Plugins
  ipcMain.handle('get-plugins', () => {
    return scanPlugins();
  });

  // Watch for changes in plugins directory
  if (fs.existsSync(PLUGINS_DIR)) {
    fs.watch(PLUGINS_DIR, { recursive: true }, (eventType, filename) => {
      console.log(`Plugin change detected: ${eventType} ${filename}`);
      if (mainWindow) {
        mainWindow.webContents.send('plugins-updated', scanPlugins());
      }
    });
  }

  app.on('activate', () => {
    if (BrowserWindow.getAllWindows().length === 0) {
      mainWindow = createWindow();
    }
  });
});

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') {
    app.quit();
  }
});
