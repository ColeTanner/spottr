const GROUP_TYPE_LABELS: Record<string, string> = {
  GENERAL_FITNESS: 'General Fitness',
  STRENGTH_TRAINING: 'Strength Training',
  CARDIO_ENDURANCE: 'Cardio & Endurance',
}

const SCORING_LABELS: Record<string, string> = {
  TOTAL_WEIGHT: 'Total Weight',
  PROGRESSIVE_OVERLOAD: 'Progressive Overload',
  PROGRESSVIE_OVERLOAD: 'Progressive Overload',
  'PROGRESSVIE OVERLOAD': 'Progressive Overload',
  BODYWEIGHT_BASED: 'Bodyweight Based',
  'BODYWEIGHT BASED': 'Bodyweight Based',
  TIME_SPENT: 'Time Spent',
}

function normalize(value: string) {
  return value.trim().toUpperCase().replace(/[\s-]+/g, '_')
}

function titleCase(value: string) {
  return value
    .trim()
    .toLowerCase()
    .replace(/[_-]+/g, ' ')
    .replace(/\b\w/g, character => character.toUpperCase())
}

export function formatGroupType(value?: string | null) {
  if (!value?.trim()) return 'General Fitness'
  return GROUP_TYPE_LABELS[normalize(value)] || titleCase(value)
}

export function formatScoringPreference(value?: string | null) {
  if (!value?.trim()) return 'Total Weight'

  const upperCaseValue = value.trim().toUpperCase()
  return (
    SCORING_LABELS[upperCaseValue] ||
    SCORING_LABELS[normalize(value)] ||
    titleCase(value)
  )
}