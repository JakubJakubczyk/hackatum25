"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const electron_1 = require("electron");
const path_1 = __importDefault(require("path"));
const child_process_1 = require("child_process");
function createWindow() {
    const win = new electron_1.BrowserWindow({
        width: 1200,
        height: 800,
        title: "Logitech Studio",
        backgroundColor: '#101010',
        webPreferences: {
            preload: path_1.default.join(__dirname, 'preload.js'),
            nodeIntegration: false,
            contextIsolation: true,
        },
        // titleBarStyle: 'hiddenInset', // Removed per user request
    });
    if (process.env.VITE_DEV_SERVER_URL) {
        win.loadURL(process.env.VITE_DEV_SERVER_URL);
    }
    else {
        win.loadFile(path_1.default.join(__dirname, '../dist/index.html'));
    }
}
electron_1.app.whenReady().then(() => {
    createWindow();
    // IPC Handler: Get Installed Apps
    electron_1.ipcMain.handle('get-installed-apps', async () => {
        return new Promise((resolve) => {
            // Use system_profiler to get ALL installed applications
            (0, child_process_1.exec)('system_profiler SPApplicationsDataType -json', { maxBuffer: 10 * 1024 * 1024 }, (error, stdout) => {
                if (error) {
                    console.error(`exec error: ${error}`);
                    resolve([]);
                    return;
                }
                try {
                    const data = JSON.parse(stdout);
                    const applications = data.SPApplicationsDataType || [];
                    // Extract app names and paths, remove duplicates
                    const seenNames = new Set();
                    const apps = applications
                        .filter((app) => app._name && app.path)
                        .map((app) => ({
                        name: app._name,
                        path: app.path
                    }))
                        .filter((app) => {
                        if (seenNames.has(app.name)) {
                            return false;
                        }
                        seenNames.add(app.name);
                        return true;
                    })
                        .sort((a, b) => a.name.localeCompare(b.name));
                    console.log(`Found ${apps.length} applications`);
                    resolve(apps);
                }
                catch (parseError) {
                    console.error('Failed to parse system_profiler output:', parseError);
                    resolve([]);
                }
            });
        });
    });
    // IPC Handler: Get App Bundle ID
    electron_1.ipcMain.handle('get-app-bundle-id', async (_, appName) => {
        return new Promise((resolve, reject) => {
            // Use osascript to get the bundle ID
            const command = `osascript -e 'id of app "${appName}"'`;
            (0, child_process_1.exec)(command, (error, stdout) => {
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
    electron_1.app.on('activate', () => {
        if (electron_1.BrowserWindow.getAllWindows().length === 0) {
            createWindow();
        }
    });
});
electron_1.app.on('window-all-closed', () => {
    if (process.platform !== 'darwin') {
        electron_1.app.quit();
    }
});
