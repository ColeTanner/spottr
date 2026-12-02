<template>
  <main class="group-page">
    <header class="page-header">
      <v-btn class="back-button" icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>

      <div class="header-titles">
        <p class="eyebrow">SPOTTR COMMUNITY</p>
        <h1 class="group-page-title">{{ displayGroupName }}</h1>
      </div>
      <v-spacer />
      <v-btn
        v-if="isGroupCreator"
        class="delete-group-button"
        color="error"
        variant="tonal"
        prepend-icon="mdi-trash-can-outline"
        @click="deleteDialogOpen = true"
      >
        Delete group
      </v-btn>
    </header>

    <DeleteGroupDialog
      v-if="deleteDialogOpen && isGroupCreator && groupStore.currentGroup?.groupId"
      :key="groupStore.currentGroup.groupId"
      :group-id="groupStore.currentGroup.groupId"
      :group-name="displayGroupName"
      @close="deleteDialogOpen = false"
      @deleted="onGroupDeleted"
    />

    <section class="group-content">
      <v-card class="panel group-overview" rounded="xl" elevation="0">
        <div class="overview-top">
          <div>
            <p class="eyebrow">{{ formatGroupType(displayGroupType) }}</p>
            <h2>Challenge Overview</h2>
            <p class="muted">{{ formatGroupType(displayGroupType) }} · {{ memberCountText }}</p>
          </div>

          <div class="group-badge">
            <v-icon icon="mdi-account-group-outline" size="34" />
          </div>
        </div>

        <div class="group-metadata-chips mb-4">
          <v-chip size="small" color="primary" variant="tonal" prepend-icon="mdi-trophy-outline">
            Scoring: {{ formatScoringPreference(displayScoringPreference) }}
          </v-chip>
          <v-chip size="small" color="primary" variant="tonal" prepend-icon="mdi-calendar-range">
            {{ displayDayLength }} days challenge
          </v-chip>
          <v-chip
              v-if="displayJoinCode"
              size="small"
              color="secondary"
              variant="flat"
              prepend-icon="mdi-key-outline"
              class="join-code-chip"
              @click="copyJoinCode"
          >
            Code: {{ displayJoinCode }}
            <v-icon end icon="mdi-content-copy" size="14" class="ml-1" />
          </v-chip>
        </div>

        <div class="challenge-row">
          <span>Challenge progress</span>
          <strong>{{ progressCompleted }} of {{ progressTotal }} days</strong>
        </div>

        <v-progress-linear
            :model-value="progressPercent"
            color="primary"
            height="10"
            rounded
        />

        <div class="overview-bottom">
          <span><v-icon icon="mdi-clock-outline" size="18" /> {{ displayDaysLeft }} {{ displayDaysLeft === 1 ? 'day' : 'days' }} left</span>
          <span>{{ Math.round(progressPercent) }}% complete</span>
        </div>

        <v-btn class="start-button" color="primary" size="large" @click="router.push('/workout')">
          <v-icon icon="mdi-dumbbell" start />
          Record workout
        </v-btn>
      </v-card>

      <v-card class="panel" rounded="xl" elevation="0">
        <div class="section-title">
          <div>
            <p class="eyebrow">CHALLENGE STANDINGS</p>
            <h2>Group leaderboard</h2>
          </div>

          <v-icon icon="mdi-trophy-outline" color="primary" size="28" />
        </div>

        <div v-if="isLoadingLeaderboard" class="d-flex justify-center pa-6">
          <v-progress-circular indeterminate color="primary" size="28" />
        </div>

        <div v-else-if="leaderboardMembers.length === 0" class="muted pa-2">
          No members in this group yet.
        </div>

        <div v-else class="member-list">
          <div
              v-for="member in leaderboardMembers"
              :key="member.userId || member.name"
              class="member-row"
              :class="{ 'is-current-user': member.userId === currentUserId }"
          >
            <div class="member-rank" :class="{ 'top-rank': member.rank === 1 }">
              {{ member.rank }}
            </div>
            <v-avatar class="member-avatar" size="44">
              {{ member.initials }}
            </v-avatar>

            <div class="member-info">
              <strong>
                {{ member.name }}
                <span v-if="member.userId === currentUserId" class="you-badge">(You)</span>
              </strong>
              <span>
                {{ member.workouts }} {{ member.workouts === 1 ? 'workout' : 'workouts' }}
                <template v-if="member.workouts > 0">
                  · {{ member.totalVolume.toLocaleString() }} lbs · {{ member.totalMinutes }}m
                  <template v-if="member.prCount > 0">
                    · {{ member.prCount }} {{ member.prCount === 1 ? 'PR' : 'PRs' }}
                  </template>
                </template>
              </span>
            </div>

            <strong class="member-score">{{ member.points.toLocaleString() }} pts</strong>
          </div>
        </div>
      </v-card>

      <!-- Recent Group Workouts Feed -->
      <v-card class="panel" rounded="xl" elevation="0">
        <div class="section-title">
          <div>
            <p class="eyebrow">RECENT ACTIVITY</p>
            <h2>Past group workouts</h2>
          </div>

          <v-icon icon="mdi-history" color="primary" size="28" />
        </div>

        <div v-if="isLoadingRecentWorkouts" class="d-flex justify-center pa-6">
          <v-progress-circular indeterminate color="primary" size="28" />
        </div>

        <div v-else-if="recentGroupWorkouts.length === 0" class="muted">
          No workouts have been shared to this group yet. Finish a workout to get the board moving!
        </div>

        <div v-else class="workout-feed-list">
          <div
              v-for="item in recentGroupWorkouts"
              :key="item.workoutId"
              class="feed-workout-card"
          >
            <div class="feed-card-header">
              <div class="feed-user-block">
                <v-avatar class="member-avatar" size="38">
                  {{ item.username ? item.username.substring(0, 2).toUpperCase() : 'A' }}
                </v-avatar>
                <div>
                  <strong>
                    {{ item.username }}
                    <span v-if="item.userId === currentUserId" class="you-badge">(You)</span>
                  </strong>
                  <span class="feed-timestamp">{{ formatRelativeTime(item.sharedAt || item.startTime) }}</span>
                </div>
              </div>

              <div class="feed-right-meta">
                <div class="feed-summary-badges">
                  <span class="feed-stat">{{ formatWorkoutDuration(item.durationSeconds) }}</span>
                  <template v-if="item.cardioEntries?.length">
                    <span class="feed-stat-sep">·</span>
                    <span class="feed-stat">{{ formatCardioDistance(item.cardioEntries) }}</span>
                  </template>
                  <template v-if="item.totalSets || !item.cardioEntries?.length">
                    <span class="feed-stat-sep">·</span>
                    <span class="feed-stat">{{ Number(item.totalVolume).toLocaleString() }} lbs</span>
                    <span class="feed-stat-sep">·</span>
                    <span class="feed-stat">{{ item.totalSets }} {{ item.totalSets === 1 ? 'set' : 'sets' }}</span>
                  </template>
                </div>

                <v-chip
                    size="small"
                    color="primary"
                    variant="flat"
                    class="feed-points-chip"
                >
                  +{{ (item.points ?? 0).toLocaleString() }} pts
                </v-chip>
              </div>
            </div>

            <div v-if="item.exercises?.length || item.cardioEntries?.length" class="feed-exercises-row">
              <v-chip
                  v-for="ex in item.exercises"
                  :key="ex.liftName"
                  size="small"
                  variant="tonal"
                  color="primary"
                  class="feed-lift-chip"
              >
                {{ ex.liftName }} · {{ ex.setsCount }} {{ ex.setsCount === 1 ? 'set' : 'sets' }}
                <span class="ml-1 opacity-80">({{ ex.topWeight }}×{{ ex.topReps }})</span>
              </v-chip>
              <v-chip
                  v-for="(entry, index) in item.cardioEntries"
                  :key="`cardio-${index}`"
                  size="small"
                  variant="tonal"
                  color="primary"
                  class="feed-lift-chip"
              >
                Cardio · {{ formatCardioEntry(entry) }}
              </v-chip>
            </div>
          </div>
        </div>
      </v-card>

      <v-card class="panel activity-panel" rounded="xl" elevation="0">
        <p class="eyebrow">SCORING BREAKDOWN</p>
        <h2>{{ formatScoringPreference(displayScoringPreference) }}</h2>
        <p class="muted">
          {{ scoringDescription }}
        </p>
      </v-card>
    </section>

    <v-snackbar v-model="copiedSnackbar" timeout="2000" color="primary" rounded="lg">
      Join code copied to clipboard!
    </v-snackbar>
  </main>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  groupApi,
  type GroupLeaderboardResponse,
  type GroupWorkoutFeedResponse,
} from '@/Services/API'
import DeleteGroupDialog from '@/components/DeleteGroupDialog.vue'
import { useGroupStore } from '@/stores/groupStore'
import { formatCardioEntry, formatCardioDistance } from '@/utils/cardio'
import { formatGroupType, formatScoringPreference } from '@/utils/groupLabels'

