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
          Track your exercises, sets, reps, and weight as you go.
        </p>

        <v-btn
          :color="workoutActive ? 'error' : 'primary'"
          size="large"
          @click="toggleWorkout"
        >
          <v-icon
            :icon="workoutActive ? 'mdi-stop-circle-outline' : 'mdi-play-circle-outline'"
            start
          />
          {{ workoutActive ? 'Finish Workout' : 'Start Workout' }}
        </v-btn>

        <v-alert v-if="workoutComplete" class="completion-alert" type="success" variant="tonal">
          Workout completed.
        </v-alert>
      </v-card>

      <v-card class="panel" rounded="xl" elevation="0">
        <div class="panel-heading">
          <div>
            <p class="eyebrow">LOG ACTIVITY</p>
            <h2>Add an exercise</h2>
          </div>
        </div>

        <v-select
          v-model="activityType"
          :items="activityTypes"
          label="Activity type"
          variant="outlined"
        />

        <template v-if="activityType === 'Strength'">
          <v-text-field
            v-model="exerciseName"
            label="Exercise"
            placeholder="e.g. Bench press"
            variant="outlined"
          />

          <div class="input-row">
            <v-text-field
              v-model.number="weight"
              label="Weight (lbs)"
              type="number"
              min="0"
              variant="outlined"
            />

            <v-text-field
              v-model.number="reps"
              label="Reps"
              type="number"
              min="1"
              variant="outlined"
            />
          </div>

          <v-alert v-if="formError" type="error" variant="tonal" density="compact">
            {{ formError }}
          </v-alert>

          <v-btn color="primary" variant="tonal" @click="addSet">
            <v-icon icon="mdi-plus" start />
            Add set
          </v-btn>

          <div v-if="loggedSets.length" class="set-list">
            <div v-for="set in loggedSets" :key="set.number" class="set-row">
              <strong>Set {{ set.number }}</strong>
              <span>{{ set.weight }} lbs</span>
              <span>{{ set.reps }} reps</span>
            </div>
          </div>
        </template>

        <template v-else>
          <div class="input-row">
            <v-text-field
              v-model.number="distance"
              label="Distance (miles)"
              type="number"
              min="0"
              step="0.1"
              variant="outlined"
            />

            <v-text-field
              v-model.number="duration"
              label="Time (minutes)"
              type="number"
              min="0"
              variant="outlined"
            />
          </div>

          <p class="muted">Enter the distance and duration for your cardio session.</p>
        </template>
      </v-card>
    </section>
  </main>
</template>

<script setup lang="ts">
import { ref } from 'vue'

type ActivityType = 'Strength' | 'Cardio'

type LoggedSet = {
  number: number
  weight: number
  reps: number
}

const activityTypes: ActivityType[] = ['Strength', 'Cardio']
const activityType = ref<ActivityType>('Strength')

const workoutActive = ref(false)
const workoutComplete = ref(false)

const exerciseName = ref('')
const weight = ref<number | null>(null)
const reps = ref<number | null>(null)
const formError = ref('')
const loggedSets = ref<LoggedSet[]>([])

const distance = ref<number | null>(null)
const duration = ref<number | null>(null)

function toggleWorkout() {
  workoutActive.value = !workoutActive.value
  workoutComplete.value = !workoutActive.value
}

function addSet() {
  if (!exerciseName.value.trim()) {
    formError.value = 'Enter an exercise name first.'
    return
  }

  if (!reps.value || reps.value < 1) {
    formError.value = 'Enter at least one rep.'
    return
  }

  loggedSets.value.push({
    number: loggedSets.value.length + 1,
    weight: weight.value ?? 0,
    reps: reps.value,
  })

  formError.value = ''
  weight.value = null
  reps.value = null
}
</script>

<style scoped>
.workout-page {
  min-height: 100%;
  padding: 24px clamp(18px, 5vw, 56px) 48px;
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
.panel h2 {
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

.completion-alert {
  margin-top: 18px;
}

.input-row {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 14px;
}

.set-list {
  display: grid;
  gap: 8px;
  margin-top: 18px;
}

.set-row {
  display: grid;
  grid-template-columns: 1fr 1fr 1fr;
  gap: 12px;
  padding: 14px;
  border: 1px solid rgba(126, 170, 205, 0.16);
  border-radius: 12px;
  color: #8aabc6;
}

.set-row strong {
  color: #f7fbff;
}

@media (max-width: 520px) {
  .input-row {
    grid-template-columns: 1fr;
    gap: 0;
  }

  .set-row {
    font-size: 0.9rem;
  }
}
</style>