/**
 * SetupWizardPage — First-run setup wizard (5 steps)
 *
 * Step 1: Secure Account  — change admin password
 * Step 2: Studio Identity — studio name, contact info
 * Step 3: Logo & Branding — logo upload, brand colors, themes
 * Step 4: Storage & Network — photo/cache paths, public URL
 * Step 5: License & Review — license status + complete setup
 */
import { useState, useCallback, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  CheckCircle2, Circle, Lock, Building2, Palette, HardDrive,
  BadgeCheck, Eye, EyeOff, Loader2, ChevronRight, ChevronLeft,
  Upload, Wifi, AlertTriangle, Check, Info,
} from 'lucide-react';
import toast from 'react-hot-toast';
import { applicationSettingsApi } from '../../api/applicationSettings';
import { authApi } from '../../api/auth';

// ── Password helpers ──────────────────────────────────────────────────────────

interface PasswordStrength {
  score: number; // 0-5
  label: string;
  color: string;
  rules: { label: string; met: boolean }[];
}

function evaluatePassword(password: string, current: string): PasswordStrength {
  const rules = [
    { label: 'At least 8 characters', met: password.length >= 8 },
    { label: 'At least one uppercase letter (A-Z)', met: /[A-Z]/.test(password) },
    { label: 'At least one lowercase letter (a-z)', met: /[a-z]/.test(password) },
    { label: 'At least one digit (0-9)', met: /[0-9]/.test(password) },
    { label: 'At least one special character', met: /[^A-Za-z0-9]/.test(password) },
    { label: 'Different from current password', met: password.length > 0 && password !== current },
  ];
  const score = rules.filter(r => r.met).length;
  const label =
    score <= 2 ? 'Weak' : score <= 4 ? 'Fair' : score === 5 ? 'Good' : 'Strong';
  const color =
    score <= 2 ? 'bg-red-500' : score <= 3 ? 'bg-yellow-500' : score <= 4 ? 'bg-blue-500' : 'bg-green-500';
  return { score, label, color, rules };
}

// ── Step definitions ──────────────────────────────────────────────────────────

const STEPS = [
  { id: 1, label: 'Secure Account', icon: Lock },
  { id: 2, label: 'Studio Identity', icon: Building2 },
  { id: 3, label: 'Logo & Branding', icon: Palette },
  { id: 4, label: 'Storage & Network', icon: HardDrive },
  { id: 5, label: 'Review & Complete', icon: BadgeCheck },
];

// ── Component ─────────────────────────────────────────────────────────────────