const router = useRouter()
const route = useRoute()
const groupStore = useGroupStore()

const copiedSnackbar = ref(false)
const currentUserId = ref(localStorage.getItem('userId') || '')
const deleteDialogOpen = ref(false)
const leaderboardData = ref<GroupLeaderboardResponse[]>([])
const isLoadingLeaderboard = ref(false)

const recentGroupWorkouts = ref<GroupWorkoutFeedResponse[]>([])
const isLoadingRecentWorkouts = ref(false)

const displayGroupName = computed(() => {
  return groupStore.currentGroup?.groupName || (route.query.groupName as string) || 'Group Challenge'
})

const displayGroupType = computed(() => {
  return groupStore.currentGroup?.groupType || (route.query.groupType as string) || 'Strength training'
})

const displayDayLength = computed(() => {
  return groupStore.currentGroup?.dayLength || (route.query.dayLength as string) || '14'
})

const displayScoringPreference = computed(() => {
  return groupStore.currentGroup?.scoringPreference || (route.query.scoringPreference as string) || 'BALANCED'
})

const scoringDescription = computed(() => {
  const pref = displayScoringPreference.value.toUpperCase().replace(/\s+/g, '_')
  switch (pref) {
    case 'TOTAL_WEIGHT':
      return 'Weighted 60% toward total tonnage lifted, 20% time spent, and 20% progressive overload PRs.'
    case 'TIME_SPENT':
      return 'Weighted 60% toward active workout duration, 20% total weight lifted, and 20% progressive overload PRs.'
    case 'PROGRESSIVE_OVERLOAD':
      return 'Weighted 60% toward beating prior lift records (estimated 1RM PRs), 20% total weight, and 20% time spent.'
    default:
      return 'Balanced scoring across total weight lifted (34%), active time spent (33%), and progressive overload PRs (33%).'
  }
})

