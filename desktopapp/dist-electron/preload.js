"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const electron_1 = require("electron");
window.addEventListener('DOMContentLoaded', () => {
    const replaceText = (selector, text) => {
        const element = document.getElementById(selector);
        if (element)
            element.innerText = text;
    };
    for (const type of ['chrome', 'node', 'electron']) {
        replaceText(`${type}-version`, process.versions[type] || '');
    }
});
electron_1.contextBridge.exposeInMainWorld('electronAPI', {
    getInstalledApps: () => electron_1.ipcRenderer.invoke('get-installed-apps'),
    getAppBundleId: (appName) => electron_1.ipcRenderer.invoke('get-app-bundle-id', appName),
    getPlugins: () => electron_1.ipcRenderer.invoke('get-plugins'),
    onPluginsUpdated: (callback) => electron_1.ipcRenderer.on('plugins-updated', (_event, value) => callback(value)),
});
