<template>
  <main class="group-page">
    <header class="page-header">
      <v-btn class="back-button" icon variant="text" to="/home" aria-label="Back to dashboard">
        <v-icon icon="mdi-arrow-left" />
      </v-btn>

      <div>
        <p class="eyebrow">SPOTTR COMMUNITY</p>
        <h1>Group workout</h1>
      </div>
    </header>

    <section class="group-content">
      <v-card class="panel group-overview" rounded="xl" elevation="0">
        <div class="overview-top">
          <div>
            <p class="eyebrow">YOUR GROUP</p>
            <h2>Morning Warriors</h2>
            <p class="muted">Strength training · 10 members</p>
          </div>

          <div class="group-badge">
            <v-icon icon="mdi-account-group-outline" size="34" />
          </div>
        </div>

        <div class="challenge-row">
          <span>Weekly challenge</span>
          <strong>7 of 10 workouts</strong>
        </div>

        <v-progress-linear
          :model-value="70"
          color="primary"
          height="10"
          rounded
        />

        <div class="overview-bottom">
          <span><v-icon icon="mdi-clock-outline" size="18" /> 4 days left</span>
          <span>70% complete</span>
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

        <div class="member-list">
          <div v-for="member in members" :key="member.name" class="member-row">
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
          Finish a workout to make progress on this week’s challenge.
        </p>
      </v-card>
    </section>
  </main>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()

const members = [
  { rank: 1, initials: 'JL', name: 'Jordan Lee', workouts: 5, points: 520 },
  { rank: 2, initials: 'AM', name: 'Alex Morgan', workouts: 4, points: 440 },
  { rank: 3, initials: 'MC', name: 'Morgan Chen', workouts: 3, points: 360 },
  { rank: 4, initials: 'GA', name: 'You', workouts: 2, points: 280 },
]
</script>

<style scoped>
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