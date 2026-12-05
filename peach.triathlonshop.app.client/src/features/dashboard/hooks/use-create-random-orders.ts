import { useEffect, useRef, useState } from "react";
import { createRandomOrders } from "../data/api";

export function useCreateRandomOrders(enabled: boolean) {
  const [error, setError] = useState<string>();
  const request = useRef<Promise<void> | null>(null);

  useEffect(() => {
    if (!enabled) return;

    let active = true;

    // Keep the request across Strict Mode's effect replay, but not a new visit.
    request.current ??= createRandomOrders();
    void request.current.catch((error: unknown) => {
      if (active) {
        setError(
          error instanceof Error
            ? error.message
            : "Could not create random orders.",
        );
      }
    });

    return () => {
      active = false;
    };
  }, [enabled]);

  return { error };
}
