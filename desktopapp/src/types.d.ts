export {};

declare global {
  interface Window {
    electronAPI: {
      getInstalledApps: () => Promise<Array<{ name: string; path: string }>>;
      getAppBundleId: (appName: string) => Promise<string | null>;
    };
  }
}
