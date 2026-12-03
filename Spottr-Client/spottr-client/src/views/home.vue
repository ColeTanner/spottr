<template>
  <div class="dashboard-page">
    <header class="dashboard-header">
      <div class="header-inner">
        <div class="brand-block">
          <router-link class="profile-link" to="/profile" aria-label="Go to your profile">
            <v-avatar class="user-avatar" size="58">{{ userInitial }}</v-avatar>
          </router-link>

          <div class="brand-text">
            <span class="brand-eyebrow">SPOTTR</span>
            <h1>
              {{ currentUsername ? `Welcome back, ${currentUsername}` : 'Spottr' }}
            </h1>
          </div>
        </div>

        <nav class="top-nav" aria-label="Dashboard navigation">
          <v-btn variant="text" to="/groups">Groups</v-btn>
          <v-btn variant="text" to="/goals">Goals</v-btn>
          <v-btn variant="text" to="/friends">Friends</v-btn>
        </nav>

        <v-btn
            class="header-workout-btn d-none d-sm-flex"
            color="primary"
            variant="flat"
            rounded="pill"
            prepend-icon="mdi-plus"
            @click="router.push('/workout')"
        >
          Log Workout
        </v-btn>
      </div>
    </header>

    <main class="dashboard-content">
      <section class="groups-section">
        <div class="section-heading">
          <h2>Groups</h2>

          <div class="groups-header-actions">
            <v-btn
                class="group-header-btn"
                variant="outlined"
                color="primary"
                size="small"
                prepend-icon="mdi-account-plus-outline"
                @click="joinGroupOpen = true"
            >
              Join Group
            </v-btn>

            <v-btn
                class="group-header-btn"
                variant="flat"
                color="primary"
                size="small"
                prepend-icon="mdi-plus"
                @click="createGroupOpen = true"
            >
              Create Group
            </v-btn>

            <v-btn
                class="group-header-btn past-groups-btn"
                variant="tonal"
                color="secondary"
                size="small"
                prepend-icon="mdi-history"
                @click="pastGroupsOpen = true"
            >
              Past Groups
              <span v-if="pastGroups.length > 0" class="ml-1">({{ pastGroups.length }})</span>
            </v-btn>

            <v-btn
                class="see-all"
                variant="text"
                append-icon="mdi-chevron-right"
                @click="seeAllGroupsOpen = true"
            >
              See all
            </v-btn>
          </div>
        </div>

        <div v-if="isLoadingGroups" class="groups-status-container">
          <v-progress-circular indeterminate color="primary" size="32" />
          <span>Loading groups...</span>
        </div>

        <div v-else-if="groupsError" class="groups-status-container">
          <p>{{ groupsError }}</p>
          <v-btn size="small" variant="outlined" color="primary" @click="fetchUserGroups">Retry</v-btn>
        </div>

        <div v-else-if="activeGroups.length === 0" class="groups-status-container">
          <v-icon icon="mdi-account-group-outline" size="36" color="primary" />
          <p>
            {{ pastGroups.length > 0 ? 'You have no active groups right now.' : "You haven't joined any groups yet." }}
          </p>
          <div class="d-flex gap-2 flex-wrap justify-center">
            <v-btn color="primary" variant="outlined" size="small" @click="joinGroupOpen = true">
              Join with Code
            </v-btn>
            <v-btn color="primary" variant="flat" size="small" @click="createGroupOpen = true">
              Create a Group
            </v-btn>
            <v-btn
                v-if="pastGroups.length > 0"
                color="secondary"
                variant="tonal"
                size="small"
                prepend-icon="mdi-history"
                @click="pastGroupsOpen = true"
            >
              View Past Groups ({{ pastGroups.length }})
            </v-btn>
          </div>
        </div>

        <div v-else class="group-scroll">
          <v-card
              v-for="group in activeGroups"
              :key="group.id || group.name"
              class="group-card clickable-group-card"
              rounded="xl"
              elevation="0"
              @click="navigateToGroup(group)"
          >
            <h3>{{ group.name }}</h3>
            <p class="group-type">{{ formatGroupType(group.type) }}</p>

            <p class="days-left">
              <v-icon icon="mdi-clock-outline" size="20" />
              {{ group.daysLeft }} {{ group.daysLeft === 1 ? 'day' : 'days' }} left
            </p>

            <div class="progress-labels">
              <span>{{ group.done }}/{{ group.total }} done</span>
              <strong>{{ group.total > 0 ? Math.round((group.done / group.total) * 100) : 0 }}%</strong>
            </div>

            <v-progress-linear
                :model-value="group.total > 0 ? (group.done / group.total) * 100 : 0"
                color="primary"
                height="9"
                rounded
            />
          </v-card>
        </div>
      </section>

      <section id="goal-progress" class="stats-grid" aria-label="Weekly stats">
        <v-card
            v-for="stat in weeklyStats"
            :key="stat.label"
            class="stat-card"
            rounded="xl"
            elevation="0"
        >
          <v-icon :icon="stat.icon" class="stat-icon" size="28" />
          <span class="stat-label">{{ stat.label }}</span>
          <strong class="stat-value">
            <v-progress-circular
                v-if="isLoadingStats"
                indeterminate
                color="primary"
                size="22"
                width="3"
            />
            <template v-else>{{ stat.value }}</template>
          </strong>
        </v-card>

        <v-card class="stat-card consistency-card" rounded="xl" elevation="0">
          <v-progress-circular
              :model-value="isLoadingStats ? 0 : consistencyPercent"
              :indeterminate="isLoadingStats"
              color="primary"
              :size="82"
              :width="8"
          />
          <span class="stat-label">Consistency</span>
          <strong class="stat-value">{{ activeDaysCount }}/7 days</strong>
        </v-card>
      </section>

      <section class="trophy-section">
        <div class="section-heading">
          <h2>
            Trophy Case
            <v-icon icon="mdi-lightning-bolt" color="primary" />
            <v-chip
                v-if="earnedTrophies.length > 0"
                size="x-small"
                color="amber"
                variant="tonal"
                class="ml-2 font-weight-bold"
            >
              {{ earnedTrophies.length }} {{ earnedTrophies.length === 1 ? 'Win' : 'Wins' }}
            </v-chip>
          </h2>
        </div>

        <div class="trophy-row">
          <template v-if="earnedTrophies.length > 0">
            <div
                v-for="trophy in earnedTrophies"
                :key="trophy.id"
                class="trophy-item clickable-trophy"
                @click="openTrophyDetails(trophy)"
            >
              <div class="trophy-icon earned-champion">
                <v-icon :icon="trophy.badgeIconUrl || 'mdi-trophy'" color="amber-accent-2" size="38" />
              </div>
              <strong>{{ trophy.trophyName }}</strong>
              <span class="trophy-group-sub">{{ trophy.groupName }}</span>
            </div>
          </template>

          <p v-else class="muted-text mb-0">
            No trophies yet — win a group challenge to earn your first trophy!
          </p>

          <v-btn class="start-session" rounded="pill" @click="router.push('/workout')">
            <span class="plus-circle">
              <v-icon icon="mdi-plus" size="26" />
            </span>
            <span class="start-session-text">Start Session</span>
          </v-btn>
        </div>
      </section>
    </main>

    <nav class="bottom-nav" aria-label="Main navigation">
      <v-btn class="bottom-link active-link" variant="text" to="/home">
        <v-icon icon="mdi-home-outline" />
        <span>Home</span>
      </v-btn>

      <v-btn class="bottom-link" variant="text" to="/workouts">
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

    <!-- Trophy Details Dialog -->
    <v-dialog v-model="trophyDetailOpen" max-width="400">
      <v-card v-if="selectedTrophy" class="dialog-card" rounded="xl">
        <v-card-title class="dialog-header">
          <div class="d-flex align-center gap-2">
            <v-icon :icon="selectedTrophy.badgeIconUrl || 'mdi-trophy'" color="amber-accent-2" class="mr-2" />
            <span>{{ selectedTrophy.trophyName }}</span>
          </div>
          <v-btn icon="mdi-close" variant="text" size="small" @click="trophyDetailOpen = false" />
        </v-card-title>

        <v-divider class="dialog-divider" />

        <v-card-text class="pa-6 text-center">
          <div class="trophy-icon earned-champion mx-auto mb-4">
            <v-icon :icon="selectedTrophy.badgeIconUrl || 'mdi-trophy'" color="amber-accent-2" size="42" />
          </div>
          <p class="text-subtitle-1 font-weight-bold mb-1">
            1st Place — {{ selectedTrophy.groupName }}
          </p>
          <p class="muted-text text-body-2 mb-0">
            Awarded on {{ formatTrophyDate(selectedTrophy.awardedAt) }}
          </p>
        </v-card-text>

        <v-divider class="dialog-divider" />

        <v-card-actions class="dialog-actions">
          <v-spacer />
          <v-btn variant="text" @click="trophyDetailOpen = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Active Groups "See All" Dialog -->
    <v-dialog v-model="seeAllGroupsOpen" max-width="580" scrollable>
      <v-card class="dialog-card all-groups-dialog" rounded="xl">
        <v-card-title class="dialog-header">
          <div class="d-flex align-center gap-2">
            <v-icon icon="mdi-account-group" color="primary" class="mr-2" />
            <span>Active Groups</span>
            <v-chip size="small" color="primary" variant="flat" class="ml-2 font-weight-bold">
              {{ activeGroups.length }}
            </v-chip>
          </div>
          <v-btn icon="mdi-close" variant="text" size="small" @click="seeAllGroupsOpen = false" />
        </v-card-title>

        <v-divider class="dialog-divider" />

        <v-card-text class="dialog-scroll-content">
          <div v-if="isLoadingGroups" class="groups-status-container">
            <v-progress-circular indeterminate color="primary" size="32" />
            <span>Loading groups...</span>
          </div>

          <div v-else-if="activeGroups.length === 0" class="empty-groups-modal">
            <v-icon icon="mdi-account-group-outline" size="48" color="primary" />
            <p>You don't have any active groups right now.</p>
            <div class="d-flex gap-2 flex-wrap justify-center mt-2">
              <v-btn color="primary" variant="outlined" size="small" @click="seeAllGroupsOpen = false; joinGroupOpen = true">
                Join Group
              </v-btn>
              <v-btn color="primary" variant="flat" size="small" @click="seeAllGroupsOpen = false; createGroupOpen = true">
                Create Group
              </v-btn>
            </div>
          </div>

          <div v-else class="modal-groups-list">
            <v-card
                v-for="group in activeGroups"
                :key="'modal-' + (group.id || group.name)"
                class="modal-group-card clickable-group-card"
                rounded="xl"
                elevation="0"
                @click="navigateToGroup(group); seeAllGroupsOpen = false"
            >
              <div class="modal-group-header">
                <div>
                  <h3 class="modal-group-title">{{ group.name }}</h3>
                  <span class="modal-group-type">{{ formatGroupType(group.type) }}</span>
                </div>
                <span class="modal-group-days">
                  <v-icon icon="mdi-clock-outline" size="18" />
                  {{ group.daysLeft }} {{ group.daysLeft === 1 ? 'day' : 'days' }} left
                </span>
              </div>

              <div class="progress-labels">
                <span>{{ group.done }}/{{ group.total }} done</span>
                <strong>{{ group.total > 0 ? Math.round((group.done / group.total) * 100) : 0 }}%</strong>
              </div>

              <v-progress-linear
                  :model-value="group.total > 0 ? (group.done / group.total) * 100 : 0"
                  color="primary"
                  height="9"
                  rounded
              />
            </v-card>
          </div>
        </v-card-text>

        <v-divider class="dialog-divider" />

        <v-card-actions class="dialog-actions">
          <v-btn
              variant="outlined"
              color="primary"
              size="small"
              prepend-icon="mdi-account-plus-outline"
              @click="seeAllGroupsOpen = false; joinGroupOpen = true"
          >
            Join Group
          </v-btn>
          <v-btn
              variant="flat"
              color="primary"
              size="small"
              prepend-icon="mdi-plus"
              @click="seeAllGroupsOpen = false; createGroupOpen = true"
          >
            Create Group
          </v-btn>
          <v-spacer />
          <v-btn variant="text" @click="seeAllGroupsOpen = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Past Groups Dialog -->
    <v-dialog v-model="pastGroupsOpen" max-width="580" scrollable>
      <v-card class="dialog-card all-groups-dialog" rounded="xl">
        <v-card-title class="dialog-header">
          <div class="d-flex align-center gap-2">
            <v-icon icon="mdi-history" color="primary" class="mr-2" />
            <span>Past Groups</span>
            <v-chip size="small" color="secondary" variant="flat" class="ml-2 font-weight-bold">
              {{ pastGroups.length }}
            </v-chip>
          </div>
          <v-btn icon="mdi-close" variant="text" size="small" @click="pastGroupsOpen = false" />
        </v-card-title>

        <v-divider class="dialog-divider" />

        <v-card-text class="dialog-scroll-content">
          <div v-if="isLoadingGroups" class="groups-status-container">
            <v-progress-circular indeterminate color="primary" size="32" />
            <span>Loading past groups...</span>
          </div>

          <div v-else-if="pastGroups.length === 0" class="empty-groups-modal">
            <v-icon icon="mdi-history" size="48" color="primary" />
            <p>No past groups yet. Completed challenges will appear here once they end.</p>
          </div>

          <div v-else class="modal-groups-list">
            <v-card
                v-for="group in pastGroups"
                :key="'past-' + (group.id || group.name)"
                class="modal-group-card past-group-card clickable-group-card"
                rounded="xl"
                elevation="0"
                @click="navigateToGroup(group); pastGroupsOpen = false"
            >
              <div class="modal-group-header">
                <div>
                  <h3 class="modal-group-title">{{ group.name }}</h3>
                  <span class="modal-group-type">{{ formatGroupType(group.type) }}</span>
                </div>
                <v-chip size="small" color="default" variant="tonal" prepend-icon="mdi-check-circle-outline">
                  {{ group.endedDateLabel ? `Ended ${group.endedDateLabel}` : 'Completed' }}
                </v-chip>
              </div>

              <div class="progress-labels">
                <span>{{ group.total }}/{{ group.total }} days</span>
                <strong>100%</strong>
              </div>

              <v-progress-linear
                  :model-value="100"
                  color="secondary"
                  height="9"
                  rounded
              />
            </v-card>
          </div>
        </v-card-text>

        <v-divider class="dialog-divider" />

        <v-card-actions class="dialog-actions">
          <v-spacer />
          <v-btn variant="text" @click="pastGroupsOpen = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Join Group Dialog -->
    <v-dialog v-model="joinGroupOpen" max-width="480">
      <v-card class="dialog-card" rounded="xl">
        <v-card-title class="dialog-header">
          <div class="d-flex align-center gap-2">
            <v-icon icon="mdi-account-plus-outline" color="primary" class="mr-2" />
            <span>Join a Group</span>
          </div>
          <v-btn icon="mdi-close" variant="text" size="small" @click="joinGroupOpen = false" />
        </v-card-title>

        <v-divider class="dialog-divider" />

        <v-card-text class="pa-6">
          <p class="muted-text mb-4">
            Enter the group's Join Code or Group ID to connect with your community.
          </p>

          <v-alert
              v-if="joinErrorMessage"
              type="error"
              variant="tonal"
              density="compact"
              class="mb-4"
          >
            {{ joinErrorMessage }}
          </v-alert>

          <v-text-field
              v-model="joinCodeInput"
              label="Group Join Code or ID"
              placeholder="e.g. 5f9f8a22-64aa-49d3-970d-75213fab4061 or JOIN12"
              prepend-inner-icon="mdi-key-outline"
              variant="outlined"
              :disabled="isJoining"
              autofocus
              @keyup.enter="handleJoinGroup"
          />
        </v-card-text>

        <v-divider class="dialog-divider" />

        <v-card-actions class="dialog-actions">
          <v-btn variant="text" :disabled="isJoining" @click="joinGroupOpen = false">Cancel</v-btn>
          <v-spacer />
          <v-btn
              color="primary"
              variant="flat"
              :loading="isJoining"
              @click="handleJoinGroup"
          >
            Join Group
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Create Group Dialog -->
    <v-dialog v-model="createGroupOpen" max-width="520">
      <v-card class="dialog-card" rounded="xl">
        <v-card-title class="dialog-header">
          <div class="d-flex align-center gap-2">
            <v-icon icon="mdi-plus-circle-outline" color="primary" class="mr-2" />
            <span>Create New Group</span>
          </div>
          <v-btn icon="mdi-close" variant="text" size="small" @click="createGroupOpen = false" />
        </v-card-title>

        <v-divider class="dialog-divider" />

        <v-card-text class="pa-6">
          <p class="muted-text mb-4">
            Configure your group challenge details to start competing and tracking workouts together.
          </p>

          <v-alert
              v-if="createErrorMessage"
              type="error"
              variant="tonal"
              density="compact"
              class="mb-4"
          >
            {{ createErrorMessage }}
          </v-alert>

          <v-form @submit.prevent="handleCreateGroup">
            <v-text-field
                v-model="newGroupData.groupName"
                label="Group Name"
                placeholder="e.g. Morning Warriors"
                prepend-inner-icon="mdi-account-group"
                variant="outlined"
                class="mb-3"
                :disabled="isCreating"
                required
            />

            <v-text-field
                v-model="newGroupData.dayLength"
                label="Day Length"
                placeholder="e.g. 14"
                type="number"
                prepend-inner-icon="mdi-calendar-range"
                variant="outlined"
                class="mb-3"
                :disabled="isCreating"
                suffix="days"
                required
            />

            <v-select
                v-model="newGroupData.groupType"
                :items="groupTypeOptions"
                item-title="title"
                item-value="value"
                label="Group Type"
                prepend-inner-icon="mdi-dumbbell"
                variant="outlined"
                class="mb-3"
                :disabled="isCreating"
                required
            />

            <v-select
                v-model="newGroupData.scoringPreference"
                :items="scoringPreferenceOptions"
                item-title="title"
                item-value="value"
                label="Scoring Preference"
                prepend-inner-icon="mdi-trophy-outline"
                variant="outlined"
                class="mb-1"
                :disabled="isCreating"
                required
            />
          </v-form>
        </v-card-text>

        <v-divider class="dialog-divider" />

        <v-card-actions class="dialog-actions">
          <v-btn variant="text" :disabled="isCreating" @click="createGroupOpen = false">Cancel</v-btn>
          <v-spacer />
          <v-btn
              color="primary"
              variant="flat"
              :loading="isCreating"
              @click="handleCreateGroup"
          >
            Create Group
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Post-Workout Saved Toast -->
    <v-snackbar
        v-model="savedWorkoutSnackbar"
        timeout="4000"
        color="success"
        rounded="lg"
        location="top"
    >
      <div class="d-flex align-center">
        <v-icon icon="mdi-check-circle" start />
        <span>{{ savedWorkoutMessage }}</span>
      </div>
    </v-snackbar>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  userApi,
  groupApi,
  workoutApi,
  type WorkoutStatsResponse,
  type UserTrophyResponse,
} from '@/Services/API'
import { useGroupStore } from '@/stores/groupStore'
import { formatGroupType } from '@/utils/groupLabels'