const displayJoinCode = computed(() => {
  return groupStore.currentGroup?.joinCode || (route.query.joinCode as string) || ''
})

const displayDaysLeft = computed(() => {
  if (groupStore.currentGroup?.daysLeft !== undefined) {
    return groupStore.currentGroup.daysLeft
  }
  if (route.query.daysLeft) {
    const val = parseInt(route.query.daysLeft as string, 10)
    if (!isNaN(val)) return val
  }
  const parsed = parseInt(displayDayLength.value, 10)
  return !isNaN(parsed) && parsed > 0 ? parsed : 10
})

const progressTotal = computed(() => {
  if (groupStore.currentGroup?.total !== undefined && groupStore.currentGroup.total > 0) {
    return groupStore.currentGroup.total
  }
  if (route.query.total) {
    const val = parseInt(route.query.total as string, 10)
    if (!isNaN(val) && val > 0) return val
  }
  const parsed = parseInt(displayDayLength.value, 10)
  return !isNaN(parsed) && parsed > 0 ? parsed : 10
})

const progressCompleted = computed(() => {
  const days = displayDaysLeft.value
  const total = progressTotal.value
  return Math.max(0, Math.min(total, total - days))
})

const progressPercent = computed(() => {
  if (progressTotal.value <= 0) return 0
  return (progressCompleted.value / progressTotal.value) * 100
})

const isGroupCreator = computed(() => {
  const group = groupStore.currentGroup
  const routeGroupId = (route.query.groupId as string) || group?.groupId

  if (!group || !currentUserId.value || !routeGroupId) {
    return false
  }

  return group.groupId === routeGroupId && group.createdById === currentUserId.value
})

const liveMembers = computed(() => groupStore.currentMembers)

const memberCountText = computed(() => {
  const count = leaderboardData.value.length || liveMembers.value.length
  if (count > 0) {
    return `${count} ${count === 1 ? 'member' : 'members'}`
  }
  return 'Active community'
})

