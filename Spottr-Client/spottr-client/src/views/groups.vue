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
            @click.stop="groupToDelete = group"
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

    <DeleteGroupDialog
      v-if="groupToDelete"
      :key="groupToDelete.groupId"
      :group-id="groupToDelete.groupId"
      :group-name="groupToDelete.groupName"
      @close="groupToDelete = null"
      @deleted="onGroupDeleted"
    />

    <v-snackbar v-model="successOpen" color="success" timeout="2500">
      Group deleted.
    </v-snackbar>
  </main>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { userApi, type UserGroupResponse } from '@/Services/API'
import DeleteGroupDialog from '@/components/DeleteGroupDialog.vue'
import { useGroupStore } from '@/stores/groupStore'
import { formatGroupType, formatScoringPreference } from '@/utils/groupLabels'

const router = useRouter()
const groupStore = useGroupStore()

const groups = ref<UserGroupResponse[]>([])
const currentUserId = ref('')
const isLoading = ref(false)
const errorMessage = ref('')
const groupToDelete = ref<UserGroupResponse | null>(null)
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

function onGroupDeleted(groupId: string) {
  groupToDelete.value = null
  if (groupStore.currentGroup?.groupId === groupId) groupStore.clearGroup()
  groups.value = groups.value.filter(group => group.groupId !== groupId)
  successOpen.value = true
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