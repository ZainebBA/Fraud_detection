import { useState } from 'react';
import { api, useLoad, toRows } from '../api';
import { DataTable, Msg } from '../ui';

const EMPTY = { nom: '', type: 'MontantMax', seuil: '', fenetreMinutes: 5, active: true };

export default function Regles() {
  const { data, error, reload } = useLoad(() => api('/api/regles'), []);
  const [f, setF] = useState(EMPTY);
  const [msg, setMsg] = useState(null);

  async function run(fn, ok) {
    setMsg(null);
    try { await fn(); setMsg({ type: 'ok', text: ok }); reload(); }
    catch (e) { setMsg({ type: 'err', text: e.message }); }
  }

  const creer = (e) => {
    e.preventDefault();
    // Adaptez les noms de champs à votre DTO de règle dans Fraud.
    run(async () => {
      await api('/api/regles', { method: 'POST', body: { ...f, seuil: Number(f.seuil), fenetreMinutes: Number(f.fenetreMinutes) } });
      setF(EMPTY);
    }, 'Règle créée.');
  };

  return (
    <>
      <Msg msg={msg} />
      <section className="card">
        <h2>Règles anti-fraude</h2>
        {error ? <p className="msg err">{error}</p> : (
          <DataTable
            rows={toRows(data)}
            empty="Aucune règle."
            actions={(r) => <button className="ghost danger" onClick={() => run(() => api(`/api/regles/${r.id}`, { method: 'DELETE' }), 'Règle supprimée.')}>Supprimer</button>}
          />
        )}
      </section>

      <form className="card stack" onSubmit={creer}>
        <h2>Ajouter une règle</h2>
        <div className="grid2">
          <label>Nom<input required value={f.nom} onChange={(e) => setF({ ...f, nom: e.target.value })} /></label>
          <label>Type
            <select value={f.type} onChange={(e) => setF({ ...f, type: e.target.value })}>
              <option value="MontantMax">Montant maximum</option>
              <option value="Rafale">Virements en rafale</option>
            </select>
          </label>
          <label>Seuil (montant ou nombre de virements)<input type="number" required min="0" value={f.seuil} onChange={(e) => setF({ ...f, seuil: e.target.value })} /></label>
          <label>Fenêtre (minutes, pour la rafale)<input type="number" min="1" value={f.fenetreMinutes} onChange={(e) => setF({ ...f, fenetreMinutes: e.target.value })} /></label>
        </div>
        <label className="check"><input type="checkbox" checked={f.active} onChange={(e) => setF({ ...f, active: e.target.checked })} /> Règle active</label>
        <button>Ajouter la règle</button>
      </form>
    </>
  );
}