const leaderboardMembers = computed(() => {
  if (leaderboardData.value.length > 0) {
    return leaderboardData.value.map((m) => {
      const initials = m.username ? m.username.substring(0, 2).toUpperCase() : 'M'
      return {
        rank: m.rank,
        userId: m.userId,
        initials,
        name: m.username,
        workouts: m.workoutsCount,
        totalVolume: m.totalVolume,
        totalMinutes: m.totalMinutes,
        prCount: m.prCount,
        points: m.points,
      }
    })
  }

  return liveMembers.value.map((m, index) => {
    const initials = m.username ? m.username.substring(0, 2).toUpperCase() : 'M'
    return {
      rank: index + 1,
      userId: m.userId,
      initials,
      name: m.username,
      workouts: 0,
      totalVolume: 0,
      totalMinutes: 0,
      prCount: 0,
      points: 0,
    }
  })
})

function formatWorkoutDuration(seconds: number): string {
  const hrs = Math.floor(seconds / 3600)
  const mins = Math.floor((seconds % 3600) / 60)
  if (hrs > 0) return `${hrs}h ${mins}m`
  return mins > 0 ? `${mins}m` : `${seconds}s`
}

function formatRelativeTime(isoString: string): string {
  if (!isoString) return ''
  const timestamp = new Date(isoString).getTime()
  if (isNaN(timestamp)) return ''

  const diffSec = Math.max(0, Math.floor((Date.now() - timestamp) / 1000))
  if (diffSec < 60) return 'Just now'
  const diffMin = Math.floor(diffSec / 60)
  if (diffMin < 60) return `${diffMin}m ago`
  const diffHr = Math.floor(diffMin / 60)
  if (diffHr < 24) return `${diffHr}h ago`
  const diffDays = Math.floor(diffHr / 24)
  if (diffDays === 1) return 'Yesterday'
  if (diffDays < 7) return `${diffDays}d ago`

  return new Date(isoString).toLocaleDateString(undefined, { month: 'short', day: 'numeric' })
}

async function copyJoinCode() {
  const code = displayJoinCode.value
  if (!code) return

  if (navigator?.clipboard?.writeText) {
    try {
      await navigator.clipboard.writeText(code)
      copiedSnackbar.value = true
      return
    } catch (err) {
      console.warn('Clipboard API failed, falling back to execCommand:', err)
    }
  }

  try {
    const textArea = document.createElement('textarea')
    textArea.value = code
    textArea.style.position = 'fixed'
    textArea.style.left = '-999999px'
    textArea.style.top = '-999999px'
    textArea.setAttribute('readonly', '')
    document.body.appendChild(textArea)
    textArea.focus()
    textArea.select()
    textArea.setSelectionRange(0, 99999)

    const successful = document.execCommand('copy')
    document.body.removeChild(textArea)

    if (successful) {
      copiedSnackbar.value = true
    }
  } catch (err) {
    console.error('Fallback copy failed:', err)
  }
}

async function fetchLeaderboard(groupId: string) {
  isLoadingLeaderboard.value = true
  try {
    const data = await groupApi.getLeaderboard(groupId)
    leaderboardData.value = Array.isArray(data) ? data : []
  } catch (err) {
    console.warn('Failed to fetch group leaderboard:', err)
    leaderboardData.value = []
  } finally {
    isLoadingLeaderboard.value = false
  }
}

async function fetchRecentWorkouts(groupId: string) {
  isLoadingRecentWorkouts.value = true
  try {
    const data = await groupApi.getRecentWorkouts(groupId)
    recentGroupWorkouts.value = Array.isArray(data) ? data : []
  } catch (err) {
    console.warn('Failed to fetch recent group workouts:', err)
    recentGroupWorkouts.value = []
  } finally {
    isLoadingRecentWorkouts.value = false
  }
}

async function loadGroupDetails() {
  currentUserId.value = localStorage.getItem('userId') || ''
  const groupId = (route.query.groupId as string) || groupStore.currentGroup?.groupId || ''
  if (!groupId) return

  await Promise.all([
    groupStore.loadGroupById(groupId),
    fetchLeaderboard(groupId),
    fetchRecentWorkouts(groupId),
  ])
}

function onGroupDeleted(groupId: string) {
  deleteDialogOpen.value = false
  if (groupStore.currentGroup?.groupId === groupId) {
    groupStore.clearGroup()
    router.replace('/groups')
  }
}

onMounted(() => {
  loadGroupDetails()
})
</script>

<style scoped>
.group-metadata-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.join-code-chip {
  cursor: pointer;
  font-weight: 700;
  letter-spacing: 0.04em;
}

.group-page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) 48px;
  background: #041020;
  color: #f7fbff;
}