export default function SetupWizardPage() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [step, setStep] = useState(1);
  const [completedSteps, setCompletedSteps] = useState<Set<number>>(new Set());

  // ── Step 1 state ──────────────────────────────────────────────────────────
  const [s1, setS1] = useState({
    currentPassword: '',
    newPassword: '',
    confirmPassword: '',
    adminEmail: '',
    showCurrent: false,
    showNew: false,
    showConfirm: false,
    done: false,
  });

  // ── Step 2 state ──────────────────────────────────────────────────────────
  const [s2, setS2] = useState({
    studioName: '',
    phone: '',
    email: '',
    website: '',
    address: '',
  });

  // ── Step 3 state ──────────────────────────────────────────────────────────
  const [s3, setS3] = useState({
    primaryColor: '#6366f1',
    secondaryColor: '#8b5cf6',
    brandTheme: 'dark',
    galleryTheme: 'minimal',
    qrTheme: 'standard',
    logoPreview: '',
    logoFile: null as File | null,
  });

  // ── Step 4 state ──────────────────────────────────────────────────────────
  const [s4, setS4] = useState({
    photoStoragePath: '',
    cacheStoragePath: '',
    publicBaseUrl: '',
    photoValidation: null as import('../../api/applicationSettings').StoragePathValidation | null,
    cacheValidation: null as import('../../api/applicationSettings').StoragePathValidation | null,
    validatingPhoto: false,
    validatingCache: false,
  });

  // ── Current settings query ─────────────────────────────────────────────────
  const { data: settingsData } = useQuery({
    queryKey: ['application-settings-wizard'],
    queryFn: applicationSettingsApi.get,
    staleTime: 60_000,
  });

  // Sync server data into local wizard state once on load.
  // useEffect ensures no side effects during render (avoids StrictMode double-fire issues).
  useEffect(() => {
    if (!settingsData) return;
    setS2(p => p.studioName ? p : { ...p, studioName: settingsData.studioName ?? '' });
    setS4(p => p.photoStoragePath ? p : {
      ...p,
      photoStoragePath: settingsData.photoStoragePath ?? '',
      cacheStoragePath: settingsData.cacheStoragePath ?? '',
      publicBaseUrl: settingsData.publicBaseUrl ?? '',
    });
    if (settingsData.primaryColor) {
      setS3(p => ({
        ...p,
        primaryColor: settingsData.primaryColor,
        secondaryColor: settingsData.secondaryColor,
        brandTheme: settingsData.brandTheme,
        galleryTheme: settingsData.galleryTheme,
        qrTheme: settingsData.qrTheme,
      }));
    }
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [settingsData]);

  // ── Mutations ─────────────────────────────────────────────────────────────
  const changePasswordMutation = useMutation({
    mutationFn: () =>
      authApi.changePassword({
        currentPassword: s1.currentPassword,
        newPassword: s1.newPassword,
        confirmNewPassword: s1.confirmPassword,
      }),
    onSuccess: () => {
      setS1(p => ({ ...p, done: true }));
      markComplete(1);
      toast.success('Password updated');
    },
    onError: (err: unknown) => {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message ?? 'Password change failed';
      toast.error(msg);
    },
  });

  const saveStudioMutation = useMutation({
    mutationFn: () =>
      applicationSettingsApi.updateStudioProfile({
        studioName: s2.studioName.trim(),
        phone: s2.phone.trim() || undefined,
        email: s2.email.trim() || undefined,
        website: s2.website.trim() || undefined,
        address: s2.address.trim() || undefined,
      }),
    onSuccess: () => {
      markComplete(2);
      advance();
      toast.success('Studio identity saved');
    },
    onError: () => toast.error('Failed to save studio details'),
  });

  const saveBrandingMutation = useMutation({
    mutationFn: async () => {
      if (s3.logoFile) {
        await applicationSettingsApi.uploadLogo(s3.logoFile);
      }
      await applicationSettingsApi.updateBranding({
        primaryColor: s3.primaryColor,
        secondaryColor: s3.secondaryColor,
        brandTheme: s3.brandTheme,
        galleryTheme: s3.galleryTheme,
        qrTheme: s3.qrTheme,
      });
    },
    onSuccess: () => {
      markComplete(3);
      advance();
      toast.success('Branding saved');
    },
    onError: () => toast.error('Failed to save branding'),
  });

  const saveStorageMutation = useMutation({
    mutationFn: () =>
      applicationSettingsApi.saveStoragePaths(s4.photoStoragePath, s4.cacheStoragePath),
    onSuccess: () => {
      markComplete(4);
      advance();
      toast.success('Storage paths saved');
    },
    onError: () => toast.error('Failed to save storage paths'),
  });

  const completeSetupMutation = useMutation({
    mutationFn: applicationSettingsApi.completeSetup,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['setup-status'] });
      queryClient.invalidateQueries({ queryKey: ['application-settings'] });
      toast.success('🎉 Studio setup complete! Welcome to PixBridge.');
      navigate('/admin/dashboard');
    },
    onError: () => toast.error('Failed to complete setup'),
  });

  // ── Helpers ───────────────────────────────────────────────────────────────
  const markComplete = (n: number) => setCompletedSteps(prev => new Set([...prev, n]));
  const advance = () => setStep(s => Math.min(s + 1, 5));

  const validatePath = useCallback(async (type: 'photo' | 'cache') => {
    const path = type === 'photo' ? s4.photoStoragePath : s4.cacheStoragePath;
    if (!path.trim()) return;
    if (type === 'photo') setS4(p => ({ ...p, validatingPhoto: true }));
    else setS4(p => ({ ...p, validatingCache: true }));
    try {
      const result = await applicationSettingsApi.validateStoragePath(path, type === 'photo' ? 'photos' : 'cache');
      if (type === 'photo') setS4(p => ({ ...p, photoValidation: result, validatingPhoto: false }));
      else setS4(p => ({ ...p, cacheValidation: result, validatingCache: false }));
    } catch {
      if (type === 'photo') setS4(p => ({ ...p, validatingPhoto: false }));
      else setS4(p => ({ ...p, validatingCache: false }));
    }
  }, [s4.photoStoragePath, s4.cacheStoragePath]);

  // ── Render helpers ────────────────────────────────────────────────────────
  const strength = evaluatePassword(s1.newPassword, s1.currentPassword);
  const s1Valid =
    s1.done ||
    (s1.currentPassword.length > 0 &&
      strength.score >= 5 &&
      s1.newPassword === s1.confirmPassword);

  const s2Valid = s2.studioName.trim().length >= 2;

  const s4Valid =
    s4.photoStoragePath.trim().length > 0 &&
    s4.cacheStoragePath.trim().length > 0 &&
    (s4.photoValidation?.isValid ?? false) &&
    (s4.cacheValidation?.isValid ?? false);

  // ── Step handlers ─────────────────────────────────────────────────────────
  const handleStep1Next = () => {
    if (s1.done) { advance(); return; }
    if (!s1Valid) { toast.error('Fix password errors before continuing'); return; }
    changePasswordMutation.mutate();
  };

  const handleStep2Next = () => {
    if (!s2Valid) { toast.error('Studio name is required (min 2 characters)'); return; }
    saveStudioMutation.mutate();
  };

  const handleStep3Next = () => saveBrandingMutation.mutate();

  const handleStep4Next = () => {
    if (!s4Valid) { toast.error('Validate both storage paths before continuing'); return; }
    saveStorageMutation.mutate();
  };

  const handleLogoFile = (file: File) => {
    setS3(p => ({ ...p, logoFile: file, logoPreview: URL.createObjectURL(file) }));
  };

  // ── UI ────────────────────────────────────────────────────────────────────
  return (
    <div className="min-h-screen bg-gray-950 flex flex-col items-center justify-start px-4 py-10">
      {/* Header */}
      <div className="mb-8 text-center">
        <div className="flex items-center justify-center gap-2 mb-2">
          <BadgeCheck className="w-7 h-7 text-indigo-400" />
          <span className="text-xl font-bold text-white">PixBridge Studio OS</span>
        </div>
        <p className="text-gray-400 text-sm">Complete the setup to start using your studio platform</p>
      </div>

      {/* Step indicator */}
      <div className="w-full max-w-3xl mb-8">
        <div className="flex items-center justify-between">
          {STEPS.map((s, i) => {
            const done = completedSteps.has(s.id);
            const active = step === s.id;
            const Icon = s.icon;
            return (
              <div key={s.id} className="flex-1 flex flex-col items-center relative">
                {i < STEPS.length - 1 && (
                  <div className={`absolute top-4 left-1/2 w-full h-0.5 ${done ? 'bg-indigo-500' : 'bg-gray-700'}`} />
                )}
                <div
                  className={`relative z-10 w-9 h-9 rounded-full flex items-center justify-center border-2 transition-colors
                    ${done ? 'bg-indigo-600 border-indigo-500' : active ? 'bg-gray-800 border-indigo-400' : 'bg-gray-900 border-gray-700'}`}
                >
                  {done ? <Check className="w-4 h-4 text-white" /> : <Icon className={`w-4 h-4 ${active ? 'text-indigo-300' : 'text-gray-500'}`} />}
                </div>
                <span className={`mt-1.5 text-xs font-medium ${active ? 'text-indigo-300' : done ? 'text-gray-300' : 'text-gray-600'}`}>
                  {s.label}
                </span>
              </div>
            );
          })}
        </div>
      </div>

      {/* Card */}
      <div className="w-full max-w-2xl bg-gray-900 rounded-2xl border border-gray-800 shadow-xl p-8">

        {/* ── Step 1: Secure Account ─────────────────────────────────────────── */}
        {step === 1 && (
          <div>
            <StepHeader
              icon={<Lock className="w-5 h-5 text-indigo-400" />}
              title="Secure Your Admin Account"
              subtitle="The default password must be changed before you can use the platform."
            />

            {s1.done ? (
              <div className="flex items-center gap-3 p-4 bg-green-900/30 border border-green-700 rounded-xl text-green-400">
                <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
                <span>Password has already been updated in this session.</span>
              </div>
            ) : (
              <div className="space-y-4">
                <PasswordField
                  label="Current Password"
                  value={s1.currentPassword}
                  show={s1.showCurrent}
                  onToggle={() => setS1(p => ({ ...p, showCurrent: !p.showCurrent }))}
                  onChange={v => setS1(p => ({ ...p, currentPassword: v }))}
                  required
                />
                <PasswordField
                  label="New Password"
                  value={s1.newPassword}
                  show={s1.showNew}
                  onToggle={() => setS1(p => ({ ...p, showNew: !p.showNew }))}
                  onChange={v => setS1(p => ({ ...p, newPassword: v }))}
                  required
                />

                {/* Strength meter */}
                {s1.newPassword.length > 0 && (
                  <div className="space-y-2">
                    <div className="flex justify-between text-xs text-gray-400">
                      <span>Password strength</span>
                      <span className={
                        strength.score <= 2 ? 'text-red-400' :
                        strength.score <= 3 ? 'text-yellow-400' :
                        strength.score <= 4 ? 'text-blue-400' : 'text-green-400'
                      }>{strength.label}</span>
                    </div>
                    <div className="flex gap-1">
                      {Array.from({ length: 6 }).map((_, i) => (
                        <div
                          key={i}
                          className={`h-1.5 flex-1 rounded-full transition-colors ${i < strength.score ? strength.color : 'bg-gray-700'}`}
                        />
                      ))}
                    </div>
                    <ul className="grid grid-cols-2 gap-1 mt-2">
                      {strength.rules.map(r => (
                        <li key={r.label} className={`flex items-center gap-1.5 text-xs ${r.met ? 'text-green-400' : 'text-gray-500'}`}>
                          {r.met ? <CheckCircle2 className="w-3.5 h-3.5 flex-shrink-0" /> : <Circle className="w-3.5 h-3.5 flex-shrink-0" />}
                          {r.label}
                        </li>
                      ))}
                    </ul>
                  </div>
                )}

                <PasswordField
                  label="Confirm New Password"
                  value={s1.confirmPassword}
                  show={s1.showConfirm}
                  onToggle={() => setS1(p => ({ ...p, showConfirm: !p.showConfirm }))}
                  onChange={v => setS1(p => ({ ...p, confirmPassword: v }))}
                  required
                  error={
                    s1.confirmPassword.length > 0 && s1.confirmPassword !== s1.newPassword
                      ? 'Passwords do not match'
                      : undefined
                  }
                />

                <div>
                  <label className="block text-sm text-gray-300 mb-1">
                    Admin Email <span className="text-gray-500 font-normal">(optional, for recovery)</span>
                  </label>
                  <input
                    type="email"
                    value={s1.adminEmail}
                    onChange={e => setS1(p => ({ ...p, adminEmail: e.target.value }))}
                    placeholder="admin@yourstudio.com"
                    className="w-full bg-gray-800 border border-gray-700 rounded-lg px-4 py-2.5 text-white text-sm focus:outline-none focus:border-indigo-500"
                  />
                </div>
              </div>
            )}

            <StepNav
              onNext={handleStep1Next}
              nextLabel={s1.done ? 'Continue' : 'Update Password'}
              loading={changePasswordMutation.isPending}
              canNext={s1Valid || s1.done}
            />
          </div>
        )}

        {/* ── Step 2: Studio Identity ───────────────────────────────────────── */}
        {step === 2 && (
          <div>
            <StepHeader
              icon={<Building2 className="w-5 h-5 text-indigo-400" />}
              title="Studio Identity"
              subtitle="Tell us about your studio. This information appears on galleries and guest communications."
            />
            <div className="space-y-4">
              <Field
                label="Studio Name"
                value={s2.studioName}
                onChange={v => setS2(p => ({ ...p, studioName: v }))}
                placeholder="e.g. Luminance Photography"
                required
                minLength={2}
                error={
                  s2.studioName.length > 0 && s2.studioName.trim().length < 2
                    ? 'Studio name must be at least 2 characters'
                    : undefined
                }
              />
              <div className="grid grid-cols-2 gap-4">
                <Field
                  label="Phone"
                  value={s2.phone}
                  onChange={v => setS2(p => ({ ...p, phone: v }))}
                  placeholder="+91 98765 43210"
                  type="tel"
                />
                <Field
                  label="Email"
                  value={s2.email}
                  onChange={v => setS2(p => ({ ...p, email: v }))}
                  placeholder="studio@example.com"
                  type="email"
                />
              </div>
              <Field
                label="Website"
                value={s2.website}
                onChange={v => setS2(p => ({ ...p, website: v }))}
                placeholder="https://yourstudio.com"
                type="url"
              />
              <Field
                label="Address"
                value={s2.address}
                onChange={v => setS2(p => ({ ...p, address: v }))}
                placeholder="123 Studio Lane, Chennai, TN 600001"
              />
            </div>
            <StepNav
              onBack={() => setStep(1)}
              onNext={handleStep2Next}
              loading={saveStudioMutation.isPending}
              canNext={s2Valid}
            />
          </div>
        )}

        {/* ── Step 3: Logo & Branding ───────────────────────────────────────── */}
        {step === 3 && (
          <div>
            <StepHeader
              icon={<Palette className="w-5 h-5 text-indigo-400" />}
              title="Logo & Branding"
              subtitle="Upload your studio logo and set brand colors. These appear on galleries, QR codes, and watermarks."
            />
            <div className="space-y-6">
              {/* Logo upload */}
              <div>
                <label className="block text-sm font-medium text-gray-300 mb-2">Studio Logo</label>
                <LogoUpload
                  preview={s3.logoPreview || (s3.logoPreview === '' ? undefined : s3.logoPreview)}
                  onFile={handleLogoFile}
                />
                <p className="text-xs text-gray-500 mt-1">PNG or SVG recommended. Max 5 MB. Transparent background works best.</p>
              </div>

              {/* Brand colors */}
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-300 mb-1.5">Primary Color</label>
                  <div className="flex items-center gap-3">
                    <input type="color" value={s3.primaryColor} onChange={e => setS3(p => ({ ...p, primaryColor: e.target.value }))}
                      className="h-10 w-14 cursor-pointer rounded-lg border border-gray-700 bg-transparent p-0.5" />
                    <input type="text" value={s3.primaryColor} onChange={e => setS3(p => ({ ...p, primaryColor: e.target.value }))}
                      className="flex-1 bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-white text-sm font-mono focus:outline-none focus:border-indigo-500" />
                  </div>
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-300 mb-1.5">Secondary Color</label>
                  <div className="flex items-center gap-3">
                    <input type="color" value={s3.secondaryColor} onChange={e => setS3(p => ({ ...p, secondaryColor: e.target.value }))}
                      className="h-10 w-14 cursor-pointer rounded-lg border border-gray-700 bg-transparent p-0.5" />
                    <input type="text" value={s3.secondaryColor} onChange={e => setS3(p => ({ ...p, secondaryColor: e.target.value }))}
                      className="flex-1 bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-white text-sm font-mono focus:outline-none focus:border-indigo-500" />
                  </div>
                </div>
              </div>

              {/* Themes */}
              <ThemeSelector
                label="App Theme"
                options={[
                  { value: 'dark', label: 'Studio Dark' },
                  { value: 'light', label: 'Studio Light' },
                  { value: 'midnight', label: 'Midnight' },
                ]}
                value={s3.brandTheme}
                onChange={v => setS3(p => ({ ...p, brandTheme: v }))}
              />
              <ThemeSelector
                label="Gallery Theme"
                options={[
                  { value: 'minimal', label: 'Minimal' },
                  { value: 'masonry', label: 'Masonry' },
                  { value: 'cinematic', label: 'Cinematic' },
                ]}
                value={s3.galleryTheme}
                onChange={v => setS3(p => ({ ...p, galleryTheme: v }))}
              />
            </div>
            <StepNav
              onBack={() => setStep(2)}
              onNext={handleStep3Next}
              loading={saveBrandingMutation.isPending}
              canNext
              nextLabel="Save & Continue"
              skipLabel="Skip for now"
              onSkip={() => { markComplete(3); advance(); }}
            />
          </div>
        )}

        {/* ── Step 4: Storage & Network ─────────────────────────────────────── */}
        {step === 4 && (
          <div>
            <StepHeader
              icon={<HardDrive className="w-5 h-5 text-indigo-400" />}
              title="Storage & Network"
              subtitle="Configure where photos are stored and how guests access your galleries."
            />
            <div className="space-y-6">
              <StoragePathInput
                label="Photo Storage Path"
                description="Where uploaded event photos are stored. Choose a drive with ample space (100 GB+ recommended)."
                value={s4.photoStoragePath}
                onChange={v => setS4(p => ({ ...p, photoStoragePath: v, photoValidation: null }))}
                onValidate={() => validatePath('photo')}
                validating={s4.validatingPhoto}
                validation={s4.photoValidation}
                placeholder="D:\PixBridge\Photos"
              />
              <StoragePathInput
                label="Cache & Thumbnail Path"
                description="Where thumbnails and AI face index files are stored."
                value={s4.cacheStoragePath}
                onChange={v => setS4(p => ({ ...p, cacheStoragePath: v, cacheValidation: null }))}
                onValidate={() => validatePath('cache')}
                validating={s4.validatingCache}
                validation={s4.cacheValidation}
                placeholder="D:\PixBridge\Cache"
              />

              <div>
                <label className="block text-sm font-medium text-gray-300 mb-1.5">
                  Public Base URL <span className="text-gray-500 font-normal">(optional)</span>
                </label>
                <p className="text-xs text-gray-500 mb-2">
                  The URL guests use to access galleries. Leave blank to use LAN IP auto-detection.
                </p>
                <div className="flex gap-2">
                  <input
                    type="url"
                    value={s4.publicBaseUrl}
                    onChange={e => setS4(p => ({ ...p, publicBaseUrl: e.target.value }))}
                    placeholder="http://192.168.1.100:5000"
                    className="flex-1 bg-gray-800 border border-gray-700 rounded-lg px-4 py-2.5 text-white text-sm focus:outline-none focus:border-indigo-500"
                  />
                  <button
                    type="button"
                    className="flex items-center gap-2 px-4 py-2.5 bg-gray-700 hover:bg-gray-600 rounded-lg text-sm text-gray-200 transition-colors"
                  >
                    <Wifi className="w-4 h-4" /> Auto-detect
                  </button>
                </div>
              </div>
            </div>
            <StepNav
              onBack={() => setStep(3)}
              onNext={handleStep4Next}
              loading={saveStorageMutation.isPending}
              canNext={s4Valid}
            />
          </div>
        )}

        {/* ── Step 5: Review & Complete ─────────────────────────────────────── */}
        {step === 5 && (
          <div>
            <StepHeader
              icon={<BadgeCheck className="w-5 h-5 text-indigo-400" />}
              title="Review & Complete Setup"
              subtitle="Review your setup summary and launch your PixBridge Studio OS."
            />

            <div className="space-y-3 mb-6">
              <SummaryRow label="Secure Account" done={completedSteps.has(1)} detail={completedSteps.has(1) ? 'Admin password updated' : 'Password not changed'} />
              <SummaryRow label="Studio Identity" done={completedSteps.has(2)} detail={s2.studioName || '—'} />
              <SummaryRow label="Logo & Branding" done={completedSteps.has(3)} detail={completedSteps.has(3) ? 'Brand configured' : 'Using defaults'} optional />
              <SummaryRow label="Storage & Network" done={completedSteps.has(4)} detail={completedSteps.has(4) ? s4.photoStoragePath : 'Not configured'} />
            </div>

            {/* License info card */}
            <LicenseInfoCard />

            {!completedSteps.has(1) && (
              <div className="flex items-start gap-3 p-4 bg-yellow-900/20 border border-yellow-700 rounded-xl text-yellow-400 text-sm mb-4">
                <AlertTriangle className="w-5 h-5 flex-shrink-0 mt-0.5" />
                <span>You have not updated your admin password. For security, please go back and complete Step 1 before finishing setup.</span>
              </div>
            )}

            <div className="flex items-center gap-3 mt-6">
              <button
                type="button"
                onClick={() => setStep(4)}
                className="flex items-center gap-2 px-4 py-2.5 bg-gray-800 hover:bg-gray-700 text-gray-300 rounded-xl text-sm transition-colors"
              >
                <ChevronLeft className="w-4 h-4" /> Back
              </button>
              <button
                type="button"
                onClick={() => completeSetupMutation.mutate()}
                disabled={completeSetupMutation.isPending}
                className="flex-1 flex items-center justify-center gap-2 px-6 py-3 bg-indigo-600 hover:bg-indigo-500 disabled:opacity-60 text-white font-semibold rounded-xl transition-colors"
              >
                {completeSetupMutation.isPending ? (
                  <Loader2 className="w-4 h-4 animate-spin" />
                ) : (
                  <CheckCircle2 className="w-4 h-4" />
                )}
                Complete Setup & Launch Studio
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

// ── Sub-components ─────────────────────────────────────────────────────────────

function StepHeader({ icon, title, subtitle }: { icon: React.ReactNode; title: string; subtitle: string }) {
  return (
    <div className="flex items-start gap-3 mb-6">
      <div className="p-2.5 bg-indigo-900/40 rounded-xl">{icon}</div>
      <div>
        <h2 className="text-lg font-semibold text-white">{title}</h2>
        <p className="text-sm text-gray-400 mt-0.5">{subtitle}</p>
      </div>
    </div>
  );
}

function StepNav({
  onBack, onNext, onSkip, nextLabel = 'Save & Continue', skipLabel,
  loading = false, canNext = true,
}: {
  onBack?: () => void;
  onNext: () => void;
  onSkip?: () => void;
  nextLabel?: string;
  skipLabel?: string;
  loading?: boolean;
  canNext?: boolean;
}) {
  return (
    <div className="flex items-center justify-between mt-8 pt-6 border-t border-gray-800">
      <div className="flex gap-2">
        {onBack && (
          <button
            type="button"
            onClick={onBack}
            className="flex items-center gap-2 px-4 py-2.5 bg-gray-800 hover:bg-gray-700 text-gray-300 rounded-xl text-sm transition-colors"
          >
            <ChevronLeft className="w-4 h-4" /> Back
          </button>
        )}
        {onSkip && skipLabel && (
          <button
            type="button"
            onClick={onSkip}
            className="px-4 py-2.5 text-gray-500 hover:text-gray-300 text-sm transition-colors"
          >
            {skipLabel}
          </button>
        )}
      </div>
      <button
        type="button"
        onClick={onNext}
        disabled={loading || !canNext}
        className="flex items-center gap-2 px-6 py-2.5 bg-indigo-600 hover:bg-indigo-500 disabled:opacity-60 text-white font-medium rounded-xl text-sm transition-colors"
      >
        {loading ? <Loader2 className="w-4 h-4 animate-spin" /> : null}
        {nextLabel} {!loading && <ChevronRight className="w-4 h-4" />}
      </button>
    </div>
  );
}

function PasswordField({
  label, value, show, onToggle, onChange, required, error,
}: {
  label: string;
  value: string;
  show: boolean;
  onToggle: () => void;
  onChange: (v: string) => void;
  required?: boolean;
  error?: string;
}) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-300 mb-1.5">
        {label} {required && <span className="text-red-400">*</span>}
      </label>
      <div className="relative">
        <input
          type={show ? 'text' : 'password'}
          value={value}
          onChange={e => onChange(e.target.value)}
          autoComplete="off"
          className={`w-full bg-gray-800 border ${error ? 'border-red-500' : 'border-gray-700'} rounded-lg px-4 py-2.5 pr-10 text-white text-sm focus:outline-none focus:border-indigo-500`}
        />
        <button
          type="button"
          onClick={onToggle}
          className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-200"
        >
          {show ? <EyeOff className="w-4 h-4" /> : <Eye className="w-4 h-4" />}
        </button>
      </div>
      {error && <p className="text-xs text-red-400 mt-1">{error}</p>}
    </div>
  );
}

function Field({
  label, value, onChange, placeholder, required, type = 'text', minLength, error,
}: {
  label: string;
  value: string;
  onChange: (v: string) => void;
  placeholder?: string;
  required?: boolean;
  type?: string;
  minLength?: number;
  error?: string;
}) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-300 mb-1.5">
        {label} {required && <span className="text-red-400">*</span>}
      </label>
      <input
        type={type}
        value={value}
        onChange={e => onChange(e.target.value)}
        placeholder={placeholder}
        minLength={minLength}
        className={`w-full bg-gray-800 border ${error ? 'border-red-500' : 'border-gray-700'} rounded-lg px-4 py-2.5 text-white text-sm focus:outline-none focus:border-indigo-500 placeholder:text-gray-600`}
      />
      {error && <p className="text-xs text-red-400 mt-1">{error}</p>}
    </div>
  );
}