const route = useRoute()
const router = useRouter()
const groupStore = useGroupStore()

const savedWorkoutSnackbar = ref(false)
const savedWorkoutMessage = ref('')

interface GroupDisplay {
  id: string
  name: string
  type: string
  createdById: string
  daysLeft: number
  done: number
  total: number
  isEnded: boolean
  endedDateLabel: string
}

const groups = ref<GroupDisplay[]>([])
const isLoadingGroups = ref(false)
const groupsError = ref('')
const currentUsername = ref('')
const currentUserId = ref('')

const activeGroups = computed(() => groups.value.filter((g) => !g.isEnded))
const pastGroups = computed(() => groups.value.filter((g) => g.isEnded))

// Earned trophies state
const earnedTrophies = ref<UserTrophyResponse[]>([])
const trophyDetailOpen = ref(false)
const selectedTrophy = ref<UserTrophyResponse | null>(null)

function openTrophyDetails(trophy: UserTrophyResponse) {
  selectedTrophy.value = trophy
  trophyDetailOpen.value = true
}

function formatTrophyDate(isoDate: string): string {
  if (!isoDate) return ''
  const d = new Date(isoDate)
  if (isNaN(d.getTime())) return ''
  return d.toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' })
}

// Weekly workout stats state
const recentWorkouts = ref<WorkoutStatsResponse[]>([])
const isLoadingStats = ref(false)

