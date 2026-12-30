import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Link, useParams } from '@tanstack/react-router';
import { useState, type FormEvent } from 'react';
import { ConfirmDialog } from '../../../shared/components/ConfirmDialog';
import { QueryState } from '../../../shared/components/QueryState';
import { formatDoctorName } from '../../../shared/format/display';
import { useDoctor } from '../application/useDoctors';
import { scheduleRepository } from '../infrastructure/scheduleRepository';

const days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];

export function SchedulePage() {
  const { id = '' } = useParams({ strict: false });
  const client = useQueryClient();
  const [pendingDay, setPendingDay] = useState<number | null>(null);
  const doctor = useDoctor(id);
  const query = useQuery({ queryKey: ['schedule', id], queryFn: () => scheduleRepository.list(id) });
  const save = useMutation({
    mutationFn: (input: Parameters<typeof scheduleRepository.save>[1]) => scheduleRepository.save(id, input),
    onSuccess: () => client.invalidateQueries({ queryKey: ['schedule', id] }),
  });
  const remove = useMutation({
    mutationFn: (day: number) => scheduleRepository.remove(id, day),
    onSuccess: () => client.invalidateQueries({ queryKey: ['schedule', id] }),
  });

  function saveDay(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    save.mutate({
      dayOfWeek: Number(form.get('dayOfWeek')),
      startTime: String(form.get('startTime')),
      endTime: String(form.get('endTime')),
      slotDurationMinutes: Number(form.get('slotDurationMinutes')),
    });
  }

  function confirmRemove() {
    if (pendingDay === null) return;
    remove.mutate(pendingDay, { onSettled: () => setPendingDay(null) });
  }

  return (
    <QueryState loading={query.isLoading || doctor.isLoading} error={query.error ?? doctor.error}>
      <div className="form-card">
        <Link className="back-link" to="/doctors/$id" params={{ id }}>← Back to profile</Link>
        <h1>Weekly Schedule</h1>
        <p>{doctor.data ? formatDoctorName(doctor.data.fullName) : ''} — Define working hours per day</p>
        <form onSubmit={saveDay}>
          <label>
            Day of week
            <select name="dayOfWeek">
              {days.map((day, index) => <option value={index} key={day}>{day}</option>)}
            </select>
          </label>
          <label>
            Start time
            <input name="startTime" type="time" defaultValue="09:00" required />
          </label>
          <label>
            End time
            <input name="endTime" type="time" defaultValue="17:00" required />
          </label>
          <label>
            Slot duration (min)
            <input name="slotDurationMinutes" type="number" min="5" max="480" defaultValue="30" required />
          </label>
          <button className="button button-primary" disabled={save.isPending}>Save day</button>
        </form>
        {(save.error || remove.error) && <p className="error" role="alert">{(save.error || remove.error)?.message}</p>}
        <h2>Working days</h2>
        {query.data?.length ? (
          query.data.map(item => (
            <div className="list-item" key={item.dayOfWeek}>
              <strong>{days[item.dayOfWeek]}</strong>
              <span>{item.startTime} – {item.endTime} · {item.slotDurationMinutes} min</span>
              <button type="button" onClick={() => setPendingDay(item.dayOfWeek)}>Remove</button>
            </div>
          ))
        ) : (
          <p>No working days defined yet.</p>
        )}
      </div>
      <ConfirmDialog
        open={pendingDay !== null}
        title="Remove schedule day"
        message={pendingDay !== null ? `Remove working hours for ${days[pendingDay]}?` : ''}
        confirmLabel="Confirm remove"
        pending={remove.isPending}
        onConfirm={confirmRemove}
        onCancel={() => setPendingDay(null)}
      />
    </QueryState>
  );
}
