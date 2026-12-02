<template>
  <div class="history-page">
    <header class="page-header">
      <v-btn class="back-button" icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>

      <div>
        <p class="eyebrow">SPOTTR</p>
        <h1>Workout History</h1>
      </div>

      <v-btn
          class="new-workout-btn"
          color="primary"
          variant="flat"
          rounded="pill"
          prepend-icon="mdi-plus"
          @click="router.push('/workout')"
      >
        Start Workout
      </v-btn>
    </header>

    <main class="history-content">
      <!-- All-Time Overview Strip -->
      <section v-if="!isLoading && workouts.length > 0" class="summary-strip">
        <div class="summary-cell">
          <span class="summary-label">TOTAL SESSIONS</span>
          <strong class="summary-val">{{ workouts.length }}</strong>
        </div>
        <div class="summary-cell">
          <span class="summary-label">TOTAL VOLUME</span>
          <strong class="summary-val">{{ totalAllTimeVolume.toLocaleString() }} <small>lbs</small></strong>
        </div>
        <div class="summary-cell">
          <span class="summary-label">TOTAL SETS</span>
          <strong class="summary-val">{{ totalAllTimeSets }}</strong>
        </div>
      </section>

      <div v-if="isLoading" class="state-box">
        <v-progress-circular indeterminate color="primary" size="36" />
        <p class="muted mt-3">Loading your past workouts...</p>
      </div>

      <div v-else-if="errorMessage" class="state-box">
        <v-icon icon="mdi-alert-circle-outline" color="error" size="40" class="mb-2" />
        <p class="muted">{{ errorMessage }}</p>
        <v-btn color="primary" variant="outlined" size="small" @click="fetchWorkouts">Retry</v-btn>
      </div>

      <div v-else-if="workouts.length === 0" class="state-box">
        <v-icon icon="mdi-dumbbell" color="primary" size="44" class="mb-2" />
        <h3>No workouts logged yet</h3>
        <p class="muted mb-4">Start your first session to begin tracking your progress.</p>
        <v-btn color="primary" variant="flat" rounded="pill" prepend-icon="mdi-plus" @click="router.push('/workout')">
          Start Workout
        </v-btn>
      </div>

      <!-- Chronological Past Workouts List -->
      <div v-else class="workout-list">
        <v-card
            v-for="workout in workouts"
            :key="workout.workoutId"
            class="workout-card"
            rounded="xl"
            elevation="0"
            @click="toggleExpand(workout.workoutId)"
        >
          <div class="workout-card-top">
            <div>
              <span class="workout-date">{{ formatWorkoutDate(workout.startTime) }}</span>
              <h2 class="workout-title">{{ buildWorkoutTitle(workout) }}</h2>
            </div>

            <v-btn
                :icon="expandedIds.has(workout.workoutId) ? 'mdi-chevron-up' : 'mdi-chevron-down'"
                variant="text"
                density="comfortable"
                color="grey-lighten-1"
                aria-label="Toggle workout details"
            />
          </div>

          <div class="workout-meta-pills">
            <span class="meta-pill">
              <v-icon icon="mdi-clock-outline" size="16" color="#00cfff" />
              {{ formatDuration(workout.durationSeconds) }}
            </span>
            <span v-if="workout.cardioEntries?.length" class="meta-pill">
              <v-icon icon="mdi-run" size="16" color="#00cfff" />
              {{ formatCardioDistance(workout.cardioEntries) }}
            </span>
            <span v-if="workout.sets?.length || !workout.cardioEntries?.length" class="meta-pill">
              <v-icon icon="mdi-weight-lifter" size="16" color="#00cfff" />
              {{ Number(workout.totalVolume || 0).toLocaleString() }} lbs
            </span>
            <span v-if="workout.sets?.length || !workout.cardioEntries?.length" class="meta-pill">
              <v-icon icon="mdi-repeat" size="16" color="#00cfff" />
              {{ (workout.sets ?? []).length }} {{ (workout.sets ?? []).length === 1 ? 'set' : 'sets' }}
            </span>
          </div>

          <!-- Expandable Exercise & Set Breakdown -->
          <v-expand-transition>
            <div v-if="expandedIds.has(workout.workoutId)" class="exercise-breakdown" @click.stop>
              <v-divider class="breakdown-divider" />

              <div v-if="!workout.sets?.length && !workout.cardioEntries?.length" class="muted text-body-2 pt-3">
                No individual set details recorded for this session.
              </div>

              <div v-if="workout.cardioEntries?.length" class="grouped-lifts">
                <div class="lift-block">
                  <div class="lift-block-header"><strong>Cardio</strong></div>
                  <div class="lift-sets-chips">
                    <span v-for="(entry, index) in workout.cardioEntries" :key="index" class="set-chip">
                      {{ formatCardioEntry(entry) }}
                    </span>
                  </div>
                </div>
              </div>

              <div v-if="workout.sets?.length" class="grouped-lifts">
                <div
                    v-for="liftGroup in groupSetsByLift(workout.sets)"
                    :key="liftGroup.liftName"
                    class="lift-block"
                >
                  <div class="lift-block-header">
                    <strong>{{ liftGroup.liftName }}</strong>
                    <span v-if="liftGroup.muscleGroup" class="muscle-tag">{{ liftGroup.muscleGroup }}</span>
                  </div>

                  <div class="lift-sets-chips">
                    <span
                        v-for="(s, idx) in liftGroup.sets"
                        :key="idx"
                        class="set-chip"
                    >
                      Set {{ idx + 1 }}: <strong>{{ s.weight }} lbs</strong> × {{ s.reps }}
                    </span>
                  </div>
                </div>
              </div>
            </div>
          </v-expand-transition>
        </v-card>
      </div>
    </main>

    <!-- Bottom Navigation -->
    <nav class="bottom-nav" aria-label="Main navigation">
      <v-btn class="bottom-link" variant="text" to="/home">
        <v-icon icon="mdi-home-outline" />
        <span>Home</span>
      </v-btn>

      <v-btn class="bottom-link active-link" variant="text" to="/workouts">
        <v-icon icon="mdi-dumbbell" />
        <span>Workouts</span>
      </v-btn>

      <v-btn class="bottom-link" variant="text" to="/groups">
        <v-icon icon="mdi-account-group-outline" />
        <span>Community</span>
      </v-btn>

      <v-btn class="bottom-link" variant="text" to="/profile">
        <v-icon icon="mdi-account-outline" />
        <span>Profile</span>
      </v-btn>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { formatCardioEntry, formatCardioDistance } from '@/utils/cardio'
