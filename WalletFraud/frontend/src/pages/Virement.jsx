import { useState } from 'react';
import { api, useLoad, toRows } from '../api';
import { DataTable, Msg } from '../ui';

// Le statut peut arriver en texte ou en nombre (enum C#).
const STATUTS = ['EnAttente', 'Approuvee', 'Bloquee'];
const norm = (s) => (typeof s === 'number' ? STATUTS[s] : s);
const pending = (s) => !norm(s) || norm(s) === 'EnAttente';
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

export default function Virement() {
  const comptes = useLoad(() => api('/api/comptes?page=1&pageSize=100'), []);
  const hist = useLoad(() => api('/api/transactions?page=1&pageSize=10'), []);
  const [f, setF] = useState({ source: '', dest: '', montant: '' });
  const [msg, setMsg] = useState(null);
  const [tx, setTx] = useState(null);
  const [busy, setBusy] = useState(false);
  const list = comptes.data?.items ?? [];

  async function envoyer(e) {
    e.preventDefault();
    setMsg(null); setTx(null); setBusy(true);
    try {
      const created = await api('/api/transactions', {
        method: 'POST',
        body: { compteSourceId: f.source, compteDestId: f.dest, montant: Number(f.montant) },
      });
      let cur = created;
      setTx(cur);
      // Le statut final arrive après Fraud (événements RabbitMQ) : on interroge toutes les 2 s.
      for (let i = 0; i < 15 && pending(cur.statut); i++) {
        await wait(2000);
        cur = await api(`/api/transactions/${created.id}`);
        setTx(cur);
      }
      comptes.reload();
      hist.reload();
    } catch (err) {
      setMsg({ type: 'err', text: err.message });
    }
    setBusy(false);
  }

  const opts = (
    <>
      <option value="">Choisir un compte</option>
      {list.map((c) => <option key={c.id} value={c.id}>{c.numero} – solde {c.solde}</option>)}
    </>
  );

  return (
    <>
      <form className="card stack" onSubmit={envoyer}>
        <h2>Nouveau virement</h2>
        {comptes.error && <p className="msg err">{comptes.error}</p>}
        <div className="grid2">
          <label>Compte source<select required value={f.source} onChange={(e) => setF({ ...f, source: e.target.value })}>{opts}</select></label>
          <label>Compte destination<select required value={f.dest} onChange={(e) => setF({ ...f, dest: e.target.value })}>{opts}</select></label>
        </div>
        <label>Montant
          <input type="number" required min="0.01" step="0.01" value={f.montant} onChange={(e) => setF({ ...f, montant: e.target.value })} />
        </label>
        <Msg msg={msg} />
        <button disabled={busy}>{busy ? 'Traitement en cours…' : 'Envoyer le virement'}</button>
        {tx && (
          <p>
            Statut : <span className={`badge ${norm(tx.statut) ?? 'EnAttente'}`}>{norm(tx.statut) ?? 'EnAttente'}</span>
            {tx.motifBlocage && <span className="muted"> – {tx.motifBlocage}</span>}
          </p>
        )}
      </form>

      <section className="card">
        <h2>Historique des virements</h2>
        {hist.error ? <p className="msg err">{hist.error}</p> : <DataTable rows={toRows(hist.data)} empty="Aucun virement pour le moment." />}
      </section>
    </>
  );
}
