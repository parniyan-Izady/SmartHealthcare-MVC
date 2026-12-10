import type { ReactNode } from 'react';
export interface Column<T> { title: string; render: (item: T) => ReactNode }
export function DataTable<T>({ items, columns, keyOf }: { items: T[]; columns: Column<T>[]; keyOf: (item: T) => string }) {
  if (!items.length) return <div className="state">No results found.</div>;
  return <div className="table-wrap"><table><thead><tr>{columns.map(column => <th key={column.title}>{column.title}</th>)}</tr></thead><tbody>{items.map(item => <tr key={keyOf(item)}>{columns.map(column => <td key={column.title}>{column.render(item)}</td>)}</tr>)}</tbody></table></div>;
}