function ThemeSelector({
  label, options, value, onChange,
}: {
  label: string;
  options: { value: string; label: string }[];
  value: string;
  onChange: (v: string) => void;
}) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-300 mb-2">{label}</label>
      <div className="flex gap-2">
        {options.map(o => (
          <button
            key={o.value}
            type="button"
            onClick={() => onChange(o.value)}
            className={`flex-1 py-2 px-3 rounded-lg text-sm border transition-colors
              ${value === o.value
                ? 'bg-indigo-600 border-indigo-500 text-white'
                : 'bg-gray-800 border-gray-700 text-gray-400 hover:border-gray-500'}`}
          >
            {o.label}
          </button>
        ))}
      </div>
    </div>
  );
}

function LogoUpload({ preview, onFile }: { preview?: string; onFile: (f: File) => void }) {
  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    const file = e.dataTransfer.files[0];
    if (file) onFile(file);
  };
  return (
    <label
      onDrop={handleDrop}
      onDragOver={e => e.preventDefault()}
      className="flex flex-col items-center justify-center w-full h-32 border-2 border-dashed border-gray-700 rounded-xl cursor-pointer hover:border-indigo-500 transition-colors bg-gray-800/50"
    >
      {preview ? (
        <img src={preview} alt="Studio logo preview" className="max-h-24 max-w-48 object-contain" />
      ) : (
        <>
          <Upload className="w-6 h-6 text-gray-500 mb-2" />
          <span className="text-sm text-gray-400">Drag & drop or <span className="text-indigo-400 underline">browse</span></span>
        </>
      )}
      <input type="file" accept="image/png,image/svg+xml,image/jpeg" className="hidden" onChange={e => { if (e.target.files?.[0]) onFile(e.target.files[0]); }} />
    </label>
  );
}

