import { useState, useCallback, useEffect, useMemo } from "react";
import { AltchaWidget, type AltchaPayload, type AltchaChallengeData } from "./AltchaWidget";

export interface LoginFormProps {
  onCodeSent: (maskedEmail: string, resendCooldownSeconds: number) => void;
  onError: (error: string) => void;
}

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || "http://localhost:8081";

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export function LoginForm({ onCodeSent, onError }: LoginFormProps) {
  const [email, setEmail] = useState("");
  const [emailError, setEmailError] = useState<string | null>(null);
  const [challenge, setChallenge] = useState<AltchaChallengeData | null>(null);
  const [isLoadingChallenge, setIsLoadingChallenge] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [resendCooldown, setResendCooldown] = useState(0);
  const [canResend, setCanResend] = useState(false);
  const [altchaError, setAltchaError] = useState<string | null>(null);
  const [useCaptcha, setUseCaptcha] = useState(true);
  const [isLoadingConfig, setIsLoadingConfig] = useState(true);

  // Pure validation function (no side effects)
  const checkEmailValid = useCallback((value: string): boolean => {
    const trimmed = value.trim();
    if (!trimmed) return false;
    return EMAIL_REGEX.test(trimmed);
  }, []);

  // Validation with side effects (for onBlur/onChange)
  const validateEmail = useCallback((value: string): boolean => {
    const trimmed = value.trim();
    if (!trimmed) {
      setEmailError("Informe seu endereço de e-mail.");
      return false;
    }
    if (!EMAIL_REGEX.test(trimmed)) {
      setEmailError("Formato de e-mail inválido.");
      return false;
    }
    setEmailError(null);
    return true;
  }, []);

  useEffect(() => {
    if (resendCooldown > 0) {
      const timer = setInterval(() => {
        setResendCooldown(prev => {
          if (prev <= 1) {
            setCanResend(true);
            return 0;
          }
          return prev - 1;
        });
      }, 1000);
      return () => clearInterval(timer);
    }
  }, [resendCooldown]);

  // Load captcha config on mount
  useEffect(() => {
    const loadConfig = async () => {
      try {
        const response = await fetch(`${API_BASE_URL}/api/v1/auth/captcha-config`, {
          method: "GET",
          credentials: "include",
          headers: { "Accept": "application/json" },
        });

        if (response.ok) {
          const data = await response.json();
          setUseCaptcha(data.useCaptcha ?? true);
        }
      } catch {
        setUseCaptcha(true);
      } finally {
        setIsLoadingConfig(false);
      }
    };

    loadConfig();
  }, []);

  const fetchChallenge = useCallback(async () => {
    if (isLoadingChallenge || !useCaptcha || isLoadingConfig) return;

    setIsLoadingChallenge(true);
    setAltchaError(null);

    try {
      const response = await fetch(`${API_BASE_URL}/api/v1/auth/altcha/challenge`, {
        method: "GET",
        credentials: "include",
        headers: { "Accept": "application/json" },
      });

      if (!response.ok) {
        if (response.status === 429) {
          throw new Error("Muitas solicitações. Aguarde um momento e tente novamente.");
        }
        throw new Error("Falha ao carregar a verificação de segurança.");
      }

      const data = await response.json();

      const widgetChallenge: AltchaChallengeData = {
        algorithm: data.algorithm,
        challenge: data.challenge,
        salt: data.salt,
        signature: data.signature,
        maxnumber: data.maxNumber,
        expires: data.expiresAt,
      };

      setChallenge(widgetChallenge);
    } catch (err) {
      const message = err instanceof Error ? err.message : "Erro ao carregar verificação.";
      setAltchaError(message);
      onError(message);
    } finally {
      setIsLoadingChallenge(false);
    }
  }, [isLoadingChallenge, useCaptcha, onError]);

  // Fetch challenge only when email is valid AND captcha is enabled
  useEffect(() => {
    // Don't fetch challenge while config is loading or captcha is disabled
    if (isLoadingConfig || !useCaptcha) {
      setChallenge(null);
      return;
    }

    const isValid = checkEmailValid(email);
    if (isValid) {
      fetchChallenge();
    } else {
      setChallenge(null);
    }
  }, [email, useCaptcha, isLoadingConfig, fetchChallenge, checkEmailValid]);

  const handleAltchaVerified = useCallback((payload: AltchaPayload) => {
    setAltchaError(null);
    (window as any).__altchaPayload = payload;
  }, []);

  const handleAltchaError = useCallback((error: string) => {
    setAltchaError(error);
    setChallenge(null);
  }, []);

  const handleAltchaExpired = useCallback(() => {
    setAltchaError("A verificação expirou. Uma nova será carregada.");
    setChallenge(null);
  }, []);

  const handleSubmit = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();

    if (!validateEmail(email)) return;
    if (useCaptcha && isLoadingConfig) {
      setAltchaError("Configuração de segurança carregando. Aguarde um momento.");
      return;
    }
    if (useCaptcha && !challenge) {
      setAltchaError("Verificação de segurança não carregada. Tente novamente.");
      return;
    }

    const payload = (window as any).__altchaPayload;
    if (useCaptcha && !payload) {
      setAltchaError("Complete a verificação de segurança antes de continuar.");
      return;
    }

    setIsSubmitting(true);
    setSubmitError(null);
    setAltchaError(null);

    try {
      const requestBody: Record<string, any> = { email: email.trim().toLowerCase() };
      if (useCaptcha) {
        requestBody.altcha = payload;
      }

      const response = await fetch(`${API_BASE_URL}/api/v1/auth/email/request-code`, {
        method: "POST",
        credentials: "include",
        headers: { "Content-Type": "application/json", "Accept": "application/json" },
        body: JSON.stringify(requestBody),
      });

      const data = await response.json();

      if (!response.ok) {
        const detail = data.detail || "Erro ao enviar código.";

        if (response.status === 400 && data.detail?.includes("ALTCHA")) {
          setAltchaError("Verificação de segurança inválida ou expirada. Tente novamente.");
          setChallenge(null);
          delete (window as any).__altchaPayload;
        } else if (response.status === 429) {
          onError(detail);
        } else {
          setSubmitError(detail);
        }
        return;
      }

      delete (window as any).__altchaPayload;
      setResendCooldown(data.resendCooldownSeconds);
      setCanResend(false);
      onCodeSent(data.maskedEmail, data.resendCooldownSeconds);
    } catch (err) {
      const message = err instanceof Error ? err.message : "Erro de conexão. Verifique sua internet e tente novamente.";
      setSubmitError(message);
      onError(message);
    } finally {
      setIsSubmitting(false);
    }
  }, [email, challenge, validateEmail, onCodeSent, onError, useCaptcha]);

  const handleResend = useCallback(async () => {
    if (!canResend || isSubmitting) return;
    setChallenge(null);
    setCanResend(false);
    delete (window as any).__altchaPayload;
  }, [canResend, isSubmitting]);

  const handleEmailChange = useCallback((e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setEmail(value);
    if (emailError) { validateEmail(value); }
    if (submitError) setSubmitError(null);
  }, [emailError, validateEmail, submitError]);

  // Memoize form validity to avoid calling validateEmail during render
  const isFormValid = useMemo(() => 
    email.trim() && checkEmailValid(email) && (!useCaptcha || challenge) && !isSubmitting && !isLoadingChallenge && !isLoadingConfig,
    [email, challenge, useCaptcha, isSubmitting, isLoadingChallenge, isLoadingConfig, checkEmailValid]
  );

  return (
    <form onSubmit={handleSubmit} className="space-y-6" noValidate>
      <div className="space-y-2">
        <label htmlFor="email" className="label">Endereço de e-mail</label>
        <div className="relative">
          <svg className="absolute left-3 top-1/2 -translate-y-1/2 w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
          </svg>
          <input type="email" id="email" name="email" autoComplete="email" value={email} onChange={handleEmailChange} onBlur={() => validateEmail(email)} placeholder="seu@email.com" className={`input pl-10 ${emailError ? "border-error focus:ring-error" : ""}`} disabled={isSubmitting || isLoadingChallenge} aria-invalid={emailError ? "true" : "false"} aria-describedby={emailError ? "email-error" : undefined} />
        </div>
        {emailError && <p id="email-error" className="text-sm text-error" role="alert">{emailError}</p>}
      </div>

      {useCaptcha && !isLoadingConfig && (
        <div className="space-y-2">
          <div className="flex items-center gap-2 text-sm text-gray-600">
            <svg className="w-4 h-4 text-gray-400 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
            </svg>
            <span>Verificação de segurança</span>
          </div>
          {altchaError && <div className="p-3 bg-error/10 border border-error/20 rounded-lg text-sm text-error" role="alert">{altchaError}</div>}
          <AltchaWidget challenge={challenge} onVerified={handleAltchaVerified} onError={handleAltchaError} onExpired={handleAltchaExpired} disabled={isSubmitting || isLoadingChallenge} />
        </div>
      )}

      {submitError && <div className="p-3 bg-error/10 border border-error/20 rounded-lg text-sm text-error" role="alert">{submitError}</div>}

      <button type="submit" className="btn-primary w-full py-3 text-base disabled:opacity-50 disabled:cursor-not-allowed" disabled={!isFormValid || isSubmitting} aria-busy={isSubmitting}>
        {isSubmitting ? (<><svg className="animate-spin -ml-1 mr-2 h-5 w-5 text-white" fill="none" viewBox="0 0 24 24"><circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" /><path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z" /></svg>Enviando...</>) : ("Enviar código")}
      </button>

      {resendCooldown > 0 && <p className="text-center text-sm text-gray-500">Novo código disponível em <span className="font-mono font-medium">{resendCooldown}s</span></p>}
      {canResend && !isSubmitting && <button type="button" onClick={handleResend} className="btn-ghost w-full text-sm" disabled={isLoadingChallenge}>Reenviar código</button>}
      <p className="text-center text-xs text-gray-400">O código será enviado para seu e-mail e expira em 10 minutos. Nunca compartilhe este código com ninguém.</p>
    </form>
  );
}

export default LoginForm;

