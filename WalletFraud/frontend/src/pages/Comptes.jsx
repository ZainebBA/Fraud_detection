import { useState } from 'react';
import { api, useLoad, getAuth, userIdFromToken } from '../api';
import { DataTable, Msg, Pager } from '../ui';

const SIZE = 10;

export default function Comptes() {
  const [page, setPage] = useState(1);
  const { data, error, reload } = useLoad(() => api(`/api/comptes?page=${page}&pageSize=${SIZE}`), [page]);
  const [msg, setMsg] = useState(null);
  const [f, setF] = useState({ nom: '', prenom: '', email: '' });
  const [op, setOp] = useState({ id: '', montant: '' });
  const items = data?.items ?? [];

  async function run(fn, ok) {
    setMsg(null);
    try { await fn(); setMsg({ type: 'ok', text: ok }); reload(); }
    catch (e) { setMsg({ type: 'err', text: e.message }); }
  }

  const ouvrir = (e) => {
    e.preventDefault();
    run(async () => {
      const userId = userIdFromToken(getAuth().token);
      const client = await api('/api/clients', { method: 'POST', body: { ...f, userId } });
      await api('/api/comptes', { method: 'POST', body: { clientId: client.id } });
      setF({ nom: '', prenom: '', email: '' });
    }, 'Compte ouvert.');
  };

  const operer = (type) =>
    run(
      () => api(`/api/comptes/${op.id}/${type}`, { method: 'POST', body: { montant: Number(op.montant) } }),
      type === 'depot' ? 'Dépôt effectué.' : 'Retrait effectué.'
    );

  return (
    <>
      <Msg msg={msg} />
      <section className="card">
        <h2>Comptes</h2>
        {error ? <p className="msg err">{error}</p> : <DataTable rows={items} empty="Aucun compte. Ouvrez-en un ci-dessous." />}
        <Pager page={page} size={SIZE} total={data?.totalCount} onPage={setPage} />
      </section>

      <div className="grid2">
        <form className="card stack" onSubmit={ouvrir}>
          <h2>Ouvrir un compte</h2>
          <label>Nom<input required value={f.nom} onChange={(e) => setF({ ...f, nom: e.target.value })} /></label>
          <label>Prénom<input required value={f.prenom} onChange={(e) => setF({ ...f, prenom: e.target.value })} /></label>
          <label>E-mail<input type="email" required value={f.email} onChange={(e) => setF({ ...f, email: e.target.value })} /></label>
          <button>Ouvrir le compte</button>
        </form>

        <div className="card stack">
          <h2>Dépôt ou retrait</h2>
          <label>Compte
            <select value={op.id} onChange={(e) => setOp({ ...op, id: e.target.value })}>
              <option value="">Choisir un compte</option>
              {items.map((c) => <option key={c.id} value={c.id}>{c.numero} – solde {c.solde}</option>)}
            </select>
          </label>
          <label>Montant
            <input type="number" min="0.01" step="0.01" value={op.montant} onChange={(e) => setOp({ ...op, montant: e.target.value })} />
          </label>
          <div className="row">
            <button disabled={!op.id || !op.montant} onClick={() => operer('depot')}>Déposer</button>
            <button className="ghost" disabled={!op.id || !op.montant} onClick={() => operer('retrait')}>Retirer</button>
          </div>
        </div>
      </div>
    </>
  );
}
