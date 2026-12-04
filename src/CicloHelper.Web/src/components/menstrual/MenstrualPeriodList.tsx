import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { api, type GetMenstrualPeriodsResponse, type MenstrualPeriodResponse } from "../../infrastructure/api";
import { MenstrualPeriodCard } from "./MenstrualPeriodCard";
import { MenstrualPeriodForm } from "./MenstrualPeriodForm";
import { Button } from "../ui/Button";

export function MenstrualPeriodList() {
  const queryClient = useQueryClient();
  const [editingPeriod, setEditingPeriod] = useState<MenstrualPeriodResponse | null>(null);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const { data, isLoading, error: queryError, refetch } = useQuery<GetMenstrualPeriodsResponse>({
    queryKey: ["menstrualPeriods"],
    queryFn: () => api.getMenstrualPeriods(),
  });

  const deleteMutation = useMutation({
    mutationFn: (id: string) => api.deleteMenstrualPeriod(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["menstrualPeriods"] });
      setError(null);
    },
    onError: (err: Error) => {
      setError(err.message || "Erro ao excluir registro.");
    },
  });

  const handleEdit = (period: MenstrualPeriodResponse) => {
    setEditingPeriod(period);
    setShowCreateForm(false);
  };

  const handleDelete = (id: string) => {
    if (window.confirm("Tem certeza que deseja excluir este registro? Esta ação não pode ser desfeita.")) {
      deleteMutation.mutate(id);
    }
  };

  const handleCreateSuccess = () => {
    setShowCreateForm(false);
    queryClient.invalidateQueries({ queryKey: ["menstrualPeriods"] });
    setError(null);
  };

  const handleEditSuccess = () => {
    setEditingPeriod(null);
    queryClient.invalidateQueries({ queryKey: ["menstrualPeriods"] });
    setError(null);
  };

  const handleCancel = () => {
    setEditingPeriod(null);
    setShowCreateForm(false);
  };

  if (isLoading) {
    return (
      <div className="space-y-4" role="status" aria-label="Carregando registros">
        {[1, 2, 3].map((i) => (
          <div key={i} className="card p-4 animate-pulse">
            <div className="h-4 bg-gray-200 rounded w-1/4 mb-4"></div>
            <div className="grid grid-cols-2 gap-4">
              <div className="h-8 bg-gray-200 rounded"></div>
              <div className="h-8 bg-gray-200 rounded"></div>
            </div>
          </div>
        ))}
      </div>
    );
  }

  if (queryError) {
    return (
      <div className="card p-8 text-center">
        <div className="w-16 h-16 rounded-full bg-error/10 flex items-center justify-center mx-auto mb-4">
          <svg className="w-8 h-8 text-error" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
          </svg>
        </div>
        <h3 className="text-lg font-semibold text-gray-900 mb-2">Erro ao carregar registros</h3>
        <p className="text-gray-600 mb-4">{(queryError as Error).message || "Não foi possível carregar seus registros menstruais."}</p>
        <Button variant="primary" onClick={() => refetch()}>Tentar novamente</Button>
      </div>
    );
  }

  const periods = data?.periods || [];

  return (
    <div className="space-y-4">
      {error && (
        <div className="p-3 bg-error/10 border border-error/20 rounded-lg text-sm text-error" role="alert">
          {error}
        </div>
      )}

      {!showCreateForm && !editingPeriod && (
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-xl font-semibold text-gray-900">Histórico Menstrual</h2>
          <Button variant="primary" onClick={() => setShowCreateForm(true)}>
            <svg className="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
            </svg>
            Nova menstruação
          </Button>
        </div>
      )}

      {showCreateForm && (
        <div className="card p-6 mb-4">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Nova menstruação</h3>
          <MenstrualPeriodForm
            onSuccess={handleCreateSuccess}
            onCancel={handleCancel}
            onError={setError}
          />
        </div>
      )}

      {editingPeriod && (
        <div className="card p-6 mb-4">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Editar registro</h3>
          <MenstrualPeriodForm
            initialData={editingPeriod}
            onSuccess={handleEditSuccess}
            onCancel={handleCancel}
            onError={setError}
          />
        </div>
      )}

      {periods.length === 0 && !showCreateForm && !editingPeriod ? (
        <div className="card p-12 text-center">
          <div className="w-16 h-16 rounded-full bg-gray-100 flex items-center justify-center mx-auto mb-4">
            <svg className="w-8 h-8 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden="true">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
            </svg>
          </div>
          <h3 className="text-lg font-semibold text-gray-900 mb-2">Nenhum registro ainda</h3>
          <p className="text-gray-600 mb-6">Comece registrando sua primeira menstruação.</p>
          <Button variant="primary" onClick={() => setShowCreateForm(true)}>
            Registrar primeira menstruação
          </Button>
        </div>
      ) : (
        <div className="space-y-4">
          {periods.map((period: MenstrualPeriodResponse) => (
            <MenstrualPeriodCard
              key={period.id}
              period={period}
              onEdit={handleEdit}
              onDelete={handleDelete}
            />
          ))}
        </div>
      )}
    </div>
  );
}

export default MenstrualPeriodList;
