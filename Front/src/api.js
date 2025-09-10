import axios from "axios";
const api = axios.create({ baseURL: import.meta.env.VITE_API_URL, withCredentials: false });

export const listByStatus = (status) =>
  api.get("/api/service-orders", { params: { status } }).then(r => r.data);

export const startOrders = (orderIds, stage) =>
  api.post("/api/service-orders/start", { orderIds, stage });

export const finishSessions = (sessionIds) =>
  api.post("/api/service-orders/finish", { sessionIds });

export const reprogramOrder = (orderId, reason) =>
  api.post(`/api/service-orders/${orderId}/reprogram`, { reason });

export const stopSession = (sessionId, reasonId) =>
  api.post(`/api/service-orders/sessions/${sessionId}/stop`, { reasonId });

export const resumeSession = (sessionId) =>
  api.post(`/api/service-orders/sessions/${sessionId}/resume`);

export const listActiveSessions = () =>
  api.get("/api/work-sessions/active").then(r => r.data);

export const listStopReasons = async () => {
  return [
    { id: 1, name: "Cambio de turno", isPlanned: true },
    { id: 2, name: "Reunión de seguridad", isPlanned: true },
    { id: 3, name: "Limpieza programada", isPlanned: true },
    { id: 4, name: "Falla de equipo", isPlanned: false },
    { id: 5, name: "Falta de repuesto", isPlanned: false },
    { id: 6, name: "Corte de energía", isPlanned: false },
  ];
};