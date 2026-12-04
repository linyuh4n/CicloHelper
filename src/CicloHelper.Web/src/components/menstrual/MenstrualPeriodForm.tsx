import { useEffect, useCallback } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { api, type CreateMenstrualPeriodRequest, type UpdateMenstrualPeriodRequest, type MenstrualPeriodResponse } from "../../infrastructure/api";
import { Button } from "../ui/Button";

const dateSchema = z.string().regex(/^\d{4}-\d{2}-\d{2}$/, "Data deve estar no formato YYYY-MM-DD");

const createSchema = z.object({
  startDate: dateSchema,
  endDate: dateSchema.optional(),
}).refine(
  (data) => !data.endDate || data.endDate >= data.startDate,
  { message: "Data final não pode ser anterior à data inicial", path: ["endDate"] }
);

const updateSchema = z.object({
  startDate: dateSchema,
  endDate: dateSchema.optional(),
}).refine(
  (data) => !data.endDate || data.endDate >= data.startDate,
  { message: "Data final não pode ser anterior à data inicial", path: ["endDate"] }
);

type CreateFormData = z.infer<typeof createSchema>;
type UpdateFormData = z.infer<typeof updateSchema>;

export interface MenstrualPeriodFormProps {
  initialData?: MenstrualPeriodResponse | null;
  onSuccess: () => void;
  onCancel: () => void;
  onError: (error: string) => void;
}

export function MenstrualPeriodForm({ initialData, onSuccess, onCancel, onError }: MenstrualPeriodFormProps) {
  const isEditing = !!initialData;
  const schema = isEditing ? updateSchema : createSchema;

  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<CreateFormData | UpdateFormData>({
    resolver: zodResolver(schema),
    mode: "onBlur",
    defaultValues: {
      startDate: initialData?.startDate || new Date().toISOString().split("T")[0],
      endDate: initialData?.endDate || undefined,
    },
  });

  const startDate = watch("startDate");
  const endDate = watch("endDate");

  const handleFormSubmit = useCallback(async (data: CreateFormData | UpdateFormData) => {
    try {
      const request: CreateMenstrualPeriodRequest | UpdateMenstrualPeriodRequest = {
        startDate: data.startDate,
        endDate: data.endDate,
      };

      if (isEditing && initialData) {
        await api.updateMenstrualPeriod(initialData.id, request);
      } else {
        await api.createMenstrualPeriod(request);
      }

      onSuccess();
    } catch (err) {
      const error = err as { status?: number; detail?: string; message?: string };
      const message = error.detail || error.message || "Erro ao salvar registro.";
      onError(message);
    }
  }, [isEditing, initialData, onSuccess, onError]);

  const handleCancel = useCallback(() => {
    reset();
    onCancel();
  }, [reset, onCancel]);

  useEffect(() => {
    if (initialData) {
      reset({
        startDate: initialData.startDate,
        endDate: initialData.endDate || undefined,
      });
    }
  }, [initialData, reset]);

  const today = new Date().toISOString().split("T")[0];

  return (
    <form onSubmit={handleSubmit(handleFormSubmit)} className="space-y-6" noValidate>
      <div className="space-y-2">
        <label htmlFor="startDate" className="label">Data de início <span className="text-error">*</span></label>
        <input
          type="date"
          id="startDate"
          max={today}
          {...register("startDate")}
          className={`input ${errors.startDate ? "border-error focus:ring-error" : ""}`}
          aria-invalid={errors.startDate ? "true" : "false"}
          aria-describedby={errors.startDate ? "startDate-error" : undefined}
          disabled={isSubmitting}
        />
        {errors.startDate && <p id="startDate-error" className="text-sm text-error" role="alert">{errors.startDate.message}</p>}
      </div>

      <div className="space-y-2">
        <label htmlFor="endDate" className="label">Data final (opcional)</label>
        <input
          type="date"
          id="endDate"
          max={today}
          min={startDate}
          {...register("endDate")}
          className={`input ${errors.endDate ? "border-error focus:ring-error" : ""}`}
          aria-invalid={errors.endDate ? "true" : "false"}
          aria-describedby={errors.endDate ? "endDate-error" : undefined}
          disabled={isSubmitting}
        />
        {errors.endDate && <p id="endDate-error" className="text-sm text-error" role="alert">{errors.endDate.message}</p>}
        {!endDate && <p className="text-sm text-gray-500">Deixe em branco se a menstruação estiver em andamento.</p>}
      </div>

      {isEditing && initialData && !initialData.endDate && (
        <div className="p-3 bg-primary/10 border border-primary/20 rounded-lg text-sm text-primary">
          Este registro está em andamento. Preencha a data final para finalizá-lo.
        </div>
      )}

      <div className="flex gap-3 pt-4">
        <Button type="submit" variant="primary" loading={isSubmitting} className="flex-1">
          {isEditing ? "Salvar alterações" : "Registrar"}
        </Button>
        <Button type="button" variant="outline" onClick={handleCancel} disabled={isSubmitting} className="flex-1">
          Cancelar
        </Button>
      </div>
    </form>
  );
}

export default MenstrualPeriodForm;