const joinGroupOpen = ref(false)
const joinCodeInput = ref('')
const isJoining = ref(false)
const joinErrorMessage = ref('')

const createGroupOpen = ref(false)
const isCreating = ref(false)
const createErrorMessage = ref('')

const newGroupData = ref({
  groupName: '',
  dayLength: '14',
  groupType: 'GENERAL_FITNESS',
  scoringPreference: 'BALANCED',
})

const groupTypeOptions = [
  { title: 'General Fitness', value: 'GENERAL_FITNESS' },
  { title: 'Strength Training', value: 'STRENGTH_TRAINING' },
  { title: 'Cardio & Endurance', value: 'CARDIO_ENDURANCE' },
]

const scoringPreferenceOptions = [
  { title: 'Balanced', value: 'BALANCED' },
  { title: 'Total Weight', value: 'TOTAL_WEIGHT' },
  { title: 'Progressive Overload', value: 'PROGRESSIVE_OVERLOAD' },
  { title: 'Time Spent', value: 'TIME_SPENT' },
]

const userInitial = computed(() => {
  return currentUsername.value ? currentUsername.value.charAt(0).toUpperCase() : 'M'
})

// Computed weekly workout metrics from last 7 days
const totalTonnage = computed(() => {
  return recentWorkouts.value.reduce((sum, w) => sum + (Number(w.totalVolume) || 0), 0)
})

