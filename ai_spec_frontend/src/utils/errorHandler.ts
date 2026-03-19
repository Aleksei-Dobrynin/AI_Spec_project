import type { UseFormSetError, FieldValues, Path } from "react-hook-form";

interface ApiErrorResponse {
  code?: string;
  message?: string;
  errors?: Record<string, string[]>;
  traceId?: string;
}

/**
 * Maps backend 422 field-level errors to react-hook-form setError calls.
 */
export function mapServerErrors<T extends FieldValues>(
  error: unknown,
  setError: UseFormSetError<T>,
): string | null {
  const response = (error as { response?: { status?: number; data?: ApiErrorResponse } })
    ?.response;

  if (!response?.data) return "Ошибка сервера. Попробуйте позже.";

  const { data } = response;

  // Map field-level errors (422)
  if (data.errors) {
    Object.entries(data.errors).forEach(([field, messages]) => {
      if (messages.length > 0) {
        setError(field as Path<T>, {
          type: "server",
          message: messages[0],
        });
      }
    });
    return null; // errors already mapped to fields
  }

  return data.message ?? "Ошибка сохранения";
}
