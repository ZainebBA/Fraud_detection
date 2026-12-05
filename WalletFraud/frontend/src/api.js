import { useCallback, useEffect, useState } from 'react';

// Le front parle UNIQUEMENT à la Gateway.
export const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000';

const KEY = 'wf_auth';
export const getAuth = () => {
  try { return JSON.parse(localStorage.getItem(KEY)); } catch { return null; }
};
export const setAuth = (a) =>
  a ? localStorage.setItem(KEY, JSON.stringify(a)) : localStorage.removeItem(KEY);

export class ApiError extends Error {
  constructor(status, message) { super(message); this.status = status; }
}

function messageFor(status, data) {
  const base = {
    401: 'Non connecté ou session expirée',
    403: 'Accès refusé pour votre rôle',
    404: 'Introuvable',
    502: 'Service indisponible : la Gateway ne le joint pas',
    503: 'Service indisponible',
  }[status];
  let detail = '';
  if (typeof data === 'string') detail = data;
  else if (Array.isArray(data)) detail = data.join(', ');
  else if (data?.errors) detail = Object.values(data.errors).flat().join(', ');
  else if (data) detail = data.detail || data.title || '';
  return [base, detail && detail !== base ? detail : ''].filter(Boolean).join(' – ') || `Erreur ${status}`;
}

// Appel générique : ajoute le token Bearer, traduit les erreurs en messages lisibles.
export async function api(path, { method = 'GET', body } = {}) {
  const auth = getAuth();
  const headers = {};
  if (body) headers['Content-Type'] = 'application/json';
  if (auth) headers.Authorization = `Bearer ${auth.token}`;

  let res;
  try {
    res = await fetch(API_URL + path, { method, headers, body: body ? JSON.stringify(body) : undefined });
  } catch {
    throw new ApiError(0, `Gateway injoignable : vérifiez qu'elle tourne sur ${API_URL}`);
  }

  const text = await res.text();
  let data = null;
  try { data = text ? JSON.parse(text) : null; } catch { data = text; }

  if (!res.ok) {
    if (res.status === 401 && auth) {
      setAuth(null);
      window.dispatchEvent(new Event('wf-logout'));
    }
    throw new ApiError(res.status, messageFor(res.status, data));
  }
  return data; // null pour un 204
}

// Charge des données au affichage de la page ; reload() les recharge.
export function useLoad(fn, deps = []) {
  const [state, set] = useState({ data: null, error: '', loading: true });
  const reload = useCallback(async () => {
    set((s) => ({ ...s, loading: true, error: '' }));
    try { set({ data: await fn(), error: '', loading: false }); }
    catch (e) { set({ data: null, error: e.message, loading: false }); }
  }, deps); // eslint-disable-line react-hooks/exhaustive-deps
  useEffect(() => { reload(); }, [reload]);
  return { ...state, reload };
}

// Accepte une liste simple OU un résultat paginé { items: [...] }.
export const toRows = (d) => (Array.isArray(d) ? d : d?.items ?? []);

// Lit l'identifiant de l'utilisateur dans le token JWT.
export function userIdFromToken(token) {
  try {
    const json = atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/'));
    const p = JSON.parse(json);
    return p['http://schemas.xmlsoap.org/ws/2005/12/identity/claims/nameidentifier'] || p.nameid || p.sub || '';
  } catch { return ''; }
}
