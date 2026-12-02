const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL || '/api').replace(/\/$/, '')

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

export interface LiftResponse {
    id: string
    liftName: string
    liftType: string
    muscleGroup: string
}

export type Lift = LiftResponse

export interface WorkoutSetSummary {
    liftId: string
    liftName: string
    muscleGroup: string
    setNumber: number
    weight: number
    reps: number
}

export interface CardioEntry {
    distanceMiles: number | null
    durationSeconds: number
}

export interface WorkoutStatsResponse {
    workoutId: string
    startTime: string
    endTime?: string
    durationSeconds: number
    totalVolume: number
    proofPhotoUrl?: string
    status: string
    cardioEntries?: CardioEntry[]
    sets?: WorkoutSetSummary[]
}

export interface SaveWorkoutSetRequest {
    liftId: string
    setNumber: number
    weight: number
    reps: number
}

export interface SaveWorkoutRequest {
    userId: string
    startTime: string
    endTime: string
    durationSeconds: number
    totalVolume: number
    cardioEntries?: CardioEntry[]
    sets: SaveWorkoutSetRequest[]
    groupIds: string[]
}

export interface GroupWorkoutPointsSummary {
    groupId: string
    groupName: string
    pointsEarned: number
    prCount: number
}

export interface SaveWorkoutResponse {
    workoutId: string
    setsSaved: number
    groupsShared: number
    groupPoints: GroupWorkoutPointsSummary[]
}

export interface GroupLeaderboardResponse {
    rank: number
    userId: string
    username: string
    workoutsCount: number
    totalVolume: number
    totalMinutes: number
    prCount: number
    points: number
}

export interface GroupWorkoutLiftSummary {
    liftName: string
    setsCount: number
    topWeight: number
    topReps: number
}

export interface GroupWorkoutFeedResponse {
    workoutId: string
    userId: string
    username: string
    startTime: string
    sharedAt: string
    durationSeconds: number
    totalVolume: number
    totalSets: number
    points: number
    cardioEntries?: CardioEntry[]
    exercises: GroupWorkoutLiftSummary[]
}

export interface PreviousSetSummary {
    setNumber: number
    weight: number
    reps: number
}

export interface PreviousLiftPerformanceResponse {
    liftId: string
    liftName: string
    lastPerformedAt: string
    bestWeight: number
    bestReps: number
    lastSets: PreviousSetSummary[]
}

export interface UserTrophyResponse {
    id: string
    groupId: string
    groupName: string
    trophyName: string
    badgeIconUrl?: string
    awardedAt: string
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

    getUserTrophies(userId: string): Promise<UserTrophyResponse[]> {
        return request<UserTrophyResponse[]>(`/User/${userId}/trophies`)
    }
}

export const groupApi = {
    createGroup: (data: GroupRequest) =>
        request<GroupDataResponse>('/Group/CreateGroup', {
            method: 'POST',
            body: JSON.stringify(data),
        }),

    deleteGroup: (groupId: string, credentials: LoginRequest) =>
        request<void>(`/Group/DeleteGroup/${encodeURIComponent(groupId)}`, {
            method: 'DELETE',
            body: JSON.stringify(credentials),
        }),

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

    getLeaderboard: (groupId: string) =>
        request<GroupLeaderboardResponse[]>(`/Group/GetLeaderboard/${groupId}`, {
            method: 'GET',
        }),

    getRecentWorkouts: (groupId: string) =>
        request<GroupWorkoutFeedResponse[]>(`/Group/GetRecentWorkouts/${groupId}`, {
            method: 'GET',
        }),
}

export const workoutApi = {
    getAllLifts: () =>
        request<LiftResponse[]>('/Workout/GetAllLifts', {
            method: 'GET',
        }),

    getWorkoutStats(userId: string, days = 7): Promise<WorkoutStatsResponse[]> {
        return request<WorkoutStatsResponse[]>(`/Workout/GetWorkoutStats/${userId}?days=${days}`)
    },

    saveWorkout: (data: SaveWorkoutRequest) =>
        request<SaveWorkoutResponse>('/Workout/SaveWorkout', {
            method: 'POST',
            body: JSON.stringify(data),
        }),

    getPreviousLiftPerformance: (userId: string) =>
        request<PreviousLiftPerformanceResponse[]>(`/Workout/GetPreviousLiftPerformance/${userId}`, {
            method: 'GET',
        }),
}