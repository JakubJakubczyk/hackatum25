import { app, BrowserWindow, ipcMain } from 'electron';
import path from 'path';
import { exec } from 'child_process';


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
}

app.whenReady().then(() => {
  createWindow();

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

  app.on('activate', () => {
    if (BrowserWindow.getAllWindows().length === 0) {
      createWindow();
    }
  });
});

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') {
    app.quit();
  }
});
