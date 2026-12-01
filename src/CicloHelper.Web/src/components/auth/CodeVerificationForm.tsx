
import { useState, useCallback, useEffect, useRef } from "react";
import { api } from "../../infrastructure/api";

export interface CodeVerificationFormProps {
  email: string;
  maskedEmail: string;
  resendCooldownSeconds: number;
  onVerified: () => void;
  onBackToEmail: () => void;
  onResend: () => void;
  onError: (error: string) => void;
}

export function CodeVerificationForm({
  email,
  maskedEmail,
  resendCooldownSeconds,
  onVerified,
  onBackToEmail,
  onResend,
  onError,
}: CodeVerificationFormProps) {
  const [code, setCode] = useState("");
  const [codeError, setCodeError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [resendCooldown, setResendCooldown] = useState(resendCooldownSeconds);
  const [canResend, setCanResend] = useState(false);
  const inputRefs = useRef<Array<HTMLInputElement | null>>([]);

  useEffect(() => {
    if (resendCooldown > 0) {
      const timer = setInterval(() => {
        setResendCooldown((prev) => {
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

  useEffect(() => {
    if (inputRefs.current[0]) {
      inputRefs.current[0]?.focus();
    }
  }, []);

  const handleCodeChange = useCallback((index: number, value: string) => {
    if (!/^\d*$/.test(value)) return;
    const newCode = code.split("");
    newCode[index] = value;
    const joined = newCode.join("");
    setCode(joined);
    setCodeError(null);
    if (submitError) setSubmitError(null);
    if (value && index < 5) {
      inputRefs.current[index + 1]?.focus();
    }
    if (joined.length === 6) {
      inputRefs.current[5]?.blur();
      handleSubmit();
    }
  }, [code, submitError]);

  const handleKeyDown = useCallback(
    (index: number, e: React.KeyboardEvent) => {
      if (e.key === "Backspace" && !code[index] && index > 0) {
        inputRefs.current[index - 1]?.focus();
      }
      if (e.key === "ArrowLeft" && index > 0) {
        inputRefs.current[index - 1]?.focus();
      }
      if (e.key === "ArrowRight" && index < 5) {
        inputRefs.current[index + 1]?.focus();
      }
    },
    [code]
  );

  const handlePaste = useCallback(
    (e: React.ClipboardEvent) => {
      e.preventDefault();
      const pasted = e.clipboardData.getData("text").replace(/\D/g, "").slice(0, 6);
      if (pasted.length === 6) {
        setCode(pasted);
        setCodeError(null);
        if (submitError) setSubmitError(null);
        handleSubmit();
      }
    },
    [submitError]
  );

  const handleSubmit = useCallback(async () => {
    if (code.length !== 6) {
      setCodeError("Informe o código de 6 dígitos.");
      return;
    }
    if (isSubmitting) return;
    setIsSubmitting(true);
    setSubmitError(null);
    setCodeError(null);
    try {
      await api.post("/api/v1/auth/email/verify-code", { email, code });
      onVerified();
    } catch (err) {
      const error = err as { status?: number; detail?: string; message?: string };
      const detail = error.detail || error.message || "Código inválido.";
      if (error.status === 401) {
        if (
          detail.includes("MAX_ATTEMPTS") ||
          detail.includes("muitas tentativas")
        ) {
          setCodeError("Muitas tentativas incorretas. Solicite um novo código.");
        } else if (
          detail.includes("NOT_FOUND") ||
          detail.includes("expirado")
        ) {
          setCodeError("Código expirado ou inválido. Solicite um novo código.");
        } else {
          setCodeError("Código incorreto. Tente novamente.");
        }
      } else if (error.status === 429) {
        onError(detail);
      } else if (error.status === 403) {
        setSubmitError("Acesso não permitido.");
      } else {
        setSubmitError(detail);
      }
    } finally {
      setIsSubmitting(false);
    }
  }, [code, email, isSubmitting, onVerified, onError]);

  const handleResend = useCallback(() => {
    if (canResend && !isSubmitting) {
      onResend();
    }
  }, [canResend, isSubmitting, onResend]);

  const handleBack = useCallback(() => {
    if (!isSubmitting) {
      onBackToEmail();
    }
  }, [isSubmitting, onBackToEmail]);

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-center gap-2 p-4 bg-gray-50 rounded-xl">
        <svg
          className="w-5 h-5 text-gray-400"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
          aria-hidden="true"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth={2}
            d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
          />
        </svg>
        <p className="text-sm text-gray-600">
          Enviamos um código de 6 dígitos para{" "}
          <strong className="text-gray-900">{maskedEmail}</strong>
        </p>
      </div>

      <div className="space-y-2">
        <label className="label" id="code-label">
          Código de verificação
        </label>
        <div className="flex items-center justify-center gap-2" role="group" aria-labelledby="code-label">
          {[0, 1, 2, 3, 4, 5].map((index) => (
            <input
              key={index}
              ref={(el) => {
                inputRefs.current[index] = el;
              }}
              type="text"
              inputMode="numeric"
              pattern="[0-9]*"
              maxLength={1}
              value={code[index] || ""}
              onChange={(e) => handleCodeChange(index, e.target.value)}
              onKeyDown={(e) => handleKeyDown(index, e)}
              onPaste={handlePaste}
              onFocus={(e) => e.target.select()}
              disabled={isSubmitting}
              className={`w-12 h-12 text-center text-2xl font-medium border-2 rounded-xl transition-colors ${codeError ? "border-error focus:border-error focus:ring-error/20" : "border-gray-300 focus:border-primary focus:ring-primary/20 bg-white"} disabled:bg-gray-50 disabled:text-gray-400`}
              aria-invalid={codeError ? "true" : "false"}
              aria-describedby={codeError ? "code-error" : undefined}
              autoComplete="one-time-code"
            />
          ))}
        </div>
        {codeError && (
          <p id="code-error" className="text-center text-sm text-error" role="alert">
            {codeError}
          </p>
        )}
      </div>

      {submitError && (
        <div className="p-3 bg-error/10 border border-error/20 rounded-lg text-sm text-error text-center" role="alert">
          {submitError}
        </div>
      )}

      <button
        type="button"
        onClick={handleSubmit}
        className="btn-primary w-full py-3 text-base disabled:opacity-50 disabled:cursor-not-allowed"
        disabled={code.length !== 6 || isSubmitting}
        aria-busy={isSubmitting}
      >
        {isSubmitting ? (
          <>
            <svg
              className="animate-spin -ml-1 mr-2 h-5 w-5 text-white"
              fill="none"
              viewBox="0 0 24 24"
            >
              <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
              <path
                className="opacity-75"
                fill="currentColor"
                d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
              />
            </svg>
            Verificando...
          </>
        ) : (
          "Confirmar código"
        )}
      </button>

      <div className="space-y-3">
        {resendCooldown > 0 && (
          <p className="text-center text-sm text-gray-500">
            Reenviar código em <span className="font-mono font-medium">{resendCooldown}s</span>
          </p>
        )}
        {canResend && !isSubmitting && (
          <button
            type="button"
            onClick={handleResend}
            className="btn-secondary w-full text-sm"
            disabled={isSubmitting}
          >
            Reenviar código
          </button>
        )}
        <button
          type="button"
          onClick={handleBack}
          className="btn-ghost w-full text-sm"
          disabled={isSubmitting}
        >
          Alterar e-mail
        </button>
      </div>

      <p className="text-center text-xs text-gray-400">
        O código expira em 10 minutos. Não compartilhe com ninguém.
      </p>
    </div>
  );
}

export default CodeVerificationForm;
