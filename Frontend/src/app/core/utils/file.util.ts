export function openBlob(blob: Blob): void {
  const url = URL.createObjectURL(blob);
  window.open(url, '_blank');
  // نحرر الذاكرة بعد ما التبويب يتحمّل
  setTimeout(() => URL.revokeObjectURL(url), 60_000);
}