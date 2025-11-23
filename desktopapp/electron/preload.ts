import { contextBridge, ipcRenderer } from 'electron';

window.addEventListener('DOMContentLoaded', () => {
  const replaceText = (selector: string, text: string) => {
    const element = document.getElementById(selector);
    if (element) element.innerText = text;
  };

  for (const type of ['chrome', 'node', 'electron']) {
    replaceText(`${type}-version`, process.versions[type as keyof NodeJS.ProcessVersions] || '');
  }
});

contextBridge.exposeInMainWorld('electronAPI', {
  getInstalledApps: () => ipcRenderer.invoke('get-installed-apps'),
  getAppBundleId: (appName: string) => ipcRenderer.invoke('get-app-bundle-id', appName),
  getPlugins: () => ipcRenderer.invoke('get-plugins'),
  onPluginsUpdated: (callback: (plugins: any[]) => void) => ipcRenderer.on('plugins-updated', (_event, value) => callback(value)),
});
