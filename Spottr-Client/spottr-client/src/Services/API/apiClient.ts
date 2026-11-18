const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'

// --- TypeScript Interfaces matching C# Backend Models & DTOs ---

export interface LoginRequest {
  username: string
  password: string
}

export interface AuthResponse {
  userId: string
  username: string
}

export interface CreateUserRequest {
  id?: string
  username: string
  email: string
  passwordHash: string
  preferredUnit?: string
  createdAt?: string
}

export interface GroupRequest {
  groupName: string
  dayLength: string
  startTimestamp: string
  endTimestamp: string
  joinCode: string
  scoringPreference: string
  createdById: string
  groupType: string
}

export interface AddGroupMemberRequest {
  groupId?: string
  joinCode?: string
  userId: string
}

export interface AddGroupMemberResponse {
  message?: string
  groupId?: string
  groupName?: string
}

export interface GroupMemberResponse {
  userId: string
  username: string
  role: string
  joinedAt: string
  activeStatus: boolean
}

export interface GroupDataResponse {
  groupId: string
  groupName: string
  dayLength: string
  startTimestamp: string
  endTimestamp: string
  joinCode: string
  scoringPreference: string
  createdById: string
  groupType: string
}

export interface UserGroupResponse {
  groupId: string
  groupName: string
  dayLength: string
  startTimestamp: string
  endTimestamp: string
  scoringPreference: string
  groupType: string
  createdById: string
  role: string
  joinedAt: string
  activeStatus: boolean
}

export interface WorkoutStatsResponse {
  workoutId: string
  startTime: string
  endTime: string | null
  durationSeconds: number
  totalVolume: number
  proofPhotoUrl: string | null
  status: string
}

// --- Generic Request Helper ---

async function request<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
  const normalizedEndpoint = endpoint.startsWith('/') ? endpoint : `/${endpoint}`
  const url = `${API_BASE_URL}${normalizedEndpoint}`

  const headers: HeadersInit = {
    'Content-Type': 'application/json',
    ...(options.headers || {}),
  }

  const response = await fetch(url, {
    ...options,
    headers,
  })

  if (!response.ok) {
    const errorText = await response.text().catch(() => 'An error occurred')
    throw new Error(errorText || `HTTP error ${response.status}`)
  }

  if (response.status === 204) {
    return {} as T
  }

  return response.json() as Promise<T>
}

// --- API Service Methods ---

export const userApi = {
  login: (data: LoginRequest) =>
    request<AuthResponse>('/User/ConfirmUserLogin', {
      method: 'POST',
      body: JSON.stringify(data),
    }),

  createUser: (data: CreateUserRequest) =>
    request<AuthResponse>('/User/CreateUser', {
      method: 'POST',
      body: JSON.stringify(data),
    }),

  getUserGroups: (userId: string) =>
    request<UserGroupResponse[]>(`/User/GetUsersGroups/${userId}`, {
      method: 'GET',
    }),
}

export const groupApi = {
  createGroup: (data: GroupRequest) =>
    request<GroupDataResponse>('/Group/CreateGroup', {
      method: 'POST',
      body: JSON.stringify(data),
    }),

  deleteGroup: (groupId: string, requestingUserId: string) =>
    request<void>(
      `/Group/DeleteGroup/${encodeURIComponent(groupId)}?requestingUserId=${encodeURIComponent(requestingUserId)}`,
      { method: 'DELETE' },
    ),

  addUser: (data: AddGroupMemberRequest) =>
    request<AddGroupMemberResponse>('/Group/AddUser', {
      method: 'POST',
      body: JSON.stringify(data),
    }),

  getAllMembers: (groupId: string) =>
    request<GroupMemberResponse[]>(`/Group/GetAllMembers/${groupId}`, {
      method: 'GET',
    }),

  getAllGroupData: (groupId: string) =>
    request<GroupDataResponse>(`/Group/GetAllGroupData/${groupId}`, {
      method: 'GET',
    }),

  getGroupByJoinCode: (joinCode: string) =>
    request<GroupDataResponse>(`/Group/GetGroupByJoinCode/${joinCode}`, {
      method: 'GET',
    }),
}

export const workoutApi = {
  getWorkoutStats: (userId: string) =>
    request<WorkoutStatsResponse[]>(`/Workout/GetWorkoutStats/${userId}`, {
      method: 'GET',
    }),
}