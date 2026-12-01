
import { useEffect, useRef, useState, useCallback } from "react";

export interface AltchaChallengeData {
  algorithm: string;
  challenge: string;
  salt: string;
  signature: string;
  maxnumber: number;
  expires: number;
}

export interface AltchaPayload {
  challenge: {
    algorithm: string;
    challenge: string;
    salt: string;
    signature: string;
    maxnumber: number;
    expires: number;
  };
  solution: {
    counter: number;
    derivedKey: string;
    time: number;
  };
}

declare module "react" {
  namespace JSX {
    interface IntrinsicElements {
      "altcha-widget": React.DetailedHTMLProps<React.HTMLAttributes<HTMLElement>, HTMLElement> & {
        challengeurl?: string;
        challenge?: string;
        disabled?: boolean;
      };
    }
  }
}

export interface AltchaWidgetProps {
  challenge: AltchaChallengeData | null;
  onVerified: (payload: AltchaPayload) => void;
  onError: (error: string) => void;
  onExpired: () => void;
  disabled?: boolean;
}

export function AltchaWidget({
  challenge,
  onVerified,
  onError,
  onExpired,
  disabled = false,
}: AltchaWidgetProps) {
  const widgetRef = useRef<HTMLDivElement>(null);
  const [isReady, setIsReady] = useState(false);
  const [isSolving, setIsSolving] = useState(false);
  const challengeRef = useRef<AltchaChallengeData | null>(challenge);
  const handlersRef = useRef({ onVerified, onError, onExpired });

  useEffect(() => {
    challengeRef.current = challenge;
  }, [challenge]);

  useEffect(() => {
    handlersRef.current = { onVerified, onError, onExpired };
  }, [onVerified, onError, onExpired]);

  useEffect(() => {
    if (typeof window !== "undefined" && !window.customElements.get("altcha-widget")) {
      const script = document.createElement("script");
      script.src = "/altcha.min.js";
      script.integrity = "sha384-G+yXXWlBrHJQX8jc+GVqB+j7hC35lDVNqrLHVfN9U0IlAK8IqKgmHf5T/1+5OJo4";
      script.crossOrigin = "anonymous";
      script.async = true;
      script.onload = () => { setIsReady(true); };
      script.onerror = () => { handlersRef.current.onError("Falha ao carregar o widget de verificação. Tente recarregar a página."); };
      document.head.appendChild(script);
      return () => { if (script.parentNode) { script.parentNode.removeChild(script); } };
    } else { setIsReady(true); }
  }, []);

  const handleVerified = useCallback((event: CustomEvent<AltchaPayload>) => {
    const payload = event.detail as AltchaPayload;
    if (payload && payload.solution && payload.challenge) {
      setIsSolving(false);
      handlersRef.current.onVerified(payload);
    } else { handlersRef.current.onError("Resposta inválida do widget de verificação."); }
  }, []);

  const handleError = useCallback((_event: CustomEvent) => {
    setIsSolving(false);
    const detail = _event.detail;
    if (detail?.expired) { handlersRef.current.onExpired(); }
    else { handlersRef.current.onError(detail?.message || "Erro na verificação. Tente novamente."); }
  }, []);

  const handleChallenge = useCallback((_event: CustomEvent) => { setIsSolving(true); }, []);

  useEffect(() => {
    if (!isReady || !widgetRef.current || !challengeRef.current) return;
    const widget = widgetRef.current.querySelector("altcha-widget") as HTMLElement & { setChallenge: (challenge: AltchaChallengeData) => void; reset: () => void; };
    if (!widget) return;
    widget.setChallenge(challengeRef.current);
    widget.addEventListener("verified", handleVerified as EventListener);
    widget.addEventListener("error", handleError as EventListener);
    widget.addEventListener("challenge", handleChallenge as EventListener);
    return () => { widget.removeEventListener("verified", handleVerified as EventListener); widget.removeEventListener("error", handleError as EventListener); widget.removeEventListener("challenge", handleChallenge as EventListener); };
  }, [isReady, challenge, handleVerified, handleError, handleChallenge]);

  useEffect(() => {
    if (!isReady || !widgetRef.current) return;
    const widget = widgetRef.current.querySelector("altcha-widget") as HTMLElement & { disabled: boolean; };
    if (widget) { widget.disabled = disabled; }
  }, [isReady, disabled]);

  if (!challenge) {
    return (
      <div className="altcha-widget-container" role="status" aria-live="polite">
        <div className="flex items-center justify-center py-8 text-gray-500">
          <div className="animate-spin rounded-full h-6 w-6 border-2 border-primary border-t-transparent"></div>
          <span className="ml-3">Carregando verificação...</span>
        </div>
      </div>
    );
  }

  return (
    <div ref={widgetRef} className="altcha-widget-container" role="region" aria-label="Verificação de segurança" aria-live="polite">
      <altcha-widget challengeurl="" challenge={JSON.stringify(challenge)} disabled={disabled || isSolving} aria-label="Complete a verificação de segurança para continuar"></altcha-widget>
      {isSolving && (
        <div className="mt-3 flex items-center justify-center text-sm text-gray-500" role="status" aria-live="polite">
          <div className="animate-spin rounded-full h-4 w-4 border-2 border-primary border-t-transparent mr-2"></div>
          <span>Processando verificação...</span>
        </div>
      )}
      <p className="mt-3 text-xs text-gray-400 text-center">Esta verificação protege contra solicitações automatizadas.</p>
    </div>
  );
}

export default AltchaWidget;
