<template>
  <v-dialog
    :model-value="true"
    :persistent="isDeleting"
    max-width="440"
    aria-labelledby="delete-group-title"
    @update:model-value="onDialogChange"
  >
    <v-card class="delete-dialog" rounded="xl">
      <v-card-title id="delete-group-title">Delete this group?</v-card-title>
      <form @submit.prevent="deleteGroup">
        <v-card-text>
          <p class="mb-4">
            Deleting <strong>{{ groupName }}</strong> permanently removes its memberships,
            leaderboard, and group trophies. Members keep their personal workouts.
          </p>
          <v-text-field
            v-model="password"
            label="Confirm your Spottr password"
            type="password"
            autocomplete="current-password"
            variant="outlined"
            autofocus
            :disabled="isDeleting"
            required
          />
          <v-alert v-if="errorMessage" type="error" variant="tonal" density="compact">
            {{ errorMessage }}
          </v-alert>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn type="button" variant="text" :disabled="isDeleting" @click="emit('close')">
            Cancel
          </v-btn>
          <v-btn type="submit" color="error" variant="flat" :disabled="!password" :loading="isDeleting">
            Delete group
          </v-btn>
        </v-card-actions>
      </form>
    </v-card>
  </v-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { groupApi } from '@/Services/API'

const props = defineProps<{ groupId: string; groupName: string }>()
const emit = defineEmits<{ close: []; deleted: [groupId: string] }>()
const password = ref('')
const isDeleting = ref(false)
const errorMessage = ref('')

function onDialogChange(open: boolean) {
  if (!open && !isDeleting.value) emit('close')
}

async function deleteGroup() {
  if (isDeleting.value || !password.value) return

  const username = localStorage.getItem('username')
  if (!username) {
    errorMessage.value = 'Sign in again to delete this group.'
    return
  }

  const groupId = props.groupId
  isDeleting.value = true
  errorMessage.value = ''
  try {
    await groupApi.deleteGroup(groupId, { username, password: password.value })
    emit('deleted', groupId)
  } catch (error) {
    errorMessage.value = error instanceof Error ? error.message : 'Could not delete this group.'
  } finally {
    password.value = ''
    isDeleting.value = false
  }
}
</script>

<style scoped>
.delete-dialog {
  background: #08172a;
  color: #f7fbff;
}
</style>
