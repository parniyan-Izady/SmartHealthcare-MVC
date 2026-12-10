import { Link } from '@tanstack/react-router';
import { useState } from 'react';
import { DataTable } from '../../../shared/components/DataTable';
import { PageHeader } from '../../../shared/components/PageHeader';
import { QueryState } from '../../../shared/components/QueryState';
import { Pagination } from '../../../shared/components/Pagination';
import { useStaff, useStaffAction } from '../application/useStaff';
export function StaffPage() {
  const [page, setPage] = useState(1); const query = useStaff(page); const write = useStaffAction();
  async function action(id: string, kind: 'delete' | 'status') { if (kind === 'delete' && !window.confirm('Delete this staff member?')) return; try { await write.mutateAsync({ id, action: kind }); } catch { return; } }
  return <><PageHeader title="Staff" description="Manage clinical staff."><Link className="button button-primary" to="/staff/new">+ Add staff</Link></PageHeader>{write.error && <div className="state error" role="alert">{write.error.message}</div>}<QueryState loading={query.isLoading} error={query.error}><DataTable items={query.data?.items ?? []} keyOf={item => item.id} columns={[{ title: 'Email', render: item => item.email }, { title: 'Role', render: item => item.role }, { title: 'Phone', render: item => item.phoneNumber ?? '—' }, { title: 'Status', render: item => item.isActive ? 'Active' : 'Inactive' }, { title: 'Actions', render: item => <div className="table-actions"><Link to="/staff/$id/edit" params={{ id: item.id }}>Edit</Link><Link to="/staff/$id/password" params={{ id: item.id }}>Reset password</Link><button disabled={write.isPending} onClick={() => void action(item.id, 'status')}>{item.isActive ? 'Deactivate' : 'Activate'}</button><button disabled={write.isPending} onClick={() => void action(item.id, 'delete')}>Delete</button></div> }]} />{query.data && <Pagination result={query.data} onPage={setPage} />}</QueryState></>;
}
