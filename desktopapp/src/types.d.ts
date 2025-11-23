export {};

declare global {
  interface Window {
    electronAPI: {
      getInstalledApps: () => Promise<Array<{ name: string; path: string }>>;
      getAppBundleId: (appName: string) => Promise<string | null>;
      getPlugins: () => Promise<Array<{ name: string; path: string; actions: Array<{ name: string; path: string }> }>>;
      onPluginsUpdated: (callback: (plugins: Array<{ name: string; path: string; actions: Array<{ name: string; path: string }> }>) => void) => void;
    };
  }
}
