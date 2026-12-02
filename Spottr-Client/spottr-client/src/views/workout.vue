<template>
  <main class="workout-page">
    <header class="page-header">
      <v-btn class="back-button" icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>

      <div>
        <p class="eyebrow">SPOTTR</p>
        <h1>Workout</h1>
      </div>

      <v-chip class="status-chip" :color="workoutActive ? 'primary' : 'default'" variant="tonal">
        {{ workoutActive ? 'In progress' : 'Ready' }}
      </v-chip>
    </header>

    <section class="workout-content">
      <v-card class="panel session-panel" rounded="xl" elevation="0">
        <div class="panel-heading">
          <div>
            <p class="eyebrow">YOUR SESSION</p>
            <h2>{{ workoutActive ? 'Session in progress' : 'Ready to train?' }}</h2>
          </div>

          <v-icon class="panel-icon" icon="mdi-dumbbell" size="32" />
        </div>

        <p class="muted">
          Log strength sets and cardio as you go.
        </p>

        <div class="session-actions">
          <v-btn
              v-if="!workoutActive"
              color="primary"
              size="large"
              @click="startWorkout"
          >
            <v-icon icon="mdi-play-circle-outline" start />
            Start Workout
          </v-btn>

          <div v-else class="live-metrics-bar">
            <div class="live-timer">
              <v-icon icon="mdi-timer-outline" size="20" class="mr-2" />
              <span class="timer-label">ELAPSED</span>
              <span class="timer-value">{{ formatTimer(elapsedSeconds) }}</span>
            </div>

            <div v-if="totalSetsCompleted || !cardioEntries.length" class="live-stat-pill">
              <span class="timer-label">VOLUME</span>
              <span class="stat-pill-value">{{ totalWeightMoved.toLocaleString() }} <small>lbs</small></span>
            </div>

            <div v-if="totalSetsCompleted || !cardioEntries.length" class="live-stat-pill">
              <span class="timer-label">SETS</span>
              <span class="stat-pill-value">{{ totalSetsCompleted }}</span>
            </div>
            <div v-if="cardioEntries.length" class="live-stat-pill">
              <span class="timer-label">CARDIO</span>
              <span class="stat-pill-value">{{ formatTimer(totalCardioSeconds) }}</span>
            </div>
            <div v-if="cardioEntries.length" class="live-stat-pill">
              <span class="timer-label">DISTANCE</span>
              <span class="stat-pill-value">{{ formatCardioDistance(cardioEntries) }}</span>
            </div>
          </div>
        </div>

        <v-alert v-if="workoutComplete" class="completion-alert" type="success" variant="tonal">
          Workout saved{{ lastPostedGroups.length ? ` and shared to ${lastPostedGroups.join(', ')}` : '' }}.
        </v-alert>
      </v-card>

      <v-expand-transition>
        <div v-if="workoutActive" class="exercise-list">
          <v-card
              v-for="(exercise, index) in exercises"
              :key="exercise.id"
              class="panel exercise-panel"
              rounded="xl"
              elevation="0"
          >
            <div class="panel-heading">
              <div>
                <h2>{{ exercise.activityType === 'Cardio' ? 'Cardio' : (exercise.exerciseName || 'Add an exercise') }}</h2>
              </div>

              <v-btn
                  v-if="exercises.length > 1 || exercise.loggedSets.length || exercise.cardioEntries.length"
                  variant="text"
                  density="comfortable"
                  color="error"
                  size="small"
                  prepend-icon="mdi-trash-can-outline"
                  aria-label="Remove exercise"
                  @click="removeExercise(index)"
              >
                Remove
              </v-btn>
            </div>

            <!-- Previous Session Reference Banner -->
            <div
                v-if="exercise.activityType === 'Strength' && getPreviousForExercise(exercise)"
                class="previous-performance-bar"
            >
              <div class="prev-info">
                <v-icon icon="mdi-history" size="16" color="#00cfff" class="mr-1" />
                <span class="prev-label">LAST TIME ({{ formatShortDate(getPreviousForExercise(exercise)!.lastPerformedAt) }}):</span>
                <span class="prev-sets">
                  {{ formatLastSets(getPreviousForExercise(exercise)!) }}
                </span>
              </div>

              <v-btn
                  size="x-small"
                  variant="tonal"
                  color="primary"
                  class="prev-fill-btn"
                  @click="applyPreviousTopSet(exercise)"
              >
                Fill {{ getPreviousForExercise(exercise)!.bestWeight }}×{{ getPreviousForExercise(exercise)!.bestReps }}
              </v-btn>
            </div>

            <!-- Logged Sets List -->
            <div v-if="exercise.loggedSets.length" class="logged-sets-section">
              <div class="sets-header">
                <span class="sets-title">COMPLETED SETS</span>
                <span class="sets-count">{{ exercise.loggedSets.length }} {{ exercise.loggedSets.length === 1 ? 'set' : 'sets' }}</span>
              </div>

              <div class="set-list">
                <div
                    v-for="(set, setIdx) in exercise.loggedSets"
                    :key="set.number"
                    class="set-row"
                    :class="{ 'is-editing': set.isEditing }"
                >
                  <template v-if="set.isEditing">
                    <strong class="set-num">Set {{ set.number }}</strong>
                    <div class="set-edit-inputs">
                      <v-text-field
                          v-model.number="set.editWeight"
                          label="Lbs"
                          type="number"
                          min="0"
                          density="compact"
                          variant="outlined"
                          hide-details
                      />
                      <v-text-field
                          v-model.number="set.editReps"
                          label="Reps"
                          type="number"
                          min="1"
                          density="compact"
                          variant="outlined"
                          hide-details
                      />
                    </div>
                    <div class="set-actions">
                      <v-btn
                          icon="mdi-check"
                          density="compact"
                          variant="tonal"
                          color="success"
                          size="small"
                          aria-label="Save set"
                          @click="saveEditSet(set)"
                      />
                      <v-btn
                          icon="mdi-close"
                          density="compact"
                          variant="text"
                          size="small"
                          aria-label="Cancel editing set"
                          @click="cancelEditSet(set)"
                      />
                    </div>
                  </template>

                  <template v-else>
                    <strong class="set-num">Set {{ set.number }}</strong>
                    <div class="set-values">
                      <span class="set-val">{{ set.weight }} lbs</span>
                      <span class="set-val">{{ set.reps }} reps</span>
                    </div>
                    <div class="set-actions">
                      <v-btn
                          icon="mdi-pencil-outline"
                          density="compact"
                          variant="text"
                          size="small"
                          color="primary"
                          aria-label="Edit set"
                          @click="startEditSet(set)"
                      />
                      <v-btn
                          icon="mdi-trash-can-outline"
                          density="compact"
                          variant="text"
                          size="small"
                          color="error"
                          aria-label="Delete set"
                          @click="deleteSet(exercise, setIdx)"
                      />
                    </div>
                  </template>
                </div>
              </div>
            </div>

            <div v-if="exercise.cardioEntries.length" class="logged-sets-section">
              <div class="sets-header">
                <span class="sets-title">LOGGED CARDIO</span>
              </div>
              <div class="set-list">
                <div v-for="(entry, entryIndex) in exercise.cardioEntries" :key="entryIndex" class="set-row">
                  <span class="set-val">{{ formatCardioEntry(entry) }}</span>
                  <v-btn
                      icon="mdi-trash-can-outline"
                      variant="text"
                      density="compact"
                      color="error"
                      size="small"
                      :aria-label="`Remove cardio entry ${entryIndex + 1}`"
                      @click="exercise.cardioEntries.splice(entryIndex, 1)"
                  />
                </div>
              </div>
            </div>

            <!-- Compact Data Entry Form -->
            <div class="entry-form-container">
              <div v-if="!exercise.loggedSets.length && !exercise.cardioEntries.length" class="form-row-top">
                <v-select
                    v-model="exercise.activityType"
                    :items="activityTypes"
                    @update:model-value="exercise.formError = ''"
                    label="Activity type"
                    variant="outlined"
                    density="compact"
                    hide-details
                    class="activity-select"
                />

                <v-autocomplete
                    v-if="exercise.activityType === 'Strength'"
                    v-model="exercise.exerciseName"
                    :items="availableLifts"
                    item-title="liftName"
                    item-value="liftName"
                    label="Exercise name"
                    placeholder="e.g. Bench press"
                    variant="outlined"
                    density="compact"
                    hide-details
                    :loading="isLoadingLifts"
                    class="exercise-input"
                    :custom-filter="filterLifts"
                    auto-select-first
                >
                  <template #item="{ props, item }">
                    <v-list-item
                        v-bind="props"
                        :title="item?.liftName ?? item.liftName"
                        :subtitle="item?.muscleGroup ?? item.muscleGroup"
                    />
                  </template>
                </v-autocomplete>
              </div>

              <template v-if="exercise.activityType === 'Strength'">
                <div class="form-row-bottom">
                  <v-text-field
                      v-model.number="exercise.weight"
                      label="Weight (lbs)"
                      type="number"
                      min="0"
                      variant="outlined"
                      density="compact"
                      hide-details
                      class="metrics-input"
                  />

                  <v-text-field
                      v-model.number="exercise.reps"
                      label="Reps"
                      type="number"
                      min="1"
                      variant="outlined"
                      density="compact"
                      hide-details
                      class="metrics-input"
                  />

                  <v-btn
                      color="primary"
                      variant="tonal"
                      class="add-set-btn"
                      height="40"
                      @click="addSet(exercise)"
                  >
                    <v-icon icon="mdi-plus" start />
                    Add set
                  </v-btn>
                </div>
              </template>

              <template v-else>
                <div class="form-row-bottom">
                  <v-text-field
                      v-model.number="exercise.distance"
                      label="Distance (miles, optional)"
                      type="number"
                      min="0"
                      step="any"
                      variant="outlined"
                      density="compact"
                      hide-details
                      class="metrics-input"
                  />

                  <v-text-field
                      v-model.number="exercise.duration"
                      label="Time (minutes)"
                      type="number"
                      min="0"
                      step="any"
                      variant="outlined"
                      density="compact"
                      hide-details
                      class="metrics-input"
                  />
                  <v-btn
                      color="primary"
                      variant="tonal"
                      class="add-set-btn"
                      height="40"
                      prepend-icon="mdi-plus"
                      @click="addCardio(exercise)"
                  >
                    Add cardio
                  </v-btn>
                </div>
              </template>

              <v-alert v-if="exercise.formError" type="error" variant="tonal" density="compact" class="mt-2 mb-0">
                {{ exercise.formError }}
              </v-alert>
            </div>
          </v-card>

          <v-btn
              class="add-exercise-btn"
              color="primary"
              variant="outlined"
              size="large"
              block
              prepend-icon="mdi-plus"
              @click="addExercise"
          >
            Add exercise
          </v-btn>

          <!-- Bottom Workout Completion Controls -->
          <div class="bottom-workout-actions">
            <v-btn
                class="finish-workout-btn"
                color="primary"
                variant="flat"
                size="x-large"
                block
                :disabled="!hasLoggedActivity"
                @click="openSummarySheet"
            >
              <v-icon icon="mdi-check-circle-outline" start size="22" />
              Finish Workout
            </v-btn>

            <v-btn
                class="cancel-workout-btn"
                color="error"
                variant="text"
                size="default"
                block
                prepend-icon="mdi-close-circle-outline"
                @click="showCancelDialog = true"
            >
              Cancel Workout
            </v-btn>
          </div>
        </div>
      </v-expand-transition>
    </section>

    <nav class="bottom-nav" aria-label="Main navigation">
      <v-btn class="bottom-link" variant="text" to="/home">
        <v-icon icon="mdi-home-outline" />
        <span>Home</span>
      </v-btn>

      <v-btn class="bottom-link active-link" variant="text" to="/workouts">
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

    <!-- Cancel Workout Confirmation Dialog -->
    <v-dialog v-model="showCancelDialog" max-width="400">
      <v-card class="cancel-dialog" rounded="xl">
        <v-card-title class="pt-5 px-6">
          Cancel Workout
        </v-card-title>
        <v-card-text class="px-6 muted">
          Are you sure you want to cancel this workout? Canceling discards your logged sets and cardio.
        </v-card-text>
        <v-card-actions class="pa-5 pt-2 justify-end">
          <v-btn variant="text" color="grey-lighten-1" @click="showCancelDialog = false">
            Keep Workout
          </v-btn>
          <v-btn color="error" variant="flat" @click="confirmCancelWorkout">
            Cancel Workout
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Slide-Up Workout Summary Bottom Sheet -->
    <v-bottom-sheet v-model="showSummarySheet" max-width="640">
      <v-card class="summary-sheet" rounded="t-xl">
        <div class="sheet-drag-handle" />

        <div class="sheet-header">
          <div>
            <p class="eyebrow">SESSION RECAP</p>
            <h2>Workout Complete!</h2>
          </div>
          <v-btn
              icon="mdi-close"
              variant="text"
              density="comfortable"
              color="grey-lighten-1"
              aria-label="Close summary"
              @click="showSummarySheet = false"
          />
        </div>

        <!-- Workout Statistics Grid -->
        <div class="stats-grid">
          <div class="stat-box">
            <v-icon icon="mdi-clock-outline" color="#00cfff" size="22" class="mb-1" />
            <span class="stat-value">{{ formatTimer(recordedDurationSeconds) }}</span>
            <span class="stat-label">TIME SPENT</span>
          </div>

          <div v-if="totalSetsCompleted" class="stat-box">
            <v-icon icon="mdi-weight-lifter" color="#00cfff" size="22" class="mb-1" />
            <span class="stat-value">{{ totalWeightMoved.toLocaleString() }} <small>lbs</small></span>
            <span class="stat-label">WEIGHT MOVED</span>
          </div>

          <div v-if="totalSetsCompleted" class="stat-box">
            <v-icon icon="mdi-repeat" color="#00cfff" size="22" class="mb-1" />
            <span class="stat-value">{{ totalSetsCompleted }}</span>
            <span class="stat-label">TOTAL SETS</span>
          </div>

          <div v-if="cardioEntries.length" class="stat-box">
            <v-icon icon="mdi-run" color="#00cfff" size="22" class="mb-1" />
            <span class="stat-value">{{ formatCardioDistance(cardioEntries) }}</span>
            <span class="stat-label">CARDIO DISTANCE</span>
          </div>
        </div>

        <!-- Group Selection Chips -->
        <div class="group-share-section">
          <div class="group-share-header">
            <label class="group-label">
              <v-icon icon="mdi-account-group-outline" size="18" color="#00cfff" class="mr-1" />
              SHARE TO GROUP(S)
            </label>

            <v-checkbox
                v-if="userGroups.length > 1"
                :model-value="allGroupsSelected"
                :indeterminate="someGroupsSelected"
                label="All groups"
                color="primary"
                density="compact"
                hide-details
                class="all-groups-checkbox"
                @update:model-value="toggleAllGroups"
            />
          </div>

          <p class="muted text-caption mb-3">
            Tap any active groups you want to post this workout to.
          </p>

          <div v-if="isLoadingGroups" class="muted text-body-2">
            Loading your groups...
          </div>

          <div v-else-if="!userGroups.length" class="muted text-body-2">
            You don't have any active groups right now.
          </div>

          <v-chip-group
              v-else
              v-model="selectedGroupIds"
              multiple
              column
          >
            <v-chip
                v-for="group in userGroups"
                :key="group.id"
                :value="group.id"
                filter
                variant="outlined"
                color="primary"
                size="large"
                class="group-chip"
            >
              {{ group.name }}
              <span v-if="group.type" class="group-member-count">· {{ group.type }}</span>
            </v-chip>
          </v-chip-group>
        </div>

        <v-alert
            v-if="saveErrorMessage"
            type="error"
            variant="tonal"
            density="compact"
            class="mb-4"
        >
          {{ saveErrorMessage }}
        </v-alert>

        <!-- Action Buttons -->
        <div class="sheet-actions">
          <v-btn
              variant="text"
              color="grey-lighten-1"
              size="large"
              :disabled="isSavingWorkout"
              @click="showSummarySheet = false"
          >
            Resume Workout
          </v-btn>

          <v-btn
              color="primary"
              size="large"
              class="save-workout-btn"
              :loading="isSavingWorkout"
              @click="confirmFinishWorkout"
          >
            <v-icon icon="mdi-check-circle-outline" start />
            Save Workout
          </v-btn>
        </div>
      </v-card>
    </v-bottom-sheet>
  </main>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import {
  userApi,
  workoutApi,
  type CardioEntry,
  type LiftResponse,
  type SaveWorkoutSetRequest,
  type PreviousLiftPerformanceResponse,
} from '@/Services/API'
import { useGroupStore } from '@/stores/groupStore'
import { formatCardioEntry, formatCardioDistance } from '@/utils/cardio'

