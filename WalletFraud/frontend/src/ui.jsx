export function Msg({ msg }) {
  if (!msg) return null;
  return <p className={`msg ${msg.type}`} role="status">{msg.text}</p>;
}

export function Pager({ page, size, total, onPage }) {
  const pages = Math.max(1, Math.ceil((total || 0) / size));
  return (
    <div className="pager">
      <button className="ghost" disabled={page <= 1} onClick={() => onPage(page - 1)}>Précédent</button>
      <span>Page {page} sur {pages} ({total || 0} éléments)</span>
      <button className="ghost" disabled={page >= pages} onClick={() => onPage(page + 1)}>Suivant</button>
    </div>
  );
}

const fmt = (v) =>
  v === true ? 'oui' : v === false ? 'non' : v && typeof v === 'object' ? JSON.stringify(v) : String(v ?? '');

// Affiche n'importe quelle liste : les colonnes sont les champs de l'API.
export function DataTable({ rows, actions, empty = 'Rien à afficher pour le moment.' }) {
  if (!rows?.length) return <p className="muted">{empty}</p>;
  const cols = Object.keys(rows[0]);
  return (
    <div className="scroll">
      <table>
        <thead>
          <tr>{cols.map((c) => <th key={c}>{c}</th>)}{actions && <th />}</tr>
        </thead>
        <tbody>
          {rows.map((r, i) => (
            <tr key={r.id ?? i}>
              {cols.map((c) => <td key={c} className={c.toLowerCase().endsWith('id') || c === 'id' ? 'mono' : ''}>{fmt(r[c])}</td>)}
              {actions && <td className="right">{actions(r)}</td>}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
