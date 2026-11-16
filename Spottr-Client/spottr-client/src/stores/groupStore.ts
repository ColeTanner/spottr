import { defineStore } from 'pinia'
import { ref } from 'vue'
import { groupApi, type GroupDataResponse, type GroupMemberResponse } from '@/Services/API'

export interface ActiveGroupState extends Partial<GroupDataResponse> {
  daysLeft?: number
  total?: number
}

export const useGroupStore = defineStore('group', () => {
  const currentGroup = ref<ActiveGroupState | null>(null)
  const currentMembers = ref<GroupMemberResponse[]>([])
  const isLoading = ref<boolean>(false)
  const errorMessage = ref<string>('')

  function setSelectedGroup(group: ActiveGroupState) {
    currentGroup.value = {
      ...(currentGroup.value || {}),
      ...group,
    }
  }

  async function loadGroupById(groupId: string) {
    if (!groupId) return

    try {
      isLoading.value = true
      errorMessage.value = ''

      const [groupDataRes, membersRes] = await Promise.allSettled([
        groupApi.getAllGroupData(groupId),
        groupApi.getAllMembers(groupId),
      ])

      if (groupDataRes.status === 'fulfilled' && groupDataRes.value) {
        currentGroup.value = {
          ...(currentGroup.value || {}),
          ...groupDataRes.value,
        }
      }

      if (membersRes.status === 'fulfilled' && Array.isArray(membersRes.value)) {
        currentMembers.value = membersRes.value
      }
    } catch (err: any) {
      console.error('Failed to load group details in store:', err)
      errorMessage.value = err.message || 'Failed to load group details.'
    } finally {
      isLoading.value = false
    }
  }

  function clearGroup() {
    currentGroup.value = null
    currentMembers.value = []
    errorMessage.value = ''
  }

  return {
    currentGroup,
    currentMembers,
    isLoading,
    errorMessage,
    setSelectedGroup,
    loadGroupById,
    clearGroup,
  }
})
