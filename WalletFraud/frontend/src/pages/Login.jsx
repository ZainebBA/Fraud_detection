import { useState } from 'react';
import { api, setAuth } from '../api';
import { Msg } from '../ui';

const DEMO = [
  ['Client', 'client@test.com', 'Client123!'],
  ['Analyste', 'analyste@test.com', 'Analyste123!'],
  ['Admin', 'admin@test.com', 'Admin123!'],
];

export default function Login({ onLogin }) {
  const [mode, setMode] = useState('login');
  const [f, setF] = useState({ email: '', password: '' });
  const [msg, setMsg] = useState(null);
  const [busy, setBusy] = useState(false);

  async function submit(e) {
    e.preventDefault();
    setMsg(null);
    setBusy(true);
    try {
      if (mode === 'register') await api('/auth/register', { method: 'POST', body: f });
      const res = await api('/auth/login', { method: 'POST', body: f });
      setAuth(res);
      onLogin(res);
    } catch (err) {
      setMsg({ type: 'err', text: err.message });
    }
    setBusy(false);
  }

  return (
    <main className="login">
      <h1>WalletFraud</h1>
      <p className="muted">Portefeuille numérique avec détection de fraude</p>
      <form onSubmit={submit} className="card stack">
        <h2>{mode === 'login' ? 'Se connecter' : 'Créer un compte client'}</h2>
        <label>E-mail
          <input type="email" required value={f.email} onChange={(e) => setF({ ...f, email: e.target.value })} />
        </label>
        <label>Mot de passe
          <input type="password" required value={f.password} onChange={(e) => setF({ ...f, password: e.target.value })} />
        </label>
        <Msg msg={msg} />
        <button disabled={busy}>{mode === 'login' ? 'Se connecter' : "S'inscrire et se connecter"}</button>
        <button type="button" className="link" onClick={() => setMode(mode === 'login' ? 'register' : 'login')}>
          {mode === 'login' ? "Pas de compte ? S'inscrire" : 'Déjà inscrit ? Se connecter'}
        </button>
      </form>
      <div className="card">
        <h3>Comptes de test</h3>
        <p className="muted">Cliquez pour remplir le formulaire.</p>
        <div className="row">
          {DEMO.map(([role, email, password]) => (
            <button key={role} className="ghost" onClick={() => { setMode('login'); setF({ email, password }); }}>{role}</button>
          ))}
        </div>
      </div>
    </main>
  );
}