type ActivityType = 'Strength' | 'Cardio'

type LoggedSet = {
  number: number
  weight: number
  reps: number
  isEditing?: boolean
  editWeight?: number
  editReps?: number
}

interface ExerciseItem {
  id: number
  activityType: ActivityType
  exerciseName: string
  weight: number | null
  reps: number | null
  formError: string
  loggedSets: LoggedSet[]
  cardioEntries: CardioEntry[]
  distance: number | string | null
  duration: number | string | null
}

interface UserGroup {
  id: string
  name: string
  type: string
}

const router = useRouter()
const groupStore = useGroupStore()

const STORAGE_KEY = 'spottr_active_workout'

const activityTypes: ActivityType[] = ['Strength', 'Cardio']

const defaultLifts: LiftResponse[] = [
  { id: '1', liftName: 'Bench Press', liftType: 'Barbell', muscleGroup: 'Chest' },
  { id: '2', liftName: 'Incline Dumbbell Press', liftType: 'Dumbbell', muscleGroup: 'Chest' },
  { id: '3', liftName: 'Squat', liftType: 'Barbell', muscleGroup: 'Legs' },
  { id: '4', liftName: 'Leg Press', liftType: 'Machine', muscleGroup: 'Legs' },
  { id: '5', liftName: 'Deadlift', liftType: 'Barbell', muscleGroup: 'Back' },
  { id: '6', liftName: 'Barbell Row', liftType: 'Barbell', muscleGroup: 'Back' },
  { id: '7', liftName: 'Overhead Press', liftType: 'Barbell', muscleGroup: 'Shoulders' },
  { id: '8', liftName: 'Lateral Raise', liftType: 'Dumbbell', muscleGroup: 'Shoulders' },
  { id: '9', liftName: 'Bicep Curl', liftType: 'Dumbbell', muscleGroup: 'Arms' },
  { id: '10', liftName: 'Tricep Pushdown', liftType: 'Cable', muscleGroup: 'Arms' },
]

