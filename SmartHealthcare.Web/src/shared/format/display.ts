export function formatFee(amount: number): string {
  return `$${Number(amount).toLocaleString('en-US', { maximumFractionDigits: 2 })}`;
}

export function formatDoctorName(fullName: string): string {
  const trimmed = fullName.trim();
  return /^dr\.?\s/i.test(trimmed) ? trimmed : `Dr. ${trimmed}`;
}
