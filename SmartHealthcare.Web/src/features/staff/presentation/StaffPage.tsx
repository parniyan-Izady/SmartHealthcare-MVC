import { Link } from '@tanstack/react-router';
import { useState } from 'react';
import { ConfirmDialog } from '../../../shared/components/ConfirmDialog';
import { DataTable } from '../../../shared/components/DataTable';
import { PageHeader } from '../../../shared/components/PageHeader';
import { Pagination } from '../../../shared/components/Pagination';
import { QueryState } from '../../../shared/components/QueryState';
import { useStaff, useStaffAction } from '../application/useStaff';

export function StaffPage() {
  const [page, setPage] = useState(1);
  const [pendingDelete, setPendingDelete] = useState<string | null>(null);
  const query = useStaff(page);
  const write = useStaffAction();

  async function toggleStatus(id: string) {
    try {
      await write.mutateAsync({ id, action: 'status' });
    } catch {
      return;
    }
  }

  async function confirmDelete() {
    if (!pendingDelete) return;
    try {
      await write.mutateAsync({ id: pendingDelete, action: 'delete' });
      setPendingDelete(null);
    } catch {
      setPendingDelete(null);
    }
  }

  return (
    <>
      <PageHeader title="Staff" description="Manage clinical staff.">
        <Link className="button button-primary" to="/staff/new">+ Add staff</Link>
      </PageHeader>
      {write.error && <div className="state error" role="alert">{write.error.message}</div>}
      <QueryState loading={query.isLoading} error={query.error} onRetry={() => void query.refetch()}>
        <DataTable
          items={query.data?.items ?? []}
          keyOf={item => item.id}
          columns={[
            { title: 'Email', render: item => item.email },
            { title: 'Role', render: item => item.role },
            { title: 'Phone', render: item => item.phoneNumber ?? '—' },
            { title: 'Status', render: item => (item.isActive ? 'Active' : 'Inactive') },
            {
              title: 'Actions',
              render: item => (
                <div className="table-actions">
                  <Link to="/staff/$id/edit" params={{ id: item.id }}>Edit</Link>
                  <Link to="/staff/$id/password" params={{ id: item.id }}>Reset password</Link>
                  <button disabled={write.isPending} onClick={() => void toggleStatus(item.id)}>
                    {item.isActive ? 'Deactivate' : 'Activate'}
                  </button>
                  <button disabled={write.isPending} onClick={() => setPendingDelete(item.id)}>
                    Delete
                  </button>
                </div>
              ),
            },
          ]}
        />
        {query.data && <Pagination result={query.data} onPage={setPage} />}
      </QueryState>
      <ConfirmDialog
        open={pendingDelete !== null}
        title="Delete staff member"
        message="Are you sure you want to delete this staff member? This action cannot be undone."
        confirmLabel="Confirm delete"
        pending={write.isPending}
        onConfirm={() => void confirmDelete()}
        onCancel={() => setPendingDelete(null)}
      />
    </>
  );
}