function StoragePathInput({
  label, description, value, onChange, onValidate, validating, validation, placeholder,
}: {
  label: string;
  description: string;
  value: string;
  onChange: (v: string) => void;
  onValidate: () => void;
  validating: boolean;
  validation: import('../../api/applicationSettings').StoragePathValidation | null;
  placeholder: string;
}) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-300 mb-1">{label}</label>
      <p className="text-xs text-gray-500 mb-2">{description}</p>
      <div className="flex gap-2">
        <input
          type="text"
          value={value}
          onChange={e => onChange(e.target.value)}
          onBlur={onValidate}
          placeholder={placeholder}
          className={`flex-1 bg-gray-800 border rounded-lg px-4 py-2.5 text-white text-sm focus:outline-none font-mono
            ${validation == null ? 'border-gray-700 focus:border-indigo-500' :
              validation.isValid ? 'border-green-600' : 'border-red-500'}`}
        />
        <button
          type="button"
          onClick={onValidate}
          disabled={validating || !value.trim()}
          className="flex items-center gap-2 px-4 py-2.5 bg-gray-700 hover:bg-gray-600 disabled:opacity-50 text-sm text-gray-200 rounded-lg transition-colors"
        >
          {validating ? <Loader2 className="w-4 h-4 animate-spin" /> : <Check className="w-4 h-4" />}
          Validate
        </button>
      </div>
      {validation && (
        <div className={`mt-2 p-3 rounded-lg text-xs space-y-1 ${validation.isValid ? 'bg-green-900/20 border border-green-800' : 'bg-red-900/20 border border-red-800'}`}>
          {validation.isValid ? (
            <>
              <div className="flex items-center gap-1.5 text-green-400">
                <CheckCircle2 className="w-3.5 h-3.5" />
                Path is valid and writable · {validation.freeSpaceGb.toFixed(1)} GB free
                {validation.wasCreated && ' · Directory created'}
              </div>
              {validation.warningMessage && (
                <div className="flex items-center gap-1.5 text-yellow-400">
                  <AlertTriangle className="w-3.5 h-3.5" /> {validation.warningMessage}
                </div>
              )}
            </>
          ) : (
            <div className="flex items-center gap-1.5 text-red-400">
              <Info className="w-3.5 h-3.5" /> {validation.errorMessage ?? 'Path validation failed'}
            </div>
          )}
        </div>
      )}
    </div>
  );
}

