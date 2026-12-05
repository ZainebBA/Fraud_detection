import { useEffect, useState } from 'react';
import { getAuth, setAuth } from './api';
import Login from './pages/Login.jsx';
import Comptes from './pages/Comptes.jsx';
import Virement from './pages/Virement.jsx';
import Notifications from './pages/Notifications.jsx';
import Alertes from './pages/Alertes.jsx';
import Regles from './pages/Regles.jsx';

// Les écrans dépendent du rôle (la vraie sécurité reste dans la Gateway).
const TABS = {
  Client: [['comptes', 'Mes comptes', Comptes], ['virement', 'Virement', Virement], ['notifs', 'Notifications', Notifications]],
  Analyste: [['alertes', 'Alertes', Alertes]],
  Admin: [['regles', 'Règles anti-fraude', Regles], ['comptes', 'Comptes', Comptes]],
};
const roleOf = (roles = []) => ['Admin', 'Analyste', 'Client'].find((r) => roles.includes(r));

export default function App() {
  const [auth, setAuthState] = useState(getAuth());
  const [tab, setTab] = useState(null);

  useEffect(() => {
    const out = () => setAuthState(null);
    window.addEventListener('wf-logout', out);
    return () => window.removeEventListener('wf-logout', out);
  }, []);

  if (!auth) return <Login onLogin={(a) => { setAuthState(a); setTab(null); }} />;

  const role = roleOf(auth.roles);
  const tabs = TABS[role] ?? [];
  const current = tabs.find(([k]) => k === tab) ?? tabs[0];
  const Page = current?.[2];

  const logout = () => { setAuth(null); setAuthState(null); };

  return (
    <>
      <header className="top">
        <strong>WalletFraud</strong>
        <nav>
          {tabs.map(([k, label]) => (
            <button key={k} className={current?.[0] === k ? 'tab active' : 'tab'} onClick={() => setTab(k)}>{label}</button>
          ))}
        </nav>
        <span className="who">{auth.email} <em>{role ?? 'sans rôle'}</em></span>
        <button className="ghost" onClick={logout}>Se déconnecter</button>
      </header>
      <main className="page">{Page ? <Page /> : <p className="msg err">Aucun écran pour ce rôle.</p>}</main>
    </>
  );
}