const availableLifts = ref<LiftResponse[]>([])
const isLoadingLifts = ref(false)

// Previous lift history keyed by lowercase liftName
const previousLiftHistory = ref<Record<string, PreviousLiftPerformanceResponse>>({})

// Groups state (active groups only)
const userGroups = ref<UserGroup[]>([])
const selectedGroupIds = ref<string[]>([])
const isLoadingGroups = ref(false)
const lastPostedGroups = ref<string[]>([])

const allGroupsSelected = computed(() => {
  return userGroups.value.length > 0 && selectedGroupIds.value.length === userGroups.value.length
})

const someGroupsSelected = computed(() => {
  return selectedGroupIds.value.length > 0 && selectedGroupIds.value.length < userGroups.value.length
})

function toggleAllGroups() {
  if (allGroupsSelected.value) {
    selectedGroupIds.value = []
  } else {
    selectedGroupIds.value = userGroups.value.map((g) => g.id)
  }
}

// Dialogs, summary sheet & timestamp-based timer state
const showCancelDialog = ref(false)
const showSummarySheet = ref(false)
const isSavingWorkout = ref(false)
const saveErrorMessage = ref('')
const startedAt = ref<number | null>(null)
const now = ref<number>(Date.now())
let timerInterval: ReturnType<typeof setInterval> | null = null

