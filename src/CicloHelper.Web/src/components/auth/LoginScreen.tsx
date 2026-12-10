import { useState, useCallback } from "react";
import { LoginForm } from "./LoginForm";
import { CodeVerificationForm } from "./CodeVerificationForm";
import { useNavigate } from "react-router-dom";

type LoginStep = "email" | "code";

export interface LoginScreenProps {
  onClose?: () => void;
  onSuccess?: () => void;
}

export function LoginScreen({ onClose, onSuccess }: LoginScreenProps) {
  const [step, setStep] = useState<LoginStep>("email");
  const [maskedEmail, setMaskedEmail] = useState("");
  const [resendCooldown, setResendCooldown] = useState(0);
  const [storedEmail, setStoredEmail] = useState(""); // Store the real email for verification
  const navigate = useNavigate();

  const handleCodeSent = useCallback((maskedEmail: string, cooldown: number) => {
    setMaskedEmail(maskedEmail);
    setResendCooldown(cooldown);
    setStep("code");
  }, []);

  const handleCodeVerified = useCallback(() => {
    navigate("/dashboard", { replace: true });
    onSuccess?.();
  }, [navigate, onSuccess]);

  const handleBackToEmail = useCallback(() => {
    setStep("email");
    setMaskedEmail("");
    setResendCooldown(0);
    setStoredEmail("");
  }, []);

  const handleResend = useCallback(() => {
    setStep("email");
    setTimeout(() => { setStep("code"); }, 100);
  }, []);

  const handleError = useCallback((error: string) => {
    console.error("Auth error:", error);
  }, []);

  return (
    <div className="max-w-md w-full space-y-8">
      <div className="text-center relative">
        {onClose && (<button onClick={onClose} className="absolute top-0 right-0 p-2 text-gray-400 hover:text-gray-600 transition-colors" aria-label="Fechar"><svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" /></svg></button>)}
        <div className="mx-auto w-14 h-14 rounded-2xl bg-primary flex items-center justify-center mb-6"><svg className="w-8 h-8 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" /></svg></div>
        <h1 className="text-3xl font-bold text-gray-900">{step === "email" ? "Entrar no CicloHelper" : "Verificar seu e-mail"}</h1>
        <p className="mt-2 text-gray-600">{step === "email" ? "Informe seu e-mail para receber um código de acesso" : "Digite o código de 6 dígitos enviado para seu e-mail"}</p>
      </div>

      <div className="bg-white py-8 px-6 shadow-sm rounded-2xl border border-gray-100 relative">
        {step === "email" ? (
          <LoginForm onCodeSent={(realEmail, masked, cooldown) => { setStoredEmail(realEmail); handleCodeSent(masked, cooldown); }} onError={handleError} />
        ) : (
          <CodeVerificationForm email={storedEmail} maskedEmail={maskedEmail} resendCooldownSeconds={resendCooldown} onVerified={handleCodeVerified} onBackToEmail={handleBackToEmail} onResend={handleResend} onError={handleError} />
        )}
      </div>

      <p className="text-center text-sm text-gray-500">Ao continuar, você concorda com nossos <a href="#" className="text-primary hover:underline">Termos de Uso</a> e <a href="#" className="text-primary hover:underline">Política de Privacidade</a>.</p>
    </div>
  );
}

export default LoginScreen;
