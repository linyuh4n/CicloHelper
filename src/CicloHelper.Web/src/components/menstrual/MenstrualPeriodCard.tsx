import { type MenstrualPeriodResponse } from "../../infrastructure/api";
import { Button } from "../ui/Button";

export interface MenstrualPeriodCardProps {
  period: MenstrualPeriodResponse;
  onEdit: (period: MenstrualPeriodResponse) => void;
  onDelete: (id: string) => void;
}

export function MenstrualPeriodCard({ period, onEdit, onDelete }: MenstrualPeriodCardProps) {
  const formatDate = (dateStr: string) => {
    const date = new Date(dateStr + "T00:00:00");
    return date.toLocaleDateString("pt-BR", { day: "2-digit", month: "2-digit", year: "numeric" });
  };

  const formatDateTime = (dateStr: string) => {
    const date = new Date(dateStr);
    return date.toLocaleDateString("pt-BR", { day: "2-digit", month: "2-digit", year: "numeric", hour: "2-digit", minute: "2-digit" });
  };

  return (
    <div className="card p-4 hover:shadow-md transition-shadow">
      <div className="flex items-start justify-between gap-4">
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-3 mb-2">
            <div className={`w-10 h-10 rounded-xl flex items-center justify-center ${period.isOngoing ? "bg-amber-100 text-amber-700" : "bg-green-100 text-green-700"}`}>
              {period.isOngoing ? (
                <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              ) : (
                <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              )}
            </div>
            <div>
              <h3 className="font-semibold text-gray-900">
                {period.isOngoing ? "Em andamento" : "Finalizada"}
              </h3>
              <p className="text-sm text-gray-500">
                Início: {formatDate(period.startDate)}
                {period.endDate && ` • Fim: ${formatDate(period.endDate)}`}
              </p>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4 text-sm">
            <div className="p-3 bg-gray-50 rounded-lg">
              <p className="text-gray-500">Início</p>
              <p className="font-medium text-gray-900">{formatDate(period.startDate)}</p>
            </div>
            {period.endDate ? (
              <div className="p-3 bg-gray-50 rounded-lg">
                <p className="text-gray-500">Fim</p>
                <p className="font-medium text-gray-900">{formatDate(period.endDate)}</p>
              </div>
            ) : (
              <div className="p-3 bg-amber-50 rounded-lg border border-amber-200">
                <p className="text-amber-700">Em andamento</p>
                <p className="font-medium text-amber-800">Sem data final</p>
              </div>
            )}
            {period.durationDays !== null && period.durationDays !== undefined && (
              <div className="p-3 bg-gray-50 rounded-lg col-span-2">
                <p className="text-gray-500">Duração do sangramento</p>
                <p className="font-medium text-gray-900">{period.durationDays} dia{period.durationDays !== 1 ? "s" : ""}</p>
              </div>
            )}
          </div>
        </div>

        <div className="flex flex-col items-end gap-2 flex-shrink-0">
          <div className="flex gap-2">
            <Button variant="ghost" size="sm" onClick={() => onEdit(period)} aria-label="Editar registro">
              <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
              </svg>
            </Button>
            <Button variant="destructive" size="sm" onClick={() => onDelete(period.id)} aria-label="Excluir registro">
              <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
              </svg>
            </Button>
          </div>
          <p className="text-xs text-gray-400">Criado em {formatDateTime(period.createdAt)}</p>
        </div>
      </div>
    </div>
  );
}

export default MenstrualPeriodCard;
