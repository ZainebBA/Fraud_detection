import { useState } from 'react';
import { api, useLoad, toRows } from '../api';
import { DataTable, Msg } from '../ui';

export default function Alertes() {
  const { data, error, reload } = useLoad(() => api('/api/alertes'), []);
  const [msg, setMsg] = useState(null);

  async function traiter(a) {
    setMsg(null);
    try {
      // Adaptez le corps à ce que attend votre PUT /api/alertes/{id} dans Fraud.
      await api(`/api/alertes/${a.id}`, { method: 'PUT', body: { statut: 'Traitee', commentaire: 'Traitée par un analyste' } });
      setMsg({ type: 'ok', text: 'Alerte traitée.' });
      reload();
    } catch (e) { setMsg({ type: 'err', text: e.message }); }
  }

  return (
    <section className="card">
      <div className="row between"><h2>Alertes de fraude</h2><button className="ghost" onClick={reload}>Actualiser</button></div>
      <Msg msg={msg} />
      {error ? <p className="msg err">{error}</p> : (
        <DataTable rows={toRows(data)} empty="Aucune alerte." actions={(a) => <button className="ghost" onClick={() => traiter(a)}>Traiter</button>} />
      )}
    </section>
  );
}
