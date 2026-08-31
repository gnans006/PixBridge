import { useRef, useState } from 'react';
import { Upload, X, Loader2, ImageIcon } from 'lucide-react';
import { applicationSettingsApi } from '../../api/applicationSettings';

interface LogoUploaderProps {
  /** Current logo preview URL — pass null when no logo exists yet. */
  currentPreviewUrl?: string | null;
  /** Called after a successful upload with the new server path. */
  onUploaded?: (logoPath: string) => void;
  /** Label shown above the uploader. Defaults to "Studio Logo". */
  label?: string;
  /** Helper text shown below the drop zone. */
  hint?: string;
}

/**
 * Self-contained logo upload component.
 * - Accepts PNG, JPEG, WEBP (validated server-side with magic bytes)
 * - Shows a live preview of the uploaded logo
 * - 2 MB client-side size guard matching the server limit
 * - Drag-and-drop + click to browse
 */
export function LogoUploader({
  currentPreviewUrl,
  onUploaded,
  label = 'Studio Logo',
  hint = 'PNG with transparency recommended · Max 2 MB',
}: LogoUploaderProps) {
  const inputRef = useRef<HTMLInputElement>(null);
  const [previewUrl, setPreviewUrl] = useState<string | null>(currentPreviewUrl ?? null);
  const [isDragging, setIsDragging] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const upload = async (file: File) => {
    if (file.size > 2 * 1024 * 1024) {
      setError('File exceeds 2 MB limit.');
      return;
    }
    const allowed = ['image/png', 'image/jpeg', 'image/webp'];
    if (!allowed.includes(file.type)) {
      setError('Only PNG, JPEG, and WEBP images are accepted.');
      return;
    }

    setError(null);
    setIsUploading(true);

    // Show a local object-URL preview immediately so the user sees feedback
    const localUrl = URL.createObjectURL(file);
    setPreviewUrl(localUrl);

    try {
      const result = await applicationSettingsApi.uploadLogo(file);
      // Replace local object-URL with the stable server preview URL
      URL.revokeObjectURL(localUrl);
      setPreviewUrl(`${result.previewUrl}?t=${Date.now()}`);
      onUploaded?.(result.logoPath);
    } catch {
      URL.revokeObjectURL(localUrl);
      setPreviewUrl(currentPreviewUrl ?? null);
      setError('Upload failed. Please try again.');
    } finally {
      setIsUploading(false);
    }
  };

  const handleFile = (file: File | undefined) => {
    if (file) upload(file);
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    handleFile(e.dataTransfer.files[0]);
  };

  return (
    <div className="space-y-2">
      <label className="block text-xs font-semibold uppercase tracking-wider text-slate-400">
        {label}
      </label>

      <div
        onDragOver={(e) => { e.preventDefault(); setIsDragging(true); }}
        onDragLeave={() => setIsDragging(false)}
        onDrop={handleDrop}
        onClick={() => !isUploading && inputRef.current?.click()}
        className={`relative flex cursor-pointer flex-col items-center justify-center gap-3 rounded-xl border-2 border-dashed p-6 transition-colors
          ${isDragging ? 'border-amber-500 bg-amber-500/10' : 'border-slate-700 bg-slate-800/50 hover:border-slate-500'}`}
      >
        <input
          ref={inputRef}
          type="file"
          accept="image/png,image/jpeg,image/webp"
          className="hidden"
          onChange={(e) => handleFile(e.target.files?.[0])}
        />

        {isUploading ? (
          <Loader2 className="h-7 w-7 animate-spin text-amber-400" />
        ) : previewUrl ? (
          <div className="flex flex-col items-center gap-2">
            <img
              src={previewUrl}
              alt="Studio logo preview"
              className="h-20 max-w-[200px] rounded-lg object-contain"
              onError={() => setPreviewUrl(null)}
            />
            <span className="text-xs text-slate-400">Click or drag to replace</span>
          </div>
        ) : (
          <>
            <ImageIcon className="h-8 w-8 text-slate-600" />
            <div className="text-center">
              <p className="text-sm font-medium text-slate-300">
                <Upload className="mb-0.5 mr-1 inline h-3.5 w-3.5" />
                Drag & drop or click to upload
              </p>
            </div>
          </>
        )}
      </div>

      {error && (
        <p className="flex items-center gap-1.5 text-xs text-red-400">
          <X className="h-3.5 w-3.5" /> {error}
        </p>
      )}
      <p className="text-xs text-slate-500">{hint}</p>
    </div>
  );
}
