import type { PagedResult } from '../types/pagination';
export function Pagination<T>({ result, onPage }: { result: PagedResult<T>; onPage: (page: number) => void }) {
  const totalPages = Math.max(1, Math.ceil(result.totalCount / result.pageSize));
  return <div className="pagination"><span>Page {result.page} of {totalPages} ({result.totalCount} total)</span><div><button type="button" disabled={result.page <= 1} onClick={() => onPage(result.page - 1)}>Previous</button><button type="button" disabled={result.page >= totalPages} onClick={() => onPage(result.page + 1)}>Next</button></div></div>;
}
