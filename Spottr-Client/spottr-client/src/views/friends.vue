<template>
  <main class="page">
    <header class="page-header">
      <v-btn icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>
      <div>
        <p class="eyebrow">SPOTTR COMMUNITY</p>
        <h1>Friends</h1>
      </div>
      <v-spacer />
      <v-btn color="primary" variant="tonal" to="/groups">My groups</v-btn>
    </header>

    <section class="content">
      <h2>People in your groups</h2>
      <p class="muted">These athletes are training with you in one or more groups.</p>

      <v-alert v-if="errorMessage" type="error" variant="tonal" class="my-4">
        {{ errorMessage }}
      </v-alert>
      <v-alert v-else-if="partialError" type="warning" variant="tonal" class="my-4">
        Some group members could not be loaded.
      </v-alert>

      <div v-if="isLoading" class="empty">
        <v-progress-circular indeterminate color="primary" />
        <span>Loading training partners…</span>
      </div>

      <div v-else-if="people.length" class="people-list">
        <v-card v-for="person in people" :key="person.userId" class="person-card" rounded="xl">
          <v-avatar color="primary" variant="tonal">
            {{ person.username.slice(0, 2).toUpperCase() }}
          </v-avatar>
          <div>
            <strong>{{ person.username }}</strong>
            <p class="muted">{{ person.groupNames.join(' · ') }}</p>
          </div>
        </v-card>
      </div>

      <v-card v-else-if="!errorMessage" class="empty">
        <v-icon icon="mdi-account-multiple-outline" color="primary" size="40" />
        <h2>No training partners yet</h2>
        <p class="muted">Join a group to see the other athletes training with you.</p>
        <v-btn color="primary" to="/groups">Browse my groups</v-btn>
      </v-card>
    </section>
  </main>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { groupApi, userApi, type UserGroupResponse } from '@/Services/API'

interface TrainingPartner {
  userId: string
  username: string
  groupNames: string[]
}

const router = useRouter()
const people = ref<TrainingPartner[]>([])
const isLoading = ref(false)
const errorMessage = ref('')
const partialError = ref(false)

async function loadPartners() {
  const userId = localStorage.getItem('userId') || ''
  if (!userId) {
    await router.replace('/login')
    return
  }

  isLoading.value = true
  errorMessage.value = ''
  partialError.value = false

  try {
    const groups: UserGroupResponse[] = await userApi.getUserGroups(userId)
    const results = await Promise.allSettled(
      groups.map(group => groupApi.getAllMembers(group.groupId)),
    )
    const byUser = new Map<string, TrainingPartner>()

    results.forEach((result, index) => {
      if (result.status === 'rejected') {
        partialError.value = true
        return
      }

      for (const member of result.value) {
        if (!member.activeStatus || member.userId === userId) continue

        const partner = byUser.get(member.userId) || {
          userId: member.userId,
          username: member.username,
          groupNames: [],
        }
        const groupName = groups[index].groupName
        if (!partner.groupNames.includes(groupName)) partner.groupNames.push(groupName)
        byUser.set(member.userId, partner)
      }
    })

    people.value = [...byUser.values()].sort((a, b) => a.username.localeCompare(b.username))
  } catch (error: any) {
    errorMessage.value = error.message || 'Could not load your training partners.'
  } finally {
    isLoading.value = false
  }
}

onMounted(loadPartners)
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
  width: min(100%, 920px);
  margin: 0 auto;
}
.page-header {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 32px;
}
.page-header h1 {
  margin: 0;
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
.people-list {
  display: grid;
  gap: 12px;
  margin-top: 20px;
}
.person-card {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 16px;
  background: #08172a;
  color: #f7fbff;
}
.person-card p {
  margin: 5px 0 0;
}
.empty {
  display: flex;
  min-height: 220px;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 14px;
  margin-top: 20px;
  padding: 24px;
  background: #08172a;
  color: #f7fbff;
  text-align: center;
}
</style>