const totalSessions = computed(() => {
  return recentWorkouts.value.length
})

const formattedTotalTime = computed(() => {
  const totalSec = recentWorkouts.value.reduce((sum, w) => sum + (Number(w.durationSeconds) || 0), 0)
  const hrs = Math.floor(totalSec / 3600)
  const mins = Math.floor((totalSec % 3600) / 60)

  if (hrs > 0) {
    return `${hrs}h ${mins}m`
  }
  return `${mins}m`
})

const activeDaysCount = computed(() => {
  const uniqueDays = new Set<string>()
  for (const w of recentWorkouts.value) {
    if (w.startTime) {
      const dateObj = new Date(w.startTime)
      if (!isNaN(dateObj.getTime())) {
        uniqueDays.add(dateObj.toDateString())
      }
    }
  }
  return Math.min(7, uniqueDays.size)
})

const consistencyPercent = computed(() => {
  return Math.round((activeDaysCount.value / 7) * 100)
})

const weeklyStats = computed(() => [
  { label: 'Tonnage', value: `${totalTonnage.value.toLocaleString()} lbs`, icon: 'mdi-dumbbell' },
  { label: 'Sessions', value: String(totalSessions.value), icon: 'mdi-calendar-outline' },
  { label: 'Time', value: formattedTotalTime.value, icon: 'mdi-clock-outline' },
])