import { workoutApi, type WorkoutStatsResponse, type WorkoutSetSummary } from '@/Services/API'

const router = useRouter()

const workouts = ref<WorkoutStatsResponse[]>([])
const isLoading = ref(false)
const errorMessage = ref('')
const expandedIds = ref<Set<string>>(new Set())

const totalAllTimeVolume = computed(() =>
    workouts.value.reduce((sum, w) => sum + (Number(w.totalVolume) || 0), 0)
)

const totalAllTimeSets = computed(() =>
    workouts.value.reduce((sum, w) => sum + (w.sets?.length ?? 0), 0)
)

function toggleExpand(workoutId: string) {
  const next = new Set(expandedIds.value)
  if (next.has(workoutId)) {
    next.delete(workoutId)
  } else {
    next.add(workoutId)
  }
  expandedIds.value = next
}

function formatWorkoutDate(isoDate: string): string {
  if (!isoDate) return ''
  const d = new Date(isoDate)
  if (isNaN(d.getTime())) return ''
  return d.toLocaleDateString(undefined, {
    weekday: 'short',
    month: 'short',
    day: 'numeric',
    year: 'numeric',
  }) + ' · ' + d.toLocaleTimeString(undefined, { hour: 'numeric', minute: '2-digit' })
}

function formatDuration(seconds: number): string {
  const total = Math.max(0, Number(seconds) || 0)
  const hrs = Math.floor(total / 3600)
  const mins = Math.floor((total % 3600) / 60)
  if (hrs > 0) return `${hrs}h ${mins}m`
  if (mins > 0) return `${mins}m`
  return `${total}s`
}

function buildWorkoutTitle(workout: WorkoutStatsResponse): string {
  const sets = workout.sets ?? []
  if (workout.cardioEntries?.length) return sets.length ? 'Strength & Cardio' : 'Cardio Session'
  if (sets.length === 0) return 'Strength Session'

  const muscles = Array.from(new Set(sets.map((s) => s.muscleGroup).filter(Boolean)))
  if (muscles.length === 1) return `${muscles[0]} Session`
  if (muscles.length === 2) return `${muscles[0]} & ${muscles[1]}`

  const lifts = Array.from(new Set(sets.map((s) => s.liftName).filter(Boolean)))
  if (lifts.length <= 2) return lifts.join(' & ')
  return `${lifts[0]}, ${lifts[1]} +${lifts.length - 2} more`
}

function groupSetsByLift(sets: WorkoutSetSummary[]) {
  const map = new Map<string, { liftName: string; muscleGroup: string; sets: WorkoutSetSummary[] }>()
  for (const s of sets) {
    const key = s.liftName || 'Exercise'
    if (!map.has(key)) {
      map.set(key, {
        liftName: key,
        muscleGroup: s.muscleGroup || '',
        sets: [],
      })
    }
    map.get(key)!.sets.push(s)
  }
  return Array.from(map.values())
}

async function fetchWorkouts() {
  const userId = localStorage.getItem('userId')
  if (!userId) {
    workouts.value = []
    return
  }

  isLoading.value = true
  errorMessage.value = ''
  try {
    const data = await workoutApi.getWorkoutStats(userId, 365)
    workouts.value = Array.isArray(data) ? data : []
    // Auto-expand the most recent workout so the user sees detail immediately
    if (workouts.value.length > 0 && workouts.value[0]?.workoutId) {
      expandedIds.value = new Set([workouts.value[0].workoutId])
    }
  } catch (err: any) {
    console.error('Failed to fetch workout history:', err)
    errorMessage.value = err.message || 'Failed to load past workouts.'
  } finally {
    isLoading.value = false
  }
}

