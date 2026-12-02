<template>
  <main class="page">
    <header class="page-header">
      <v-btn icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>
      <div>
        <p class="eyebrow">SPOTTR TRAINING</p>
        <h1>Goals &amp; Progress</h1>
      </div>
      <v-spacer />
      <v-btn color="primary" to="/workout">Start a workout</v-btn>
    </header>

    <v-alert v-if="errorMessage" type="warning" variant="tonal" class="mb-4">
      {{ errorMessage }}
    </v-alert>

    <section class="content">
      <div class="section-heading">
        <div>
          <p class="eyebrow">LAST 7 DAYS</p>
          <h2>Your training activity</h2>
        </div>
        <v-progress-circular v-if="isLoading" indeterminate color="primary" />
      </div>

      <div class="stats">
        <v-card v-for="stat in stats" :key="stat.label" class="stat-card" rounded="xl">
          <v-icon :icon="stat.icon" color="primary" size="28" />
          <span class="muted">{{ stat.label }}</span>
          <strong>{{ stat.value }}</strong>
        </v-card>
      </div>

      <v-card class="history-card" rounded="xl">
        <h2>Recent workouts</h2>

        <div v-if="isLoading" class="empty">Loading workouts…</div>

        <div v-else-if="workouts.length" class="workout-list">
          <div v-for="workout in workouts" :key="workout.workoutId" class="workout-row">
            <strong>{{ formatDate(workout.startTime) }}</strong>
            <span class="muted">
              {{ formatDuration(workout.durationSeconds) }} ·
              {{ Math.round(workout.totalVolume).toLocaleString() }} lb
            </span>
          </div>
        </div>

        <div v-else-if="!errorMessage" class="empty">
          No workouts have been logged this week.
          <v-btn color="primary" variant="tonal" to="/workout">Log a workout</v-btn>
        </div>
      </v-card>

      <p class="muted note">
        Custom weekly targets are not saved by the backend yet. These totals reflect your saved workouts.
      </p>
    </section>
  </main>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { workoutApi, type WorkoutStatsResponse } from '@/Services/API'

const router = useRouter()
const workouts = ref<WorkoutStatsResponse[]>([])
const isLoading = ref(false)
const errorMessage = ref('')

const stats = computed(() => [
  { label: 'Workouts', value: String(workouts.value.length), icon: 'mdi-dumbbell' },
  {
    label: 'Volume moved',
    value: `${Math.round(workouts.value.reduce((sum, w) => sum + (w.totalVolume || 0), 0)).toLocaleString()} lb`,
    icon: 'mdi-weight-lifter',
  },
  {
    label: 'Training time',
    value: formatDuration(workouts.value.reduce((sum, w) => sum + (w.durationSeconds || 0), 0)),
    icon: 'mdi-clock-outline',
  },
])

function formatDuration(seconds: number) {
  const minutes = Math.max(0, Math.round(seconds / 60))
  const hours = Math.floor(minutes / 60)
  const remainingMinutes = minutes % 60
  return hours ? `${hours}h ${remainingMinutes}m` : `${minutes}m`
}

function formatDate(value: string) {
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return 'Workout'
  return new Intl.DateTimeFormat(undefined, {
    weekday: 'short',
    month: 'short',
    day: 'numeric',
  }).format(date)
}

async function loadProgress() {
  const userId = localStorage.getItem('userId') || ''
  if (!userId) {
    await router.replace('/login')
    return
  }

  isLoading.value = true
  errorMessage.value = ''
  try {
    workouts.value = await workoutApi.getWorkoutStats(userId)
  } catch (error: any) {
    errorMessage.value = error.message || 'Could not load workout progress.'
  } finally {
    isLoading.value = false
  }
}

onMounted(loadProgress)
</script>

<style scoped>
.page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) 56px;
  background: #041020;
  color: #f7fbff;
}
.page-header,
.content {
  width: min(100%, 1000px);
  margin: 0 auto;
}
.page-header {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 28px;
}
.page-header h1,
.section-heading h2,
.history-card h2 {
  margin: 0;
}
.eyebrow {
  margin: 0 0 6px;
  color: #00cfff;
  font-size: 0.75rem;
  font-weight: 800;
  letter-spacing: 0.14em;
}
.section-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}
.stats {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 14px;
  margin-bottom: 18px;
}
.stat-card,
.history-card {
  padding: 22px;
  background: #08172a;
  color: #f7fbff;
}
.stat-card {
  display: grid;
  gap: 9px;
}
.muted {
  color: #8aabc6;
}
.workout-list {
  margin-top: 16px;
}
.workout-row {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  border-top: 1px solid rgba(126, 170, 205, 0.18);
  padding: 13px 0;
}
.empty {
  display: grid;
  min-height: 140px;
  place-items: center;
  gap: 12px;
  text-align: center;
}
.note {
  margin-top: 16px;
}
@media (max-width: 650px) {
  .stats {
    grid-template-columns: 1fr;
  }
}
</style>