function calculateDaysLeft(endTimestamp?: string, dayLength?: string): number {
  if (endTimestamp) {
    const end = new Date(endTimestamp).getTime()
    const now = Date.now()
    if (!isNaN(end)) {
      const diffDays = Math.ceil((end - now) / (1000 * 60 * 60 * 24))
      return diffDays > 0 ? diffDays : 0
    }
  }
  const parsed = parseInt(dayLength || '', 10)
  return !isNaN(parsed) && parsed > 0 ? parsed : 0
}

function checkIsGroupEnded(g: any, daysLeft: number): boolean {
  const activeFlag = g.activeStatus ?? g.ActiveStatus
  if (activeFlag === false) {
    return true
  }
  const endTs = g.endTimestamp ?? g.EndTimestamp
  if (endTs) {
    const endMs = new Date(endTs).getTime()
    if (!isNaN(endMs) && endMs <= Date.now()) {
      return true
    }
  }
  return daysLeft <= 0
}

function formatEndedDate(endTimestamp?: string): string {
  if (!endTimestamp) return ''
  const date = new Date(endTimestamp)
  if (isNaN(date.getTime())) return ''
  return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric' })
}

function generateJoinCode(): string {
  const chars = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789'
  let result = ''
  for (let i = 0; i < 6; i++) {
    result += chars.charAt(Math.floor(Math.random() * chars.length))
  }
  return result
}

function navigateToGroup(group: GroupDisplay) {
  groupStore.setSelectedGroup({
    groupId: group.id,
    groupName: group.name,
    groupType: group.type,
    createdById: group.createdById,
    dayLength: String(group.total),
    daysLeft: group.daysLeft,
    total: group.total,
  })

  router.push({
    path: '/groupworkout',
    query: {
      groupId: group.id,
    },
  })
}

async function handleJoinGroup() {
  const code = joinCodeInput.value.trim()
  if (!code) {
    joinErrorMessage.value = 'Please enter a join code or group ID.'
    return
  }

  const userId = currentUserId.value || localStorage.getItem('userId')
  if (!userId) {
    joinErrorMessage.value = 'You must be signed in to join a group.'
    return
  }

  try {
    isJoining.value = true
    joinErrorMessage.value = ''

    const isGuid = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(code)
    const payload = {
      userId,
      ...(isGuid ? { groupId: code } : { joinCode: code }),
    }

    const res = await groupApi.addUser(payload)

    joinGroupOpen.value = false
    joinCodeInput.value = ''
    await fetchUserGroups()

    const resolvedGroupId = res?.groupId || (isGuid ? code : '')
    if (resolvedGroupId) {
      groupStore.setSelectedGroup({
        groupId: resolvedGroupId,
        groupName: res?.groupName,
      })
    }

    router.push({
      path: '/groupworkout',
      query: {
        ...(resolvedGroupId ? { groupId: resolvedGroupId } : {}),
      },
    })
  } catch (err: any) {
    console.error('Failed to join group:', err)
    joinErrorMessage.value = err.message || 'Failed to join group. Verify the code and try again.'
  } finally {
    isJoining.value = false
  }
}

