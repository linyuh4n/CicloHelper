export interface AppConfig {
  apiBaseUrl: string;
  useCaptcha: boolean;
}

let configCache: AppConfig | null = null;

export function getConfig(): AppConfig {
  if (configCache) {
    return configCache;
  }

  const apiBaseUrl = import.meta.env.VITE_API_BASE_URL;

  if (!apiBaseUrl) {
    throw new Error(
      "VITE_API_BASE_URL is not configured. Please set VITE_API_BASE_URL environment variable."
    );
  }

  // Validate URL format
  try {
    new URL(apiBaseUrl);
  } catch {
    throw new Error(`VITE_API_BASE_URL is not a valid URL: ${apiBaseUrl}`);
  }

  configCache = {
    apiBaseUrl: apiBaseUrl.replace(/\/$/, ""), // Remove trailing slash
    useCaptcha: false, // Will be updated after fetching from backend
  };

  return configCache;
}

export function setUseCaptcha(useCaptcha: boolean): void {
  if (configCache) {
    configCache.useCaptcha = useCaptcha;
  }
}

export function resetConfig(): void {
  configCache = null;
}
