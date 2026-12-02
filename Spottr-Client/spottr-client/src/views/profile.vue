<template>
  <main class="profile-page">
    <header class="page-header">
      <v-btn icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>

      <div>
        <p class="eyebrow">SPOTTR ATHLETE</p>
        <h1>My Profile</h1>
      </div>

      <v-spacer />

      <v-btn color="error" variant="tonal" prepend-icon="mdi-logout" @click="signOut">
        Sign out
      </v-btn>
    </header>

    <section class="profile-content">
      <v-card class="panel profile-hero" rounded="xl" elevation="0">
        <v-avatar class="profile-avatar" size="88">
          {{ initials }}
        </v-avatar>

        <div class="profile-identity">
          <p class="eyebrow">ATHLETE PROFILE</p>
          <h2>{{ username }}</h2>
          <p class="muted">Your training, your milestones, your community.</p>
        </div>

        <v-spacer />

        <v-btn color="primary" size="large" to="/workout">
          <v-icon icon="mdi-dumbbell" start />
          Start a workout
        </v-btn>
      </v-card>

      <v-alert v-if="workoutError" type="warning" variant="tonal">
        Workout stats could not be loaded. Your groups and profile are still available.
      </v-alert>

      <section class="stats-section">
        <div class="section-heading">
          <div>
            <p class="eyebrow">LAST 7 DAYS</p>
            <h2>Your training snapshot</h2>
          </div>
          <v-progress-circular v-if="isLoading" indeterminate color="primary" size="24" />
        </div>

        <div class="stats-grid">
          <v-card
            v-for="stat in stats"
            :key="stat.label"
            class="panel stat-card"
            rounded="xl"
            elevation="0"
          >
            <v-icon :icon="stat.icon" color="primary" size="27" />
            <span class="muted">{{ stat.label }}</span>
            <strong>{{ stat.value }}</strong>
          </v-card>
        </div>
      </section>

      <div class="content-grid">
        <v-card class="panel section-card" rounded="xl" elevation="0">
          <div class="section-heading">
            <div>
              <p class="eyebrow">MILESTONES</p>
              <h2>Trophy case</h2>
            </div>
            <v-icon icon="mdi-trophy-outline" color="primary" size="28" />
          </div>

          <p v-if="isLoading" class="muted">Loading trophies…</p>
          <p v-else-if="trophiesError" class="error-text">{{ trophiesError }}</p>
          <div v-else-if="trophies.length" class="trophy-grid">
            <article v-for="trophy in trophies" :key="trophy.id" class="trophy-card">
              <v-icon :icon="trophy.badgeIconUrl || 'mdi-trophy'" color="amber" size="32" />
              <strong>{{ trophy.trophyName }}</strong>
              <span class="muted">{{ trophy.groupName }}</span>
            </article>
          </div>
          <p v-else class="muted">Win a group challenge to earn your first trophy.</p>
        </v-card>

        <v-card class="panel section-card" rounded="xl" elevation="0">
          <div class="section-heading">
            <div>
              <p class="eyebrow">TRAINING LOG</p>
              <h2>Recent workouts</h2>
            </div>
            <v-chip size="small" color="primary" variant="tonal">Past week</v-chip>
          </div>

          <div v-if="isLoading" class="empty-state">
            <v-progress-circular indeterminate color="primary" />
            <span class="muted">Loading workouts...</span>
          </div>

          <div v-else-if="recentWorkouts.length" class="workout-list">
            <div v-for="workout in recentWorkouts" :key="workout.workoutId" class="workout-row">
              <v-avatar color="primary" variant="tonal" size="42">
                <v-icon icon="mdi-dumbbell" />
              </v-avatar>

              <div class="workout-details">
                <strong>{{ formatDate(workout.startTime) }}</strong>
                <span class="muted">
                  {{ formatDuration(workout.durationSeconds) }}
                  <template v-if="workout.cardioEntries?.length">
                    · {{ formatCardioDistance(workout.cardioEntries) }}
                  </template>
                  <template v-if="workout.sets?.length || !workout.cardioEntries?.length">
                    · {{ formatVolume(workout.totalVolume) }}
                  </template>
                </span>
              </div>

              <v-chip size="x-small" color="primary" variant="tonal">
                {{ workout.status || 'Complete' }}
              </v-chip>
            </div>
          </div>

          <div v-else class="empty-state">
            <v-icon icon="mdi-calendar-blank-outline" size="34" color="primary" />
            <strong>No workouts this week yet</strong>
            <span class="muted">Your logged sessions will appear here.</span>
            <v-btn color="primary" variant="tonal" to="/workout">Log a workout</v-btn>
          </div>
        </v-card>
      </div>

      <v-card class="panel section-card" rounded="xl" elevation="0">
        <div class="section-heading">
          <div>
            <p class="eyebrow">YOUR COMMUNITY</p>
            <h2>Groups</h2>
          </div>
          <v-btn color="primary" variant="text" to="/home">Explore groups</v-btn>
        </div>

        <p v-if="groupsError" class="error-text">{{ groupsError }}</p>

        <div v-else-if="groups.length" class="group-list">
          <button
            v-for="group in groups"
            :key="group.groupId"
            class="group-row"
            type="button"
            @click="openGroup(group)"
          >
            <v-avatar color="primary" variant="tonal" size="42">
              <v-icon icon="mdi-account-group-outline" />
            </v-avatar>

            <span class="group-details">
              <strong>{{ group.groupName }}</strong>
              <span class="muted">
                {{ formatGroupType(group.groupType) }} · {{ group.dayLength }}-day challenge
              </span>
            </span>

            <v-icon icon="mdi-chevron-right" />
          </button>
        </div>

        <div v-else-if="!isLoading" class="empty-state">
          <v-icon icon="mdi-account-group-outline" size="32" color="primary" />
          <span class="muted">You haven’t joined a group yet.</span>
          <v-btn color="primary" variant="outlined" to="/home">Find a group</v-btn>
        </div>
      </v-card>
    </section>
  </main>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { formatCardioDistance } from '@/utils/cardio'
