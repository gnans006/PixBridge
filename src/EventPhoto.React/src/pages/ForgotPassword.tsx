import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, Camera, MailCheck } from 'lucide-react';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link } from 'react-router-dom';
import { z } from 'zod';
import { authApi } from '../api/auth';
import { Button } from '../components/UI/Button';
import { Input } from '../components/UI/Input';

const schema = z.object({
  email: z
    .string()
    .min(1, 'Email is required')
    .email('Enter a valid email address')
    .transform(v => v.trim()),
});

type FormData = z.infer<typeof schema>;

export default function ForgotPassword() {
  const [isLoading, setIsLoading] = useState(false);
  const [submitted, setSubmitted] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormData>({ resolver: zodResolver(schema) });

  const onSubmit = async (data: FormData) => {
    setIsLoading(true);
    try {
      // Backend always returns success:true regardless of whether the account exists —
      // this is intentional (prevents user enumeration). Never branch on the response here.
      await authApi.forgotPassword(data);
    } finally {
      setIsLoading(false);
      setSubmitted(true);
    }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-br from-gray-900 to-primary-900 p-4">
      <div className="w-full max-w-md">
        <div className="mb-8 text-center">
          <div className="mb-4 inline-flex h-16 w-16 items-center justify-center rounded-2xl bg-primary-600">
            <Camera className="h-8 w-8 text-white" />
          </div>
          <h1 className="text-3xl font-bold text-white">PixBridge</h1>
          <p className="mt-1 text-gray-400">Event Photo Sharing Platform</p>
        </div>

        <div className="rounded-2xl bg-white p-8 shadow-xl">
          {submitted ? (
            <div className="text-center">
              <div className="mb-4 inline-flex h-14 w-14 items-center justify-center rounded-full bg-green-100">
                <MailCheck className="h-7 w-7 text-green-600" />
              </div>
              <h2 className="mb-2 text-xl font-semibold text-gray-900">Check your email</h2>
              <p className="text-sm text-gray-600">
                If an account exists for that email, reset instructions have been sent.
              </p>
              <Link
                to="/login"
                className="mt-6 inline-flex items-center gap-1.5 text-sm font-medium text-primary-600 hover:text-primary-700"
              >
                <ArrowLeft className="h-4 w-4" />
                Back to login
              </Link>
            </div>
          ) : (
            <>
              <h2 className="mb-1 text-xl font-semibold text-gray-900">Forgot password?</h2>
              <p className="mb-6 text-sm text-gray-500">
                Enter your email and we&rsquo;ll send you a link to reset your password.
              </p>

              <form onSubmit={handleSubmit(onSubmit)} noValidate className="space-y-4">
                <Input
                  label="Email Address"
                  type="email"
                  autoFocus
                  autoComplete="email"
                  {...register('email')}
                  error={errors.email?.message}
                />

                <Button type="submit" className="w-full" isLoading={isLoading}>
                  Send Reset Link
                </Button>
              </form>

              <Link
                to="/login"
                className="mt-6 inline-flex items-center gap-1.5 text-sm font-medium text-gray-500 hover:text-gray-700"
              >
                <ArrowLeft className="h-4 w-4" />
                Back to login
              </Link>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