let nextExerciseId = 1

function createExercise(): ExerciseItem {
  return {
    id: nextExerciseId++,
    activityType: 'Strength',
    exerciseName: '',
    weight: null,
    reps: null,
    formError: '',
    loggedSets: [],
    cardioEntries: [],
    distance: null,
    duration: null,
  }
}

const workoutActive = ref(false)
const workoutComplete = ref(false)
const exercises = ref<ExerciseItem[]>([createExercise()])

// Timer helpers (timestamp-based so reloads never lose time)
function startTimer() {
  stopTimer()
  now.value = Date.now()
  timerInterval = setInterval(() => {
    now.value = Date.now()
  }, 1000)
}

function stopTimer() {
  if (timerInterval) {
    clearInterval(timerInterval)
    timerInterval = null
  }
}

const elapsedSeconds = computed(() => {
  if (!workoutActive.value || !startedAt.value) return 0
  return Math.max(0, Math.floor((now.value - startedAt.value) / 1000))
})

function formatTimer(seconds: number): string {
  const hrs = Math.floor(seconds / 3600)
  const mins = Math.floor((seconds % 3600) / 60)
  const secs = seconds % 60

  if (hrs > 0) {
    return `${hrs}h ${mins}m`
  }
  return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`
}

// Auto-save active session to localStorage
watch(
    [workoutActive, startedAt, exercises],
    () => {
      if (workoutActive.value && startedAt.value) {
        try {
          localStorage.setItem(
              STORAGE_KEY,
              JSON.stringify({
                startedAt: startedAt.value,
                exercises: exercises.value,
              })
          )
        } catch (err) {
          console.warn('Failed to save workout to localStorage:', err)
        }
      } else {
        localStorage.removeItem(STORAGE_KEY)
      }
    },
    { deep: true }
)

function restoreActiveWorkout() {
  const saved = localStorage.getItem(STORAGE_KEY)
  if (!saved) return

  try {
    const parsed = JSON.parse(saved)
    if (parsed.startedAt && Array.isArray(parsed.exercises)) {
      startedAt.value = parsed.startedAt
      exercises.value = parsed.exercises.length > 0
          ? parsed.exercises.map((exercise: ExerciseItem) => ({
              ...exercise,
              cardioEntries: exercise.cardioEntries ?? [],
            }))
          : [createExercise()]
      const maxId = exercises.value.reduce((max, ex) => Math.max(max, ex.id), 0)
      nextExerciseId = maxId + 1
      workoutActive.value = true
      startTimer()
    }
  } catch (err) {
    console.warn('Failed to restore workout from localStorage:', err)
    localStorage.removeItem(STORAGE_KEY)
  }
}

function isGroupActive(g: any): boolean {
  const activeFlag = g.activeStatus ?? g.ActiveStatus
  if (activeFlag === false) {
    return false
  }
  const endTs = g.endTimestamp ?? g.EndTimestamp
  if (endTs) {
    const endMs = new Date(endTs).getTime()
    if (!isNaN(endMs) && endMs <= Date.now()) {
      return false
    }
  }
  return true
}

async function fetchLifts() {
  isLoadingLifts.value = true
  try {
    const data = await workoutApi.getAllLifts()
    if (Array.isArray(data) && data.length > 0) {
      availableLifts.value = data.map((l: any) => ({
        id: l.id ?? l.Id ?? '',
        liftName: l.liftName ?? l.LiftName ?? '',
        liftType: l.liftType ?? l.LiftType ?? '',
        muscleGroup: l.muscleGroup ?? l.MuscleGroup ?? '',
      })).filter(lift => lift.liftType.trim().toLowerCase() !== 'cardio')
    } else {
      availableLifts.value = defaultLifts
    }
  } catch (err) {
    console.warn('Failed to fetch lifts from backend, using default list:', err)
    availableLifts.value = defaultLifts
  } finally {
    isLoadingLifts.value = false
  }
}

async function fetchPreviousLiftHistory() {
  const userId = localStorage.getItem('userId')
  if (!userId) return

  try {
    const data = await workoutApi.getPreviousLiftPerformance(userId)
    if (Array.isArray(data)) {
      const map: Record<string, PreviousLiftPerformanceResponse> = {}
      for (const item of data) {
        if (item.liftName) {
          map[item.liftName.trim().toLowerCase()] = item
        }
      }
      previousLiftHistory.value = map
    }
  } catch (err) {
    console.warn('Failed to fetch previous lift performance:', err)
  }
}

function getPreviousForExercise(exercise: ExerciseItem): PreviousLiftPerformanceResponse | null {
  const key = exercise.exerciseName.trim().toLowerCase()
  if (!key) return null
  return previousLiftHistory.value[key] ?? null
}

function formatShortDate(isoDate: string): string {
  if (!isoDate) return ''
  const d = new Date(isoDate)
  if (isNaN(d.getTime())) return ''
  return d.toLocaleDateString(undefined, { month: 'short', day: 'numeric' })
}

function formatLastSets(prev: PreviousLiftPerformanceResponse): string {
  if (!prev.lastSets || prev.lastSets.length === 0) {
    return `${prev.bestWeight} lbs × ${prev.bestReps} reps`
  }
  return prev.lastSets.map((s) => `${s.weight}×${s.reps}`).join(', ')
}

function applyPreviousTopSet(exercise: ExerciseItem) {
  const prev = getPreviousForExercise(exercise)
  if (!prev) return
  exercise.weight = prev.bestWeight
  exercise.reps = prev.bestReps
}

async function fetchUserGroups() {
  const userId = localStorage.getItem('userId')
  if (!userId) {
    userGroups.value = []
    return
  }

  isLoadingGroups.value = true
  try {
    const response = await userApi.getUserGroups(userId)
    if (Array.isArray(response)) {
      userGroups.value = response
          .filter((g: any) => isGroupActive(g))
          .map((g: any) => ({
            id: g.groupId ?? g.GroupId,
            name: g.groupName ?? g.GroupName,
            type: (g.groupType ?? g.GroupType) || '',
          }))

      const activeGroupId = groupStore.currentGroup?.groupId
      if (
          activeGroupId &&
          selectedGroupIds.value.length === 0 &&
          userGroups.value.some((g) => g.id === activeGroupId)
      ) {
        selectedGroupIds.value = [activeGroupId]
      }
    } else {
      userGroups.value = []
    }
  } catch (err) {
    console.warn('Failed to fetch user groups:', err)
    userGroups.value = []
  } finally {
    isLoadingGroups.value = false
  }
}

function filterLifts(value: any, query: string, item?: any): boolean {
  if (!query) return true
  const q = query.toLowerCase()
  const rawItem = item?.raw ?? item
  const liftName = rawItem?.liftName ? String(rawItem.liftName).toLowerCase() : ''
  const muscleGroup = rawItem?.muscleGroup ? String(rawItem.muscleGroup).toLowerCase() : ''
  const liftType = rawItem?.liftType ? String(rawItem.liftType).toLowerCase() : ''
  return liftName.includes(q) || muscleGroup.includes(q) || liftType.includes(q)
}

onMounted(() => {
  restoreActiveWorkout()
  fetchLifts()
  fetchPreviousLiftHistory()
  fetchUserGroups()
})

onUnmounted(() => {
  stopTimer()
})

// Workout statistics computed properties
const totalWeightMoved = computed(() => {
  return exercises.value.reduce((total, exercise) => {
    if (exercise.activityType !== 'Strength') return total
    const exerciseVolume = exercise.loggedSets.reduce((setSum, set) => {
      return setSum + set.weight * set.reps
    }, 0)
    return total + exerciseVolume
  }, 0)
})

const totalSetsCompleted = computed(() => {
  return exercises.value.reduce((total, exercise) => {
    if (exercise.activityType !== 'Strength') return total
    return total + exercise.loggedSets.length
  }, 0)
})

const cardioEntries = computed(() => exercises.value.flatMap(exercise => exercise.cardioEntries))
const totalCardioSeconds = computed(() =>
  cardioEntries.value.reduce((sum, entry) => sum + entry.durationSeconds, 0)
)
const hasLoggedActivity = computed(() => totalSetsCompleted.value > 0 || cardioEntries.value.length > 0)
const recordedDurationSeconds = computed(() => totalSetsCompleted.value > 0
  ? Math.max(elapsedSeconds.value, totalCardioSeconds.value)
  : totalCardioSeconds.value)

function startWorkout() {
  workoutActive.value = true
  workoutComplete.value = false
  saveErrorMessage.value = ''
  startedAt.value = Date.now()
  if (exercises.value.length === 0) {
    exercises.value.push(createExercise())
  }
  startTimer()
}

function openSummarySheet() {
  if (!hasLoggedActivity.value) return
  const draft = exercises.value.find(exercise => exercise.activityType === 'Cardio' && (
    (exercise.distance != null && exercise.distance !== '') ||
    (exercise.duration != null && exercise.duration !== '')
  ))
  if (draft) {
    draft.formError = 'Click Add cardio to log this entry, or clear both fields to finish without it.'
    return
  }
  saveErrorMessage.value = ''
  showSummarySheet.value = true
}

function confirmCancelWorkout() {
  stopTimer()
  showCancelDialog.value = false
  workoutActive.value = false
  workoutComplete.value = false
  saveErrorMessage.value = ''
  startedAt.value = null
  selectedGroupIds.value = []
  exercises.value = [createExercise()]
  localStorage.removeItem(STORAGE_KEY)
}

async function confirmFinishWorkout() {
  if (isSavingWorkout.value) return
  const userId = localStorage.getItem('userId')
  if (!userId) {
    saveErrorMessage.value = 'You must be signed in to save a workout.'
    return
  }

  const setsPayload: SaveWorkoutSetRequest[] = []
  for (const exercise of exercises.value) {
    if (exercise.activityType !== 'Strength' || exercise.loggedSets.length === 0) {
      continue
    }

    const matchedLift = availableLifts.value.find(
        (l) => l.liftName.toLowerCase() === exercise.exerciseName.trim().toLowerCase()
    )

    if (!matchedLift || !matchedLift.id) {
      saveErrorMessage.value = `Could not find "${exercise.exerciseName}" in the lifts catalog. Please select a valid lift.`
      return
    }

    for (const set of exercise.loggedSets) {
      setsPayload.push({
        liftId: matchedLift.id,
        setNumber: set.number,
        weight: set.weight,
        reps: set.reps,
      })
    }
  }

  if (!hasLoggedActivity.value) {
    saveErrorMessage.value = 'Add a strength set or cardio entry before saving your workout.'
    return
  }

  isSavingWorkout.value = true
  saveErrorMessage.value = ''

  try {
    const endTimeMs = Date.now()
    now.value = endTimeMs
    const startTimeMs = startedAt.value ?? endTimeMs

    const validActiveGroupIds = selectedGroupIds.value.filter((id) =>
        userGroups.value.some((g) => g.id === id)
    )

    const response = await workoutApi.saveWorkout({
      userId,
      startTime: new Date(startTimeMs).toISOString(),
      endTime: new Date(endTimeMs).toISOString(),
      durationSeconds: recordedDurationSeconds.value,
      cardioEntries: cardioEntries.value,
      totalVolume: totalWeightMoved.value,
      sets: setsPayload,
      groupIds: validActiveGroupIds,
    })

    if (response.groupPoints && response.groupPoints.length > 0) {
      lastPostedGroups.value = response.groupPoints.map(
          (gp) => `${gp.groupName} (+${gp.pointsEarned.toLocaleString()} pts)`
      )
    } else {
      lastPostedGroups.value = userGroups.value
          .filter((g) => validActiveGroupIds.includes(g.id))
          .map((g) => g.name)
    }

    const toastMessage =
        lastPostedGroups.value.length > 0
            ? `Workout saved! Shared to ${lastPostedGroups.value.join(', ')}`
            : 'Workout saved!'

    stopTimer()
    showSummarySheet.value = false
    workoutActive.value = false
    workoutComplete.value = true
    startedAt.value = null
    exercises.value = [createExercise()]
    localStorage.removeItem(STORAGE_KEY)

    if (validActiveGroupIds.length === 1) {
      const targetGroupId = validActiveGroupIds[0]
      const targetGroup = userGroups.value.find((g) => g.id === targetGroupId)
      await router.push({
        path: '/groupworkout',
        query: {
          groupId: targetGroupId,
          groupName: targetGroup?.name ?? '',
          savedToast: toastMessage,
        },
      })
    } else {
      await router.push({
        path: '/home',
        query: {
          savedToast: toastMessage,
        },
      })
    }
  } catch (err: any) {
    console.error('Failed to save workout:', err)
    saveErrorMessage.value = err.message || 'Failed to save workout. Please try again.'
  } finally {
    isSavingWorkout.value = false
  }
}

function addExercise() {
  exercises.value.push(createExercise())
}

function removeExercise(index: number) {
  exercises.value.splice(index, 1)
  if (exercises.value.length === 0) {
    exercises.value.push(createExercise())
  }
}

function addCardio(exercise: ExerciseItem) {
  const durationSeconds = Math.round(Number(exercise.duration) * 60)
  if (!Number.isSafeInteger(durationSeconds) || durationSeconds < 1) {
    exercise.formError = 'Enter a cardio time of at least one second in minutes.'
    return
  }
  if (totalCardioSeconds.value + durationSeconds > 2_147_483_647) {
    exercise.formError = 'The total cardio time exceeds the supported workout duration.'
    return
  }
  const distanceMiles = exercise.distance == null || exercise.distance === ''
      ? null : Number(exercise.distance)
  if (distanceMiles !== null && (!Number.isFinite(distanceMiles) || distanceMiles <= 0)) {
    exercise.formError = 'Enter a distance greater than zero, or leave distance blank.'
    return
  }

  exercise.cardioEntries.push({ distanceMiles, durationSeconds })
  exercise.distance = null
  exercise.duration = null
  exercise.formError = ''
}

function addSet(exercise: ExerciseItem) {
  if (!exercise.exerciseName.trim()) {
    exercise.formError = 'Enter an exercise name first.'
    return
  }

  if (!exercise.reps || exercise.reps < 1) {
    exercise.formError = 'Enter at least one rep.'
    return
  }

  exercise.loggedSets.push({
    number: exercise.loggedSets.length + 1,
    weight: exercise.weight ?? 0,
    reps: exercise.reps,
    isEditing: false,
    editWeight: exercise.weight ?? 0,
    editReps: exercise.reps,
  })

  exercise.formError = ''
  exercise.weight = null
  exercise.reps = null
}

function startEditSet(set: LoggedSet) {
  set.editWeight = set.weight
  set.editReps = set.reps
  set.isEditing = true
}

function saveEditSet(set: LoggedSet) {
  if (set.editReps === undefined || set.editReps === null || set.editReps < 1) {
    return
  }
  set.weight = set.editWeight ?? 0
  set.reps = set.editReps
  set.isEditing = false
}

function cancelEditSet(set: LoggedSet) {
  set.isEditing = false
}

function deleteSet(exercise: ExerciseItem, setIdx: number) {
  exercise.loggedSets.splice(setIdx, 1)
  exercise.loggedSets.forEach((s, idx) => {
    s.number = idx + 1
  })
}
</script>

<style scoped>
.workout-page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) calc(112px + env(safe-area-inset-bottom));
  background: #041020;
  color: #f7fbff;
}

.page-header {
  display: flex;
  align-items: center;
  gap: 16px;
  margin: 0 auto 28px;
  max-width: 920px;
}

.page-header h1,
.panel h2,
.summary-sheet h2 {
  margin: 0;
}

.page-header h1 {
  font-size: 2rem;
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

.status-chip {
  margin-left: auto;
}

.workout-content {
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

.panel-heading {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 14px;
}

.panel-heading h2 {
  font-size: 1.4rem;
}

.panel-icon {
  color: #00cfff;
}

.muted {
  color: #8aabc6;
  line-height: 1.6;
}

/* Previous Session Performance Banner */
.previous-performance-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 10px;
  padding: 10px 14px;
  margin-bottom: 18px;
  border-radius: 12px;
  background: rgba(0, 207, 255, 0.06);
  border: 1px solid rgba(0, 207, 255, 0.22);
}

.prev-info {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px;
  font-size: 0.85rem;
}

.prev-label {
  color: #00cfff;
  font-size: 0.72rem;
  font-weight: 800;
  letter-spacing: 0.08em;
}

.prev-sets {
  color: #f7fbff;
  font-weight: 600;
}

.prev-fill-btn {
  font-weight: 700;
  letter-spacing: 0.02em;
}

.session-actions {
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;
}

.live-metrics-bar {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
  width: 100%;
}

.live-timer {
  display: inline-flex;
  align-items: center;
  min-width: 190px;
  height: 48px;
  padding: 0 20px;
  border-radius: 14px;
  background: rgba(0, 207, 255, 0.08);
  border: 1px solid rgba(0, 207, 255, 0.25);
  color: #00cfff;
  font-variant-numeric: tabular-nums;
}

.live-stat-pill {
  display: inline-flex;
  align-items: center;
  height: 48px;
  padding: 0 18px;
  border-radius: 14px;
  background: rgba(4, 16, 32, 0.65);
  border: 1px solid rgba(126, 170, 205, 0.18);
  font-variant-numeric: tabular-nums;
}

.stat-pill-value {
  font-size: 1.05rem;
  font-weight: 800;
  color: #f7fbff;
}

.stat-pill-value small {
  font-size: 0.8rem;
  font-weight: 600;
  color: #8aabc6;
}

.timer-label {
  font-size: 0.7rem;
  font-weight: 800;
  letter-spacing: 0.12em;
  color: #8aabc6;
  margin-right: 12px;
}

.timer-value {
  font-size: 1.2rem;
  font-weight: 800;
  letter-spacing: 0.04em;
  margin-left: auto;
}

.completion-alert {
  margin-top: 18px;
}

/* Cancel Dialog */
.cancel-dialog {
  background: #08172a !important;
  color: #f7fbff !important;
  border: 1px solid rgba(126, 170, 205, 0.25);
}

/* Logged Sets Section */
.logged-sets-section {
  margin-bottom: 22px;
  padding-bottom: 20px;
  border-bottom: 1px solid rgba(126, 170, 205, 0.16);
}

.sets-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 10px;
}

.sets-title {
  color: #00cfff;
  font-size: 0.75rem;
  font-weight: 800;
  letter-spacing: 0.12em;
}

.sets-count {
  color: #8aabc6;
  font-size: 0.8rem;
  font-weight: 600;
}

.set-list {
  display: grid;
  gap: 8px;
}

.set-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding: 10px 16px;
  background: rgba(4, 16, 32, 0.6);
  border: 1px solid rgba(126, 170, 205, 0.16);
  border-radius: 12px;
  color: #8aabc6;
  transition: all 0.2s ease;
}

.set-row.is-editing {
  border-color: rgba(0, 207, 255, 0.45);
  background: rgba(0, 207, 255, 0.05);
}

.set-num {
  color: #f7fbff;
  min-width: 48px;
  font-size: 0.95rem;
}

.set-values {
  display: flex;
  align-items: center;
  gap: 28px;
  flex: 1;
}

.set-val {
  color: #f7fbff;
  font-weight: 500;
}

.set-edit-inputs {
  display: flex;
  align-items: center;
  gap: 10px;
  flex: 1;
  max-width: 240px;
}

.set-actions {
  display: flex;
  align-items: center;
  gap: 4px;
}

/* Compact Entry Form */
.entry-form-container {
  display: grid;
  gap: 12px;
}

.form-row-top {
  display: grid;
  grid-template-columns: 160px 1fr;
  gap: 12px;
}

.form-row-bottom {
  display: grid;
  grid-template-columns: 1fr 1fr auto;
  gap: 12px;
  align-items: center;
}

.add-set-btn {
  font-weight: 600;
  letter-spacing: 0.03em;
  padding: 0 18px;
  white-space: nowrap;
}

.exercise-list {
  display: grid;
  gap: 20px;
}

.add-exercise-btn {
  border: 1px dashed rgba(0, 207, 255, 0.4);
  color: #00cfff;
  background: rgba(8, 23, 42, 0.6);
  letter-spacing: 0.05em;
  font-weight: 600;
  min-height: 48px;
  border-radius: 16px;
}

.add-exercise-btn:hover {
  background: rgba(0, 207, 255, 0.08);
  border-color: #00cfff;
}

.bottom-workout-actions {
  display: grid;
  gap: 10px;
  margin-top: 8px;
  padding-top: 20px;
  border-top: 1px solid rgba(126, 170, 205, 0.16);
}

.finish-workout-btn {
  min-height: 56px;
  border-radius: 16px;
  font-size: 1.05rem;
  font-weight: 800;
  letter-spacing: 0.06em;
  box-shadow: 0 8px 24px rgba(0, 207, 255, 0.22);
}

.cancel-workout-btn {
  opacity: 0.78;
  letter-spacing: 0.04em;
  font-weight: 600;
  min-height: 42px;
  border-radius: 14px;
}

.cancel-workout-btn:hover {
  opacity: 1;
  background: rgba(255, 82, 82, 0.08);
}

/* Bottom Sheet Summary Styles */
.summary-sheet {
  padding: 14px clamp(20px, 4vw, 32px) 28px;
  background: #08172a !important;
  color: #f7fbff !important;
  border-top: 1px solid rgba(0, 207, 255, 0.3);
}

.sheet-drag-handle {
  width: 40px;
  height: 4px;
  border-radius: 999px;
  background: rgba(138, 171, 198, 0.35);
  margin: 0 auto 16px;
}

.sheet-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  margin-bottom: 20px;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 12px;
  margin-bottom: 24px;
}

.stat-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 16px 10px;
  border-radius: 16px;
  background: #041020;
  border: 1px solid rgba(126, 170, 205, 0.18);
}

.stat-value {
  font-size: 1.35rem;
  font-weight: 800;
  color: #f7fbff;
  line-height: 1.2;
}

.stat-value small {
  font-size: 0.85rem;
  font-weight: 600;
  color: #8aabc6;
}

.stat-label {
  margin-top: 4px;
  font-size: 0.7rem;
  font-weight: 700;
  letter-spacing: 0.1em;
  color: #8aabc6;
}

.group-share-section {
  padding: 16px;
  border-radius: 16px;
  background: rgba(4, 16, 32, 0.65);
  border: 1px solid rgba(126, 170, 205, 0.16);
  margin-bottom: 24px;
}

.group-share-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 4px;
}

.group-label {
  display: flex;
  align-items: center;
  font-size: 0.78rem;
  font-weight: 800;
  letter-spacing: 0.1em;
  color: #f7fbff;
}

.all-groups-checkbox {
  flex: none;
}

.all-groups-checkbox :deep(.v-label) {
  color: #f7fbff;
  font-size: 0.85rem;
  font-weight: 600;
  opacity: 1;
}

.group-chip {
  border-color: rgba(126, 170, 205, 0.28);
  font-weight: 600;
}

.group-member-count {
  margin-left: 6px;
  font-size: 0.78rem;
  opacity: 0.7;
}

.sheet-actions {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 12px;
}

.save-workout-btn {
  font-weight: 700;
  padding: 0 24px;
}

@media (max-width: 640px) {
  .form-row-top {
    grid-template-columns: 1fr;
  }

  .form-row-bottom {
    grid-template-columns: 1fr 1fr;
  }

  .form-row-bottom .add-set-btn {
    grid-column: span 2;
  }

  .set-values {
    gap: 14px;
  }

  .set-edit-inputs {
    max-width: none;
  }

  .stats-grid {
    grid-template-columns: 1fr;
  }

  .stat-box {
    flex-direction: row;
    justify-content: space-between;
    padding: 14px 18px;
  }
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
  min-width: 0;
  flex: 1;
  padding-inline: 0;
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

</style>