async function handleCreateGroup() {
  if (!newGroupData.value.groupName.trim()) {
    createErrorMessage.value = 'Please enter a group name.'
    return
  }
  const parsedDays = parseInt(newGroupData.value.dayLength, 10)
  if (isNaN(parsedDays) || parsedDays <= 0) {
    createErrorMessage.value = 'Please enter a valid day length (at least 1 day).'
    return
  }
  if (!newGroupData.value.groupType) {
    createErrorMessage.value = 'Please select a group type.'
    return
  }
  if (!newGroupData.value.scoringPreference) {
    createErrorMessage.value = 'Please select a scoring preference.'
    return
  }

  const userId = currentUserId.value || localStorage.getItem('userId')
  if (!userId) {
    createErrorMessage.value = 'You must be signed in to create a group.'
    return
  }

  try {
    isCreating.value = true
    createErrorMessage.value = ''

    const startDate = new Date()
    const endDate = new Date(startDate.getTime() + parsedDays * 24 * 60 * 60 * 1000)
    const joinCode = generateJoinCode()

    const createdGroup = await groupApi.createGroup({
      groupName: newGroupData.value.groupName.trim(),
      dayLength: String(parsedDays),
      startTimestamp: startDate.toISOString(),
      endTimestamp: endDate.toISOString(),
      joinCode,
      scoringPreference: newGroupData.value.scoringPreference,
      createdById: userId,
      groupType: newGroupData.value.groupType,
    })

    const createdGroupId = createdGroup.groupId

    createGroupOpen.value = false
    await fetchUserGroups()

    groupStore.setSelectedGroup({
      groupId: createdGroupId,
      groupName: createdGroup.groupName || newGroupData.value.groupName,
      groupType: createdGroup.groupType || newGroupData.value.groupType,
      createdById: createdGroup.createdById || userId,
      dayLength: String(parsedDays),
      scoringPreference: createdGroup.scoringPreference || newGroupData.value.scoringPreference,
      joinCode: createdGroup.joinCode || joinCode,
      daysLeft: parsedDays,
      total: parsedDays,
    })

    newGroupData.value = {
      groupName: '',
      dayLength: '14',
      groupType: 'GENERAL_FITNESS',
      scoringPreference: 'BALANCED',
    }

    router.push({
      path: '/groupworkout',
      query: {
        groupId: createdGroupId,
      },
    })
  } catch (err: any) {
    console.error('Failed to create group:', err)
    createErrorMessage.value = err.message || 'Failed to create group. Please try again.'
  } finally {
    isCreating.value = false
  }
}

async function fetchUserGroups() {
  const userId = localStorage.getItem('userId')
  currentUserId.value = userId || ''
  currentUsername.value = localStorage.getItem('username') || ''

  if (!userId) {
    groups.value = []
    return
  }

  try {
    isLoadingGroups.value = true
    groupsError.value = ''

    const response = await userApi.getUserGroups(userId)
    if (Array.isArray(response)) {
      groups.value = response.map((g: any) => {
        const dayLengthVal = g.dayLength ?? g.DayLength
        const endTimestampVal = g.endTimestamp ?? g.EndTimestamp
        const parsedDayLength = parseInt(dayLengthVal, 10)
        const totalDays = !isNaN(parsedDayLength) && parsedDayLength > 0 ? parsedDayLength : 10
        const daysLeft = calculateDaysLeft(endTimestampVal, dayLengthVal)
        const isEnded = checkIsGroupEnded(g, daysLeft)
        return {
          id: g.groupId ?? g.GroupId,
          name: g.groupName ?? g.GroupName,
          type: (g.groupType ?? g.GroupType) || 'General group',
          createdById: g.createdById ?? g.CreatedById,
          daysLeft,
          done: isEnded ? totalDays : Math.max(0, Math.min(totalDays, totalDays - daysLeft)),
          total: totalDays,
          isEnded,
          endedDateLabel: formatEndedDate(endTimestampVal),
        }
      })
    } else {
      groups.value = []
    }
  } catch (err: any) {
    console.error('Failed to fetch user groups:', err)
    groupsError.value = err.message || 'Failed to load groups.'
  } finally {
    isLoadingGroups.value = false
  }
}

async function fetchWeeklyStats() {
  const userId = localStorage.getItem('userId')
  if (!userId) {
    recentWorkouts.value = []
    return
  }

  try {
    isLoadingStats.value = true
    const data = await workoutApi.getWorkoutStats(userId)
    recentWorkouts.value = Array.isArray(data) ? data : []
  } catch (err) {
    console.error('Failed to fetch weekly workout stats:', err)
    recentWorkouts.value = []
  } finally {
    isLoadingStats.value = false
  }
}

async function fetchUserTrophies() {
  const userId = localStorage.getItem('userId')
  if (!userId) {
    earnedTrophies.value = []
    return
  }

  try {
    const data = await userApi.getUserTrophies(userId)
    earnedTrophies.value = Array.isArray(data) ? data : []
  } catch (err) {
    console.warn('Failed to fetch user trophies:', err)
    earnedTrophies.value = []
  }
}

