import { api, useLoad, toRows } from '../api';
import { DataTable } from '../ui';

export default function Notifications() {
  const { data, error, reload } = useLoad(() => api('/api/notifications?page=1&pageSize=20'), []);
  return (
    <section className="card">
      <div className="row between"><h2>Notifications</h2><button className="ghost" onClick={reload}>Actualiser</button></div>
      {error ? <p className="msg err">{error}</p> : <DataTable rows={toRows(data)} empty="Aucune notification." />}
    </section>
  );
}
