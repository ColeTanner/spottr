<template>
  <main class="page">
    <header class="page-header">
      <v-btn icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>
      <div>
        <p class="eyebrow">SPOTTR COMMUNITY</p>
        <h1>My Groups</h1>
      </div>
      <v-spacer />
      <v-btn color="primary" variant="tonal" to="/home">Dashboard</v-btn>
    </header>

    <v-alert v-if="errorMessage" type="error" variant="tonal" class="mb-4">
      {{ errorMessage }}
    </v-alert>

    <div v-if="isLoading" class="empty">
      <v-progress-circular indeterminate color="primary" />
      <span>Loading your groups…</span>
    </div>

    <div v-else-if="groups.length" class="group-list">
      <v-card
        v-for="group in groups"
        :key="group.groupId"
        class="group-card"
        rounded="xl"
        @click="openGroup(group)"
      >
        <div class="card-heading">
          <div>
            <h2>{{ group.groupName }}</h2>
            <span class="muted">{{ formatGroupType(group.groupType) }}</span>
          </div>
          <v-chip v-if="isCreator(group)" color="primary" size="small" variant="tonal">
            Creator
          </v-chip>
        </div>

        <p class="muted">
          {{ formatScoringPreference(group.scoringPreference) }} · {{ group.dayLength }} days
        </p>

        <div class="card-footer">
          <span class="muted">{{ group.role }}</span>
          <v-btn
            v-if="isCreator(group)"
            color="error"
            variant="text"
            prepend-icon="mdi-trash-can-outline"
            @click.stop="confirmDelete(group)"
          >
            Delete
          </v-btn>
          <v-btn v-else color="primary" variant="text">Open group</v-btn>
        </div>
      </v-card>
    </div>

    <v-card v-else-if="!errorMessage" class="empty group-card" rounded="xl">
      <v-icon icon="mdi-account-group-outline" color="primary" size="40" />
      <h2>You haven’t joined a group yet</h2>
      <p class="muted">Create or join a group from your dashboard.</p>
      <v-btn color="primary" to="/home">Go to dashboard</v-btn>
    </v-card>

    <v-dialog v-model="deleteDialogOpen" max-width="440">
      <v-card rounded="xl">
        <v-card-title>Delete this group?</v-card-title>
        <v-card-text>
          <p>
            <strong>{{ groupToDelete?.groupName }}</strong>, its memberships, and its group trophies
            will be permanently removed.
          </p>
          <v-alert v-if="deleteError" type="error" variant="tonal" density="compact">
            {{ deleteError }}
          </v-alert>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn variant="text" :disabled="isDeleting" @click="deleteDialogOpen = false">Cancel</v-btn>
          <v-btn color="error" :loading="isDeleting" @click="deleteSelectedGroup">Delete group</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-snackbar v-model="successOpen" color="success" timeout="2500">
      Group deleted.
    </v-snackbar>
  </main>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { groupApi, userApi, type UserGroupResponse } from '@/Services/API'
import { useGroupStore } from '@/stores/groupStore'
import { formatGroupType, formatScoringPreference } from '@/utils/groupLabels'

const router = useRouter()
const groupStore = useGroupStore()

const groups = ref<UserGroupResponse[]>([])
const currentUserId = ref('')
const isLoading = ref(false)
const isDeleting = ref(false)
const errorMessage = ref('')
const deleteError = ref('')
const groupToDelete = ref<UserGroupResponse | null>(null)
const deleteDialogOpen = ref(false)
const successOpen = ref(false)

function isCreator(group: UserGroupResponse) {
  return Boolean(currentUserId.value && group.createdById === currentUserId.value)
}

async function loadGroups() {
  currentUserId.value = localStorage.getItem('userId') || ''
  if (!currentUserId.value) {
    await router.replace('/login')
    return
  }

  isLoading.value = true
  errorMessage.value = ''
  try {
    groups.value = await userApi.getUserGroups(currentUserId.value)
  } catch (error: any) {
    errorMessage.value = error.message || 'Could not load your groups.'
  } finally {
    isLoading.value = false
  }
}

function openGroup(group: UserGroupResponse) {
  groupStore.setSelectedGroup({
    groupId: group.groupId,
    groupName: group.groupName,
    groupType: group.groupType,
    dayLength: group.dayLength,
    startTimestamp: group.startTimestamp,
    endTimestamp: group.endTimestamp,
    scoringPreference: group.scoringPreference,
    createdById: group.createdById,
  })

  router.push({ path: '/groupworkout', query: { groupId: group.groupId } })
}

function confirmDelete(group: UserGroupResponse) {
  groupToDelete.value = group
  deleteError.value = ''
  deleteDialogOpen.value = true
}

async function deleteSelectedGroup() {
  const group = groupToDelete.value
  if (!group || !isCreator(group)) return

  isDeleting.value = true
  deleteError.value = ''
  try {
    await groupApi.deleteGroup(group.groupId, currentUserId.value)
    if (groupStore.currentGroup?.groupId === group.groupId) groupStore.clearGroup()
    groups.value = groups.value.filter(item => item.groupId !== group.groupId)
    deleteDialogOpen.value = false
    groupToDelete.value = null
    successOpen.value = true
  } catch (error: any) {
    deleteError.value = error.message || 'Could not delete this group.'
  } finally {
    isDeleting.value = false
  }
}

onMounted(loadGroups)
</script>

<style scoped>
.page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) 56px;
  background: #041020;
  color: #f7fbff;
}
.page-header {
  display: flex;
  width: min(100%, 1000px);
  align-items: center;
  gap: 16px;
  margin: 0 auto 28px;
}
.page-header h1,
.group-card h2 {
  margin: 0;
}
.eyebrow {
  margin: 0 0 6px;
  color: #00cfff;
  font-size: 0.75rem;
  font-weight: 800;
  letter-spacing: 0.14em;
}
.group-list {
  display: grid;
  width: min(100%, 1000px);
  gap: 14px;
  margin: auto;
}
.group-card {
  padding: 22px;
  background: #08172a;
  color: #f7fbff;
  cursor: pointer;
}
.card-heading,
.card-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}
.card-footer {
  margin-top: 16px;
  border-top: 1px solid rgba(126, 170, 205, 0.18);
  padding-top: 10px;
}
.muted {
  color: #8aabc6;
}
.empty {
  display: flex;
  min-height: 220px;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 14px;
  text-align: center;
}
</style>