.page-header {
  display: flex;
  width: min(100%, 920px);
  align-items: center;
  gap: 16px;
  margin: 0 auto 28px;
}

.delete-group-button {
  flex-shrink: 0;
}

.header-titles {
  display: flex;
  flex-direction: column;
}

.page-header h1,
.panel h2 {
  margin: 0;
}

.group-page-title {
  font-size: clamp(1.8rem, 4vw, 2.3rem);
  font-weight: 800;
  letter-spacing: -0.01em;
  color: #f7fbff;
}

.back-button {
  color: #8aabc6;
}

.eyebrow {
  margin: 0 0 6px;
  color: #00cfff;
  font-size: 0.75rem;
  font-weight: 800;
  letter-spacing: 0.14em;
}

.group-content {
  display: grid;
  width: min(100%, 920px);
  gap: 20px;
  margin: 0 auto;
}

.panel {
  padding: clamp(20px, 4vw, 30px);
  border: 1px solid rgba(126, 170, 205, 0.18);
  background: #08172a;
  color: #f7fbff;
}

.overview-top,
.section-title {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 20px;
}

.overview-top h2,
.section-title h2,
.activity-panel h2 {
  font-size: 1.5rem;
}

.muted {
  color: #8aabc6;
  line-height: 1.6;
}

.group-badge {
  display: grid;
  width: 62px;
  height: 62px;
  flex-shrink: 0;
  place-items: center;
  border-radius: 18px;
  background: rgba(0, 207, 255, 0.12);
  color: #00cfff;
}

.challenge-row,
.overview-bottom {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  margin: 22px 0 10px;
}

.challenge-row {
  color: #8aabc6;
}

.challenge-row strong {
  color: #f7fbff;
}

.overview-bottom {
  margin: 12px 0 22px;
  color: #00cfff;
  font-weight: 700;
}

.overview-bottom span:first-child {
  display: flex;
  align-items: center;
  gap: 6px;
}

.start-button {
  color: #041020;
  font-weight: 800;
}

.section-title {
  align-items: center;
  margin-bottom: 16px;
}

.member-list {
  display: grid;
}

.member-row {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 14px 8px;
  border-top: 1px solid rgba(126, 170, 205, 0.14);
}

.member-row.is-current-user {
  background: rgba(0, 207, 255, 0.05);
  border-radius: 12px;
}

.member-rank {
  width: 24px;
  color: #8aabc6;
  font-weight: 800;
  text-align: center;
}

.member-rank.top-rank {
  color: #00cfff;
}

.member-avatar {
  background: #102847;
  color: #00cfff;
  font-weight: 700;
}

.member-info {
  display: grid;
  gap: 4px;
}

.you-badge {
  color: #00cfff;
  font-size: 0.85rem;
  font-weight: 600;
  margin-left: 4px;
}

.member-info span {
  color: #8aabc6;
  font-size: 0.88rem;
}

.member-score {
  margin-left: auto;
  color: #00cfff;
  font-size: 1.05rem;
}

/* Recent Group Workouts Feed */
.workout-feed-list {
  display: grid;
  gap: 12px;
}

.feed-workout-card {
  padding: 16px;
  border-radius: 14px;
  background: rgba(4, 16, 32, 0.65);
  border: 1px solid rgba(126, 170, 205, 0.16);
}

.feed-card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;
}

.feed-user-block {
  display: flex;
  align-items: center;
  gap: 12px;
}

.feed-user-block > div {
  display: grid;
  gap: 2px;
}

.feed-timestamp {
  color: #8aabc6;
  font-size: 0.8rem;
}

.feed-right-meta {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 12px;
}

.feed-summary-badges {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #8aabc6;
  font-size: 0.86rem;
  font-weight: 600;
}

.feed-stat-sep {
  opacity: 0.45;
}

.feed-points-chip {
  color: #041020 !important;
  font-weight: 800;
  letter-spacing: 0.02em;
}

.feed-exercises-row {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 12px;
  padding-top: 12px;
  border-top: 1px solid rgba(126, 170, 205, 0.12);
}

.feed-lift-chip {
  font-weight: 600;
}

.activity-panel {
  padding-top: 24px;
  padding-bottom: 24px;
}

@media (max-width: 480px) {
  .overview-top h2,
  .section-title h2,
  .activity-panel h2 {
    font-size: 1.25rem;
  }

  .member-row {
    gap: 8px;
  }

  .member-score {
    font-size: 0.9rem;
  }
}
</style>