onMounted(() => {
  if (typeof route.query.savedToast === 'string' && route.query.savedToast) {
    savedWorkoutMessage.value = route.query.savedToast
    savedWorkoutSnackbar.value = true
    const { savedToast, ...cleanQuery } = route.query
    router.replace({ query: cleanQuery })
  }

  fetchUserGroups()
  fetchWeeklyStats()
  fetchUserTrophies()
})

const seeAllGroupsOpen = ref(false)
const pastGroupsOpen = ref(false)
</script>

<style scoped>
.dashboard-page {
  min-height: 100%;
  padding-bottom: 104px;
  background: #041020;
  color: #f7fbff;
}

.dashboard-header {
  padding: 20px clamp(20px, 5vw, 56px);
  border-bottom: 1px solid rgba(126, 170, 205, 0.14);
  background: radial-gradient(circle at 0% 0%, rgba(0, 207, 255, 0.08), transparent 45%), #041020;
}

.header-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  width: min(100%, 1088px);
  margin: 0 auto;
}

.profile-link {
  display: inline-flex;
  flex-shrink: 0;
  border-radius: 50%;
  text-decoration: none;
}

.profile-link:focus-visible {
  outline: 2px solid #00d5ff;
  outline-offset: 4px;
}

.top-nav {
  display: flex;
  justify-content: center;
  flex-wrap: wrap;
  color: #8aabc6;
}

.brand-block {
  display: flex;
  align-items: center;
  gap: 16px;
  min-width: 0;
}

.brand-text {
  display: flex;
  flex-direction: column;
  gap: 2px;
  min-width: 0;
}

.brand-eyebrow {
  color: #00cfff;
  font-size: 0.72rem;
  font-weight: 800;
  letter-spacing: 0.16em;
}

.brand-block h1 {
  margin: 0;
  font-size: clamp(1.2rem, 3vw, 1.65rem);
  font-weight: 800;
  line-height: 1.2;
}

.user-avatar {
  background: linear-gradient(135deg, #00cfff, #328aff);
  color: white;
  font-size: 1.45rem;
  font-weight: 800;
  cursor: pointer;
  box-shadow: 0 4px 16px rgba(0, 207, 255, 0.25);
  transition: transform 0.2s ease;
}

.user-avatar:hover {
  transform: scale(1.04);
}

.header-workout-btn {
  font-weight: 700;
  letter-spacing: 0.02em;
  text-transform: none;
  padding: 0 20px;
  height: 42px;
  box-shadow: 0 4px 16px rgba(0, 207, 255, 0.22);
}

.dashboard-content {
  width: min(100%, 1200px);
  margin: 0 auto;
}

.groups-section {
  margin: 28px clamp(20px, 5vw, 56px) 0;
  padding: 26px clamp(20px, 3vw, 32px) 28px;
  border: 1px solid rgba(0, 207, 255, 0.22);
  border-radius: 28px;
  background:
      radial-gradient(circle at 10% 20%, rgba(0, 207, 255, 0.09), transparent 35%),
      #092044;
}

.section-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;
  margin-bottom: 18px;
}

.groups-header-actions {
  display: flex;
  align-items: center;
  gap: 10px;
  flex-wrap: wrap;
}

.group-header-btn {
  font-weight: 700;
  letter-spacing: 0.02em;
  text-transform: none;
}

.clickable-group-card {
  cursor: pointer;
  transition: transform 0.2s ease, border-color 0.2s ease, box-shadow 0.2s ease;
}

.clickable-group-card:hover {
  transform: translateY(-3px);
  border-color: #00d5ff;
  box-shadow: 0 8px 24px rgba(0, 207, 255, 0.2);
}

.section-heading h2 {
  margin: 0;
  font-size: clamp(1.45rem, 4vw, 1.8rem);
}

.see-all {
  color: #00d5ff;
  font-weight: 700;
}

.groups-status-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 12px;
  min-height: 160px;
  padding: 24px 16px;
  text-align: center;
  color: #8aabc6;
}

.group-scroll {
  display: flex;
  gap: 18px;
  overflow-x: auto;
  padding: 4px 0 6px;
  scrollbar-width: thin;
}

.group-card {
  display: flex;
  width: 300px;
  min-width: 300px;
  max-width: 300px;
  min-height: 235px;
  flex-shrink: 0;
  flex-direction: column;
  padding: 22px;
  border: 1px solid rgba(0, 207, 255, 0.25);
  background: #061429;
  color: #f7fbff;
}

