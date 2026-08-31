import { apiClient } from './client';
import type { ApiResponse } from '../types';

export interface ApplicationSettings {
  id: string;
  studioName: string;
  serverName: string;
  publicBaseUrl: string;
  serverPort: number;
  defaultEventGalleryMode: 'GalleryOnly' | 'FaceSearchOnly' | 'Hybrid';
  enableWatermarkByDefault: boolean;
  enableFaceRecognitionByDefault: boolean;
  // Phase 6 — Studio Profile
  phone?: string;
  email?: string;
  website?: string;
  address?: string;
  instagram?: string;
  facebook?: string;
  whatsApp?: string;
  logoPath?: string;
  gstNumber?: string;
  // Phase 7 — Branding
  primaryColor: string;
  secondaryColor: string;
  brandTheme: string;
  galleryTheme: string;
  qrTheme: string;
  defaultWatermarkProfileId?: string;
  createdAt: string;
  updatedAt: string;
  // Phase 8 — Setup Wizard
  isSetupComplete: boolean;
  isPasswordChanged: boolean;
  photoStoragePath?: string;
  cacheStoragePath?: string;
  setupCompletedAt?: string;
}

export interface UpdateApplicationSettingsRequest {
  studioName: string;
  serverName: string;
  publicBaseUrl: string;
  serverPort: number;
  defaultEventGalleryMode: string;
  enableWatermarkByDefault: boolean;
  enableFaceRecognitionByDefault: boolean;
}

export interface NetworkInformation {
  hostName: string;
  machineName: string;
  primaryIpAddress: string;
  port: number;
  allIpAddresses: string[];
  accessibleLanUrl: string;
  isLanReachable: boolean;
}

export interface TestPublicUrlResult {
  isReachable: boolean;
  statusCode: number | null;
  responseTimeMs: number | null;
  errorMessage: string | null;
}

export interface UpdateStudioProfileRequest {
  phone?: string;
  email?: string;
  website?: string;
  address?: string;
  instagram?: string;
  facebook?: string;
  whatsApp?: string;
  logoPath?: string;
  gstNumber?: string;
}

export interface UpdateBrandingRequest {
  primaryColor: string;
  secondaryColor: string;
  brandTheme: string;
  galleryTheme: string;
  qrTheme: string;
  defaultWatermarkProfileId?: string | null;
  // Phase 8 — Setup Wizard
  isSetupComplete: boolean;
  isPasswordChanged: boolean;
  photoStoragePath?: string;
  cacheStoragePath?: string;
  setupCompletedAt?: string;
}

export interface SetupStatus {
  isSetupComplete: boolean;
  isPasswordChanged: boolean;
  hasStudioName: boolean;
  hasLogoUploaded: boolean;
  hasStoragePath: boolean;
  hasLicenseActivated: boolean;
  completedRequiredSteps: number;
  totalRequiredSteps: number;
}

export interface StoragePathValidation {
  isValid: boolean;
  exists: boolean;
  isWritable: boolean;
  wasCreated: boolean;
  freeSpaceGb: number;
  warningMessage: string | null;
  errorMessage: string | null;
}

export const applicationSettingsApi = {
  async get(): Promise<ApplicationSettings> {
    const res = await apiClient.get<ApiResponse<ApplicationSettings>>('/settings/application');
    return res.data.data!;
  },

  async update(data: UpdateApplicationSettingsRequest): Promise<void> {
    await apiClient.put('/settings/application', data);
  },

  async updateStudioProfile(data: UpdateStudioProfileRequest): Promise<void> {
    await apiClient.put('/settings/studio-profile', data);
  },

  async updateBranding(data: UpdateBrandingRequest): Promise<void> {
    await apiClient.put('/settings/branding', data);
  },

  async uploadLogo(file: File): Promise<{ logoPath: string; previewUrl: string }> {
    const form = new FormData();
    form.append('file', file);
    const res = await apiClient.post<ApiResponse<{ logoPath: string; previewUrl: string }>>(
      '/settings/logo',
      form,
      { headers: { 'Content-Type': 'multipart/form-data' } },
    );
    return res.data.data!;
  },

  getLogoPreviewUrl(): string {
    return '/api/settings/logo/preview';
  },

  async getNetworkInfo(port = 5000): Promise<NetworkInformation> {
    const res = await apiClient.get<ApiResponse<NetworkInformation>>(
      `/settings/network-info?port=${port}`,
    );
    return res.data.data!;
  },

  async testPublicUrl(url: string): Promise<TestPublicUrlResult> {
    const res = await apiClient.post<ApiResponse<TestPublicUrlResult>>(
      '/settings/test-public-url',
      { url },
    );
    return res.data.data!;
  },

  // ── Setup Wizard ──────────────────────────────────────────────────────────

  async getSetupStatus(): Promise<SetupStatus> {
    const res = await apiClient.get<ApiResponse<SetupStatus>>('/settings/setup-status');
    return res.data.data!;
  },

  async validateStoragePath(path: string, type: 'photos' | 'cache'): Promise<StoragePathValidation> {
    const res = await apiClient.post<ApiResponse<StoragePathValidation>>(
      '/settings/validate-storage-path',
      { path, pathType: type === 'photos' ? 0 : 1 },
    );
    return res.data.data!;
  },

  async saveStoragePaths(photoStoragePath: string, cacheStoragePath: string): Promise<void> {
    await apiClient.put('/settings/storage-paths', { photoStoragePath, cacheStoragePath });
  },

  async completeSetup(): Promise<void> {
    await apiClient.post('/settings/complete-setup', {});
  },
};