import { formatGroupType } from '@/utils/groupLabels'
import { useRouter } from 'vue-router'
import {
  userApi,
  workoutApi,
  type UserGroupResponse,
  type UserTrophyResponse,
  type WorkoutStatsResponse,
} from '@/Services/API'
import { useGroupStore } from '@/stores/groupStore'

const router = useRouter()
const groupStore = useGroupStore()

const userId = ref(localStorage.getItem('userId') || '')
const username = ref(localStorage.getItem('username') || 'Spottr Athlete')
const groups = ref<UserGroupResponse[]>([])
const workouts = ref<WorkoutStatsResponse[]>([])
const trophies = ref<UserTrophyResponse[]>([])
const trophiesError = ref('')
const isLoading = ref(false)
const workoutError = ref('')
const groupsError = ref('')

const initials = computed(() => {
  const parts = username.value.trim().split(/\s+/).filter(Boolean)
  return parts.length > 1
    ? `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase()
    : (parts[0]?.slice(0, 2) || 'S').toUpperCase()
})

const recentWorkouts = computed(() => workouts.value.slice(0, 5))
const totalVolume = computed(() =>
  workouts.value.reduce((sum, workout) => sum + (workout.totalVolume || 0), 0),
)
const totalDuration = computed(() =>
  workouts.value.reduce((sum, workout) => sum + (workout.durationSeconds || 0), 0),
)

const stats = computed(() => [
  { label: 'Workouts', value: String(workouts.value.length), icon: 'mdi-dumbbell' },
  { label: 'Volume moved', value: formatVolume(totalVolume.value), icon: 'mdi-weight-lifter' },
  { label: 'Training time', value: formatDuration(totalDuration.value), icon: 'mdi-clock-outline' },
  { label: 'Groups joined', value: String(groups.value.length), icon: 'mdi-account-group-outline' },
])

function formatVolume(volume: number) {
  return `${Math.round(volume).toLocaleString()} lb`
}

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

async function loadProfile() {
  userId.value = localStorage.getItem('userId') || ''
  username.value = localStorage.getItem('username') || 'Spottr Athlete'

  if (!userId.value) {
    await router.replace('/login')
    return
  }

  isLoading.value = true
  workoutError.value = ''
  groupsError.value = ''
  trophiesError.value = ''

  const [groupsResult, workoutsResult, trophiesResult] = await Promise.allSettled([
    userApi.getUserGroups(userId.value),
    workoutApi.getWorkoutStats(userId.value),
    userApi.getUserTrophies(userId.value),
  ])

  if (groupsResult.status === 'fulfilled' && Array.isArray(groupsResult.value)) {
    groups.value = groupsResult.value
  } else if (groupsResult.status === 'rejected') {
    groupsError.value = groupsResult.reason?.message || 'Could not load your groups.'
  }

  if (workoutsResult.status === 'fulfilled' && Array.isArray(workoutsResult.value)) {
    workouts.value = workoutsResult.value
  } else if (workoutsResult.status === 'rejected') {
    workoutError.value = workoutsResult.reason?.message || 'Could not load workout stats.'
  }

  if (trophiesResult.status === 'fulfilled') {
    trophies.value = trophiesResult.value
  } else {
    trophiesError.value = 'Could not load your trophies.'
  }

  isLoading.value = false
}

function openGroup(group: UserGroupResponse) {
  groupStore.setSelectedGroup({
    groupId: group.groupId,
    groupName: group.groupName,
    dayLength: group.dayLength,
    startTimestamp: group.startTimestamp,
    endTimestamp: group.endTimestamp,
    scoringPreference: group.scoringPreference,
    createdById: group.createdById,
    groupType: group.groupType,
  })

  router.push({ path: '/groupworkout', query: { groupId: group.groupId } })
}

function signOut() {
  localStorage.removeItem('userId')
  localStorage.removeItem('username')
  groupStore.clearGroup()
  router.replace('/login')
}

onMounted(loadProfile)
</script>

<style scoped>
.profile-page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) 56px;
  background: #041020;
  color: #f7fbff;
}

.page-header {
  display: flex;
  width: min(100%, 1080px);
  align-items: center;
  gap: 16px;
  margin: 0 auto 28px;
}

.page-header h1,
.panel h2 {
  margin: 0;
}

.page-header h1 {
  font-size: clamp(1.8rem, 4vw, 2.3rem);
}

.profile-content {
  display: grid;
  width: min(100%, 1080px);
  gap: 22px;
  margin: 0 auto;
}

.panel {
  border: 1px solid rgba(126, 170, 205, 0.18);
  background: #08172a;
  color: #f7fbff;
}

.profile-hero {
  display: flex;
  align-items: center;
  gap: 22px;
  padding: clamp(22px, 4vw, 36px);
  background:
    radial-gradient(circle at 90% 10%, rgba(0, 207, 255, 0.14), transparent 35%),
    #08172a;
}

.profile-avatar {
  flex-shrink: 0;
  background: linear-gradient(135deg, #00cfff, #328aff);
  color: white;
  font-size: 1.8rem;
  font-weight: 800;
}

.profile-identity h2 {
  margin: 0;
  font-size: clamp(1.5rem, 4vw, 2rem);
  overflow-wrap: anywhere;
}

.eyebrow {
  margin: 0 0 6px;
  color: #00cfff;
  font-size: 0.75rem;
  font-weight: 800;
  letter-spacing: 0.14em;
}

.muted {
  color: #8aabc6;
}

.profile-identity .muted {
  margin: 8px 0 0;
}

.stats-section {
  display: grid;
  gap: 14px;
}

.section-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  margin-bottom: 16px;
}

.section-heading h2 {
  font-size: clamp(1.2rem, 2.5vw, 1.5rem);
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 14px;
}

.stat-card {
  display: grid;
  min-height: 145px;
  align-content: center;
  justify-items: start;
  gap: 9px;
  padding: 20px;
}

.stat-card strong {
  font-size: clamp(1.1rem, 2vw, 1.45rem);
}

.content-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 22px;
}

.section-card {
  padding: clamp(20px, 3vw, 28px);
}

.trophy-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 10px;
}

.trophy-card {
  display: flex;
  min-width: 0;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  padding: 16px 8px;
  border: 1px solid rgba(126, 170, 205, 0.14);
  border-radius: 16px;
  background: rgba(4, 16, 32, 0.54);
  text-align: center;
}

.trophy-card strong {
  font-size: 0.9rem;
}

.trophy-card .muted {
  font-size: 0.76rem;
}

.workout-list,
.group-list {
  display: grid;
}

.workout-row,
.group-row {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 13px 0;
  border-top: 1px solid rgba(126, 170, 205, 0.14);
}

.workout-details,
.group-details {
  display: grid;
  flex: 1;
  gap: 5px;
  min-width: 0;
}

.workout-details .muted,
.group-details .muted {
  font-size: 0.85rem;
}

.group-row {
  width: 100%;
  border-right: 0;
  border-bottom: 0;
  border-left: 0;
  background: transparent;
  color: inherit;
  text-align: left;
  cursor: pointer;
}

.empty-state {
  display: flex;
  min-height: 190px;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 12px;
  text-align: center;
}

.empty-state .muted {
  max-width: 280px;
}

.error-text {
  color: #ffb4ab;
}

@media (max-width: 820px) {
  .stats-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .content-grid {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 560px) {
  .profile-hero {
    align-items: flex-start;
    flex-wrap: wrap;
  }

  .profile-hero > :deep(.v-btn) {
    width: 100%;
  }

  .trophy-grid {
    gap: 6px;
  }

  .trophy-card {
    padding: 12px 5px;
  }

    .trophy-card strong {
    font-size: 0.8rem;
  }
}
</style>