onMounted(() => {
  fetchWorkouts()
})
</script>

<style scoped>
.history-page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) 104px;
  background: #041020;
  color: #f7fbff;
}

.page-header {
  display: flex;
  align-items: center;
  gap: 16px;
  margin: 0 auto 24px;
  max-width: 920px;
}

.page-header h1 {
  margin: 0;
  font-size: clamp(1.6rem, 4vw, 2rem);
}

.back-button {
  color: #8aabc6;
}

.eyebrow {
  margin: 0 0 4px;
  color: #00cfff;
  font-size: 0.72rem;
  font-weight: 800;
  letter-spacing: 0.14em;
}

.new-workout-btn {
  margin-left: auto;
  font-weight: 700;
  text-transform: none;
  padding: 0 20px;
  height: 42px;
}

.history-content {
  width: min(100%, 920px);
  margin: 0 auto;
}

.summary-strip {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  margin-bottom: 24px;
  border: 1px solid rgba(126, 170, 205, 0.18);
  border-radius: 20px;
  background: #08172a;
  overflow: hidden;
}

.summary-cell {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 16px 12px;
  border-right: 1px solid rgba(126, 170, 205, 0.14);
}

.summary-cell:last-child {
  border-right: 0;
}

.summary-label {
  color: #8aabc6;
  font-size: 0.7rem;
  font-weight: 800;
  letter-spacing: 0.1em;
  margin-bottom: 4px;
}

.summary-val {
  font-size: 1.3rem;
  font-weight: 800;
  color: #f7fbff;
}

.summary-val small {
  font-size: 0.85rem;
  color: #8aabc6;
  font-weight: 600;
}

.state-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 56px 20px;
  border-radius: 24px;
  border: 1px solid rgba(126, 170, 205, 0.18);
  background: #08172a;
}

.muted {
  color: #8aabc6;
}

.workout-list {
  display: grid;
  gap: 16px;
}

.workout-card {
  padding: 20px 24px;
  border: 1px solid rgba(126, 170, 205, 0.18);
  background: #08172a;
  color: #f7fbff;
  cursor: pointer;
  transition: border-color 0.2s ease, transform 0.2s ease;
}

.workout-card:hover {
  border-color: rgba(0, 207, 255, 0.45);
}

.workout-card-top {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
}

.workout-date {
  display: block;
  font-size: 0.78rem;
  font-weight: 700;
  color: #00cfff;
  margin-bottom: 4px;
}

.workout-title {
  margin: 0;
  font-size: 1.25rem;
  font-weight: 700;
}

.workout-meta-pills {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
}

.meta-pill {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 6px 12px;
  border-radius: 999px;
  background: rgba(4, 16, 32, 0.7);
  border: 1px solid rgba(126, 170, 205, 0.16);
  font-size: 0.85rem;
  font-weight: 600;
  color: #f7fbff;
}

.exercise-breakdown {
  margin-top: 16px;
  cursor: default;
}

.breakdown-divider {
  border-color: rgba(126, 170, 205, 0.16) !important;
}

.grouped-lifts {
  display: grid;
  gap: 14px;
  padding-top: 16px;
}

.lift-block {
  padding: 12px 16px;
  border-radius: 14px;
  background: rgba(4, 16, 32, 0.65);
  border: 1px solid rgba(126, 170, 205, 0.14);
}

.lift-block-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px;
  margin-bottom: 10px;
}

.muscle-tag {
  font-size: 0.72rem;
  font-weight: 700;
  color: #8aabc6;
  text-transform: uppercase;
  letter-spacing: 0.08em;
}

.lift-sets-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.set-chip {
  padding: 5px 11px;
  border-radius: 8px;
  background: rgba(0, 207, 255, 0.08);
  border: 1px solid rgba(0, 207, 255, 0.22);
  font-size: 0.82rem;
  color: #cfe6f7;
}

.set-chip strong {
  color: #f7fbff;
}

.bottom-nav {
  position: fixed;
  z-index: 5;
  right: 0;
  bottom: 0;
  left: 0;
  display: flex;
  justify-content: space-around;
  padding: 10px 12px max(10px, env(safe-area-inset-bottom));
  border-top: 1px solid rgba(126, 170, 205, 0.18);
  background: rgba(5, 18, 35, 0.97);
  backdrop-filter: blur(12px);
}

.bottom-link {
  display: flex;
  min-width: 0;
  flex: 1;
  padding-inline: 0;
  flex-direction: column;
  gap: 4px;
  color: #8aabc6;
  font-size: 0.75rem;
}

.bottom-link :deep(.v-icon) {
  font-size: 25px;
}

.active-link {
  color: #00d5ff;
}
</style>