import React from "react";
import ReactDOM from "react-dom/client";
import * as Sentry from "@sentry/react";
import "@/i18n";
import App from "./App";
import { SENTRY_DSN } from "@/config/constants";
import { StoreContext, rootStore } from "@/stores";
import { ErrorBoundary } from "@/components/common/ErrorBoundary";

if (SENTRY_DSN) {
  Sentry.init({
    dsn: SENTRY_DSN,
    environment: import.meta.env.VITE_ENV || "development",
    integrations: [
      Sentry.browserTracingIntegration(),
      Sentry.replayIntegration(),
    ],
    tracesSampleRate: 0.2,
    replaysSessionSampleRate: 0.1,
  });
}

ReactDOM.createRoot(document.getElementById("root")!).render(
  <React.StrictMode>
    <ErrorBoundary>
      <StoreContext.Provider value={rootStore}>
        <App />
      </StoreContext.Provider>
    </ErrorBoundary>
  </React.StrictMode>
);