function SummaryRow({ label, done, detail, optional = false }: { label: string; done: boolean; detail: string; optional?: boolean }) {
  return (
    <div className="flex items-center justify-between py-3 px-4 bg-gray-800 rounded-xl">
      <div className="flex items-center gap-3">
        {done
          ? <CheckCircle2 className="w-4 h-4 text-green-400 flex-shrink-0" />
          : optional
            ? <Circle className="w-4 h-4 text-gray-600 flex-shrink-0" />
            : <AlertTriangle className="w-4 h-4 text-yellow-400 flex-shrink-0" />
        }
        <span className="text-sm font-medium text-gray-200">{label}</span>
        {optional && <span className="text-xs text-gray-600 bg-gray-700 px-1.5 py-0.5 rounded">optional</span>}
      </div>
      <span className="text-xs text-gray-400 max-w-xs truncate text-right">{detail}</span>
    </div>
  );
}

function LicenseInfoCard() {
  const { data } = useQuery({
    queryKey: ['setup-status'],
    queryFn: applicationSettingsApi.getSetupStatus,
    staleTime: 30_000,
  });

  return (
    <div className="p-4 bg-indigo-900/20 border border-indigo-800 rounded-xl mb-4">
      <div className="flex items-center gap-2 mb-2">
        <BadgeCheck className="w-4 h-4 text-indigo-400" />
        <span className="text-sm font-semibold text-indigo-300">License Status</span>
      </div>
      {data?.hasLicenseActivated ? (
        <p className="text-sm text-green-400">✓ License active — All features unlocked</p>
      ) : (
        <p className="text-sm text-gray-400">
          30-day free trial active. You can activate a license key in{' '}
          <span className="text-indigo-300">Settings → License</span> after setup.
        </p>
      )}
    </div>
  );
}