.group-card h3 {
  margin: 0;
  font-size: 1.25rem;
  line-height: 1.3;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.group-type {
  margin: 6px 0 18px;
  color: #8aabc6;
  font-weight: 600;
}

.days-left {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: auto 0 18px;
  color: #00d5ff;
  font-weight: 700;
}

.progress-labels {
  display: flex;
  justify-content: space-between;
  margin-bottom: 10px;
  color: #8aabc6;
  font-weight: 600;
}

.progress-labels strong {
  color: white;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 0;
  margin: 34px clamp(20px, 5vw, 56px);
  overflow: hidden;
  border: 1px solid rgba(126, 170, 205, 0.18);
  border-radius: 28px;
  background: #07172b;
}

.stat-card {
  display: flex;
  min-height: 190px;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  border-right: 1px solid rgba(126, 170, 205, 0.16);
  border-radius: 0;
  background: transparent;
  color: #f7fbff;
}

.stat-card:last-child {
  border-right: 0;
}

.stat-icon {
  color: #00cfff;
}

.stat-label {
  color: #8aabc6;
  font-weight: 600;
}

.stat-value {
  font-size: clamp(1rem, 2.5vw, 1.5rem);
}

.consistency-card {
  gap: 8px;
}

.trophy-section {
  margin: 0 clamp(20px, 5vw, 56px);
  padding: 30px 0;
  border-top: 1px solid rgba(126, 170, 205, 0.16);
}

.trophy-row {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 24px;
}

.trophy-item {
  display: flex;
  min-width: 112px;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  text-align: center;
}

.clickable-trophy {
  cursor: pointer;
  transition: transform 0.2s ease;
}

.clickable-trophy:hover {
  transform: translateY(-3px);
}

.trophy-icon {
  display: grid;
  width: 94px;
  height: 94px;
  place-items: center;
  border: 3px solid rgba(0, 207, 255, 0.48);
  border-radius: 50%;
  background: #071a32;
  font-size: 2.2rem;
}

.earned-champion {
  border-color: rgba(255, 215, 64, 0.75);
  box-shadow: 0 0 18px rgba(255, 215, 64, 0.18);
}

.trophy-group-sub {
  font-size: 0.78rem;
  color: #8aabc6;
  max-width: 116px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.start-session {
  display: inline-flex;
  align-items: center;
  align-self: center;
  height: 58px !important;
  min-height: 58px;
  padding: 6px 22px 6px 8px !important;
  border-radius: 9999px !important;
  border: 1px solid rgba(0, 207, 255, 0.3) !important;
  background: #081a33 !important;
  color: #f7fbff;
  font-weight: 700;
  text-transform: none;
  letter-spacing: normal;
  margin-left: auto;
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.3);
  transition: transform 0.2s ease, border-color 0.2s ease, box-shadow 0.2s ease;
}

.start-session:hover {
  transform: translateY(-2px);
  border-color: #00d5ff !important;
  box-shadow: 0 6px 20px rgba(0, 207, 255, 0.3);
}

.start-session :deep(.v-btn__content) {
  display: flex;
  flex-direction: row;
  align-items: center;
  gap: 12px;
  white-space: nowrap;
}

.plus-circle {
  display: grid;
  width: 44px;
  height: 44px;
  place-items: center;
  border-radius: 50%;
  background: linear-gradient(135deg, #00cfff, #328aff);
  color: #ffffff;
  flex-shrink: 0;
}

.start-session-text {
  font-size: 1.05rem;
  font-weight: 700;
  color: #f7fbff;
  letter-spacing: 0.01em;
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
  min-width: 70px;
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

.dialog-card {
  background: #08172a;
  color: #f7fbff;
}

.all-groups-dialog {
  max-height: 85vh;
  display: flex;
  flex-direction: column;
}

.dialog-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 18px 24px 14px;
  font-size: 1.25rem;
  font-weight: 700;
}

.dialog-divider {
  border-color: rgba(126, 170, 205, 0.16) !important;
}

.dialog-scroll-content {
  padding: 18px 24px;
  max-height: 58vh;
  overflow-y: auto;
}

.empty-groups-modal {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 36px 16px;
  text-align: center;
  color: #8aabc6;
}

.modal-groups-list {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.modal-group-card {
  padding: 18px;
  background: #061429;
  border: 1px solid rgba(0, 207, 255, 0.25);
  color: #f7fbff;
}

.past-group-card {
  border-color: rgba(126, 170, 205, 0.22);
  opacity: 0.9;
}

.modal-group-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
}

.modal-group-title {
  margin: 0;
  font-size: 1.2rem;
  font-weight: 700;
  color: #f7fbff;
}

.modal-group-type {
  display: inline-block;
  margin-top: 4px;
  font-size: 0.85rem;
  color: #8aabc6;
  font-weight: 600;
}

.modal-group-days {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 0.9rem;
  font-weight: 700;
  color: #00d5ff;
  white-space: nowrap;
}

.dialog-actions {
  padding: 12px 20px;
}

.muted-text {
  color: #8aabc6;
}

@media (max-width: 760px) {
  .header-inner {
    flex-wrap: wrap;
    gap: 12px;
  }

  .top-nav {
    order: 1;
    width: 100%;
    justify-content: space-around;
  }

  .group-card {
    width: 265px;
    min-width: 265px;
    max-width: 265px;
  }

  .stats-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    border-radius: 22px;
  }

  .stat-card {
    min-height: 150px;
    border-bottom: 1px solid rgba(126, 170, 205, 0.16);
  }

  .stat-card:nth-child(2) {
    border-right: 0;
  }

  .stat-card:nth-child(3),
  .stat-card:nth-child(4) {
    border-bottom: 0;
  }

  .trophy-row {
    flex-wrap: wrap;
    justify-content: center;
  }

  .start-session {
    margin: 12px auto 0;
  }
}

@media (max-width: 420px) {
  .brand-block {
    gap: 12px;
  }

  .brand-block h1 {
    font-size: 1.15rem;
  }

  .user-avatar {
    width: 48px !important;
    height: 48px !important;
    font-size: 1.25rem;
  }

  .trophy-item {
    min-width: 90px;
    font-size: 0.85rem;
  }

  .trophy-icon {
    width: 76px;
    height: 76px;
  }
}
</style>