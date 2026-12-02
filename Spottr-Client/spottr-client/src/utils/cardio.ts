import type { CardioEntry } from '@/Services/API'

export function formatCardioDistance(entries: readonly CardioEntry[] = []): string {
  const distances = entries.map(entry => entry.distanceMiles)
    .filter((distance): distance is number => typeof distance === 'number' && Number.isFinite(distance) && distance > 0)
  if (!distances.length) return 'Distance not recorded'
  const total = distances.reduce((sum, distance) => sum + distance, 0)
  return `${total.toLocaleString(undefined, { maximumFractionDigits: 6 })} miles`
}

export function formatCardioEntry(entry: CardioEntry): string {
  const minutes = Math.floor(entry.durationSeconds / 60)
  const seconds = entry.durationSeconds % 60
  const time = [
    minutes > 0 ? `${minutes} min` : '',
    seconds > 0 ? `${seconds} s` : '',
  ].filter(Boolean).join(' ') || '0 s'

  return `${time} · ${formatCardioDistance([entry])}`
}
