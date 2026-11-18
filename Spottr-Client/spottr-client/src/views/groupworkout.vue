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
        @click="deleteDialogOpen = true; deleteError = ''"
      >
        Delete group
      </v-btn>
    </header>

    <v-dialog v-model="deleteDialogOpen" max-width="440">
      <v-card class="panel delete-dialog" rounded="xl">
        <v-card-title>Delete this group?</v-card-title>
        <v-card-text>
          <p class="mb-3">
            <strong>{{ displayGroupName }}</strong>, its memberships, and its group trophies will be permanently removed.
          </p>
          <v-alert v-if="deleteError" type="error" variant="tonal" density="compact">
            {{ deleteError }}
          </v-alert>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn variant="text" :disabled="isDeletingGroup" @click="deleteDialogOpen = false">Cancel</v-btn>
          <v-btn color="error" variant="flat" :loading="isDeletingGroup" @click="deleteCurrentGroup">
            Delete group
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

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
          <span>Weekly challenge</span>
          <strong>{{ progressCompleted }} of {{ progressTotal }} workouts</strong>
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
          Start group workout
        </v-btn>
      </v-card>

      <v-card class="panel" rounded="xl" elevation="0">
        <div class="section-title">
          <div>
            <p class="eyebrow">THIS WEEK</p>
            <h2>Group leaderboard</h2>
          </div>

          <v-icon icon="mdi-trophy-outline" color="primary" size="28" />
        </div>

        <div v-if="isLoadingMembers" class="d-flex justify-center pa-4">
          <v-progress-circular indeterminate color="primary" size="28" />
        </div>

        <div v-else class="member-list">
          <div v-for="member in leaderboardMembers" :key="member.name" class="member-row">
            <div class="member-rank">{{ member.rank }}</div>
            <v-avatar class="member-avatar" size="44">
              {{ member.initials }}
            </v-avatar>

            <div class="member-info">
              <strong>{{ member.name }}</strong>
              <span>{{ member.workouts }} workouts</span>
            </div>

            <strong class="member-score">{{ member.points }} pts</strong>
          </div>
        </div>
      </v-card>

      <v-card class="panel activity-panel" rounded="xl" elevation="0">
        <p class="eyebrow">RECENT ACTIVITY</p>
        <h2>Keep the group moving</h2>
        <p class="muted">
          Finish a workout to make progress on this challenge.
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
import { groupApi } from '@/Services/API'
import { useGroupStore } from '@/stores/groupStore'
import { formatGroupType, formatScoringPreference } from '@/utils/groupLabels'

const router = useRouter()
const route = useRoute()
const groupStore = useGroupStore()

const copiedSnackbar = ref(false)
const currentUserId = ref(localStorage.getItem('userId') || '')
const deleteDialogOpen = ref(false)
const isDeletingGroup = ref(false)
const deleteError = ref('')

const fallbackMembers = [
  { rank: 1, initials: 'JL', name: 'Jordan Lee', workouts: 5, points: 520 },
  { rank: 2, initials: 'AM', name: 'Alex Morgan', workouts: 4, points: 440 },
  { rank: 3, initials: 'MC', name: 'Morgan Chen', workouts: 3, points: 360 },
  { rank: 4, initials: 'GA', name: 'You', workouts: 2, points: 280 },
]

const displayGroupName = computed(() => {
  return groupStore.currentGroup?.groupName || (route.query.groupName as string) || 'Morning Warriors'
})

const displayGroupType = computed(() => {
  return groupStore.currentGroup?.groupType || (route.query.groupType as string) || 'Strength training'
})

const displayDayLength = computed(() => {
  return groupStore.currentGroup?.dayLength || (route.query.dayLength as string) || '14'
})

const displayScoringPreference = computed(() => {
  return groupStore.currentGroup?.scoringPreference || (route.query.scoringPreference as string) || 'POINTS'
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

const isLoadingMembers = computed(() => groupStore.isLoading)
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
  if (liveMembers.value.length > 0) {
    return `${liveMembers.value.length} ${liveMembers.value.length === 1 ? 'member' : 'members'}`
  }
  return 'Active community'
})

const leaderboardMembers = computed(() => {
  if (liveMembers.value.length > 0) {
    return liveMembers.value.map((m, index) => {
      const initials = m.username ? m.username.substring(0, 2).toUpperCase() : 'M'
      return {
        rank: index + 1,
        initials,
        name: m.username,
        workouts: Math.max(1, 6 - index),
        points: Math.max(100, (6 - index) * 110),
      }
    })
  }
  return fallbackMembers
})

async function copyJoinCode() {
  const code = displayJoinCode.value
  if (!code) return

  // 1. Try modern Clipboard API (works on HTTPS & localhost)
  if (navigator?.clipboard?.writeText) {
    try {
      await navigator.clipboard.writeText(code)
      copiedSnackbar.value = true
      return
    } catch (err) {
      console.warn('Clipboard API failed, falling back to execCommand:', err)
    }
  }

  // 2. Fallback for non-secure contexts (e.g. HTTP on local network / mobile)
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

async function loadGroupDetails() {
  currentUserId.value = localStorage.getItem('userId') || ''
  const groupId = (route.query.groupId as string) || groupStore.currentGroup?.groupId || ''
  if (!groupId) return

  await groupStore.loadGroupById(groupId)
}

async function deleteCurrentGroup() {
  const groupId = (route.query.groupId as string) || groupStore.currentGroup?.groupId || ''
  if (!groupId || !currentUserId.value || !isGroupCreator.value) {
    deleteError.value = 'Only the group creator can delete this group.'
    return
  }

  isDeletingGroup.value = true
  deleteError.value = ''
  try {
    await groupApi.deleteGroup(groupId, currentUserId.value)
    groupStore.clearGroup()
    deleteDialogOpen.value = false
    await router.replace('/groups')
  } catch (error: any) {
    deleteError.value = error.message || 'Could not delete this group.'
  } finally {
    isDeletingGroup.value = false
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

.delete-dialog {
  padding: 8px;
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
  padding: 14px 0;
  border-top: 1px solid rgba(126, 170, 205, 0.14);
}

.member-rank {
  width: 24px;
  color: #8aabc6;
  font-weight: 800;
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

.member-info span {
  color: #8aabc6;
  font-size: 0.9rem;
}

.member-score {
  margin-left: auto;
  color: #f7fbff;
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
    font-size: 0.85rem;
  }
}
</style>