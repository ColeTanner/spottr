<template>
  <div class="dashboard-page">
    <header class="dashboard-header">
      <div class="brand-block">
        <v-avatar class="user-avatar" size="72">
          M
        </v-avatar>

        <h1>My<br />Dashboard</h1>
      </div>

      <nav class="top-nav" aria-label="Dashboard navigation">
        <v-btn class="top-link" variant="text" to="/groupworkout">
          Groups
        </v-btn>

        <a class="top-link anchor-link" href="#goal-progress">
          Goals
        </a>

        <v-btn class="top-link" variant="text" to="/groupworkout">
          Friends
        </v-btn>

        <v-btn
          class="header-icon"
          icon
          variant="text"
          aria-label="Notifications"
          @click="notificationsOpen = true"
        >
          <v-icon icon="mdi-bell-outline" />
        </v-btn>

        <v-btn
          class="header-icon"
          icon
          variant="text"
          aria-label="Search"
          @click="searchOpen = true"
        >
          <v-icon icon="mdi-magnify" />
        </v-btn>
      </nav>
    </header>

    <main class="dashboard-content">
      <section class="groups-section">
        <div class="section-heading">
          <h2>Groups</h2>

          <v-btn
            class="see-all"
            variant="text"
            to="/groupworkout"
            append-icon="mdi-chevron-right"
          >
            See all
          </v-btn>
        </div>

        <div class="group-scroll">
          <v-card
            v-for="group in groups"
            :key="group.name"
            class="group-card"
            rounded="xl"
            elevation="0"
          >
            <h3>{{ group.name }}</h3>
            <p class="group-type">{{ group.type }}</p>

            <p class="days-left">
              <v-icon icon="mdi-clock-outline" size="20" />
              {{ group.daysLeft }} days left
            </p>

            <div class="progress-labels">
              <span>{{ group.done }}/{{ group.total }} done</span>
              <strong>{{ Math.round((group.done / group.total) * 100) }}%</strong>
            </div>

            <v-progress-linear
              :model-value="(group.done / group.total) * 100"
              color="primary"
              height="9"
              rounded
            />
          </v-card>
        </div>
      </section>

      <section id="goal-progress" class="stats-grid" aria-label="Weekly stats">
        <v-card
          v-for="stat in weeklyStats"
          :key="stat.label"
          class="stat-card"
          rounded="xl"
          elevation="0"
        >
          <v-icon :icon="stat.icon" class="stat-icon" size="28" />
          <span class="stat-label">{{ stat.label }}</span>
          <strong class="stat-value">{{ stat.value }}</strong>
        </v-card>

        <v-card class="stat-card consistency-card" rounded="xl" elevation="0">
          <v-progress-circular
            :model-value="80"
            color="primary"
            :size="82"
            :width="8"
          />
          <span class="stat-label">Consistency</span>
          <strong class="stat-value">4/5 days</strong>
        </v-card>
      </section>

      <section class="trophy-section">
        <div class="section-heading">
          <h2>Trophy Case <v-icon icon="mdi-lightning-bolt" color="primary" /></h2>
        </div>

        <div class="trophy-row">
          <div v-for="trophy in trophies" :key="trophy.name" class="trophy-item">
            <div class="trophy-icon">{{ trophy.emoji }}</div>
            <strong>{{ trophy.name }}</strong>
          </div>

          <v-btn class="start-session" rounded="xl" @click="router.push('/workout')">
            <span class="plus-circle">
              <v-icon icon="mdi-plus" size="36" />
            </span>
            <span>Start Session</span>
          </v-btn>
        </div>
      </section>
    </main>

    <nav class="bottom-nav" aria-label="Main navigation">
      <v-btn class="bottom-link active-link" variant="text" to="/home">
        <v-icon icon="mdi-home-outline" />
        <span>Home</span>
      </v-btn>

      <v-btn class="bottom-link" variant="text" to="/workout">
        <v-icon icon="mdi-dumbbell" />
        <span>Workouts</span>
      </v-btn>

      <v-btn class="bottom-link" variant="text" to="/groupworkout">
        <v-icon icon="mdi-account-group-outline" />
        <span>Community</span>
      </v-btn>

      <v-btn class="bottom-link" variant="text" @click="profileOpen = true">
        <v-icon icon="mdi-account-outline" />
        <span>Profile</span>
      </v-btn>
    </nav>

    <v-dialog v-model="searchOpen" max-width="460">
      <v-card class="dialog-card" rounded="xl">
        <v-card-title>Search Spottr</v-card-title>
        <v-card-text>
          <v-text-field
            v-model="searchText"
            label="Search groups or friends"
            prepend-inner-icon="mdi-magnify"
            variant="outlined"
            autofocus
          />
        </v-card-text>
      </v-card>
    </v-dialog>

    <v-dialog v-model="notificationsOpen" max-width="380">
      <v-card class="dialog-card" rounded="xl">
        <v-card-title>Notifications</v-card-title>
        <v-card-text class="muted-text">
          You’re all caught up.
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn variant="text" @click="notificationsOpen = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-dialog v-model="profileOpen" max-width="380">
      <v-card class="dialog-card" rounded="xl">
        <v-card-title>Profile</v-card-title>
        <v-card-text class="muted-text">
          Signed in as M. You can connect this menu to your account screen later.
        </v-card-text>
        <v-card-actions>
          <v-btn variant="text" to="/login">Sign out</v-btn>
          <v-spacer />
          <v-btn variant="text" @click="profileOpen = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const groups = [
  { name: 'Morning Warriors', type: 'Strength training', done: 4, total: 10, daysLeft: 4 },
  { name: 'Iron Squad', type: 'Weekly challenge', done: 7, total: 10, daysLeft: 12 },
  { name: 'Endurance Club', type: 'Cardio challenge', done: 9, total: 10, daysLeft: 2 },
]

const weeklyStats = [
  { label: 'Tonnage', value: '42,500 lbs', icon: 'mdi-dumbbell' },
  { label: 'Sessions', value: '4', icon: 'mdi-calendar-outline' },
  { label: 'Time', value: '4h 15m', icon: 'mdi-clock-outline' },
]

const trophies = [
  { name: 'Iron Mule', emoji: '🫏' },
  { name: 'Clockwork', emoji: '⚙️' },
  { name: 'Early Bird', emoji: '🐦' },
]

const searchOpen = ref(false)
const notificationsOpen = ref(false)
const profileOpen = ref(false)
const searchText = ref('')
</script>

<style scoped>
.dashboard-page {
  min-height: 100%;
  padding-bottom: 104px;
  background: #041020;
  color: #f7fbff;
}

.dashboard-header {
  display: flex;
  min-height: 164px;
  align-items: center;
  justify-content: space-between;
  gap: 24px;
  padding: 28px clamp(20px, 5vw, 56px);
  border-bottom: 1px solid rgba(126, 170, 205, 0.16);
}

.brand-block {
  display: flex;
  align-items: center;
  gap: 22px;
  flex-shrink: 0;
}

.brand-block h1 {
  margin: 0;
  font-size: clamp(1.6rem, 4vw, 2rem);
  line-height: 1.35;
}

.user-avatar {
  background: linear-gradient(135deg, #00cfff, #328aff);
  color: white;
  font-size: 1.8rem;
  font-weight: 800;
}

.top-nav {
  display: flex;
  align-items: center;
  gap: 8px;
}

.top-link {
  color: #8aabc6;
  font-size: 1rem;
  font-weight: 700;
}

.anchor-link {
  padding: 8px 12px;
  text-decoration: none;
}

.header-icon {
  color: #8aabc6;
}

.dashboard-content {
  width: min(100%, 1200px);
  margin: 0 auto;
}

.groups-section {
  padding: 26px clamp(20px, 5vw, 56px) 30px;
  border-top: 3px solid rgba(0, 207, 255, 0.2);
  border-bottom: 3px solid rgba(0, 207, 255, 0.2);
  background:
    radial-gradient(circle at 10% 20%, rgba(0, 207, 255, 0.08), transparent 30%),
    #092044;
}

.section-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 18px;
}

.section-heading h2 {
  margin: 0;
  font-size: clamp(1.45rem, 4vw, 1.8rem);
}

.see-all {
  color: #00d5ff;
  font-weight: 700;
}

.group-scroll {
  display: flex;
  gap: 18px;
  overflow-x: auto;
  padding: 4px 0 6px;
  scrollbar-width: thin;
}

.group-card {
  display: flex;
  min-width: 270px;
  min-height: 250px;
  flex-direction: column;
  padding: 22px;
  border: 1px solid rgba(0, 207, 255, 0.25);
  background: #061429;
  color: #f7fbff;
}

.group-card h3 {
  margin: 0;
  font-size: 1.35rem;
}

.group-type {
  margin: 6px 0 18px;
  color: #8aabc6;
  font-weight: 600;
}

.days-left {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: auto 0 18px;
  color: #00d5ff;
  font-weight: 700;
}

.progress-labels {
  display: flex;
  justify-content: space-between;
  margin-bottom: 10px;
  color: #8aabc6;
  font-weight: 600;
}

.progress-labels strong {
  color: white;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 0;
  margin: 38px clamp(20px, 5vw, 56px);
  overflow: hidden;
  border: 1px solid rgba(126, 170, 205, 0.18);
  border-radius: 28px;
  background: #07172b;
}

.stat-card {
  display: flex;
  min-height: 190px;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  border-right: 1px solid rgba(126, 170, 205, 0.16);
  border-radius: 0;
  background: transparent;
  color: #f7fbff;
}

.stat-card:last-child {
  border-right: 0;
}

.stat-icon {
  color: #00cfff;
}

.stat-label {
  color: #8aabc6;
  font-weight: 600;
}

.stat-value {
  font-size: clamp(1rem, 2.5vw, 1.5rem);
}

.consistency-card {
  gap: 8px;
}

.trophy-section {
  margin: 0 clamp(20px, 5vw, 56px);
  padding: 30px 0;
  border-top: 1px solid rgba(126, 170, 205, 0.16);
}

.trophy-row {
  display: flex;
  align-items: center;
  gap: 24px;
}

.trophy-item {
  display: flex;
  min-width: 112px;
  flex-direction: column;
  align-items: center;
  gap: 12px;
  text-align: center;
}

.trophy-icon {
  display: grid;
  width: 94px;
  height: 94px;
  place-items: center;
  border: 3px solid rgba(0, 207, 255, 0.48);
  border-radius: 50%;
  background: #071a32;
  font-size: 2.2rem;
}

.start-session {
  display: flex;
  min-width: 140px;
  flex-direction: column;
  gap: 8px;
  margin-left: auto;
  color: #f7fbff;
  font-weight: 700;
}

.plus-circle {
  display: grid;
  width: 82px;
  height: 82px;
  place-items: center;
  border-radius: 50%;
  background: linear-gradient(135deg, #00cfff, #328aff);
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
  min-width: 70px;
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

.dialog-card {
  background: #08172a;
  color: #f7fbff;
}

.muted-text {
  color: #8aabc6;
}

@media (max-width: 760px) {
  .dashboard-header {
    min-height: 130px;
    padding-top: 20px;
    padding-bottom: 20px;
  }

  .top-nav {
    gap: 0;
  }

  .top-link {
    display: none;
  }

  .group-card {
    min-width: 250px;
  }

  .stats-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    border-radius: 22px;
  }

  .stat-card {
    min-height: 150px;
    border-bottom: 1px solid rgba(126, 170, 205, 0.16);
  }

  .stat-card:nth-child(2) {
    border-right: 0;
  }

  .stat-card:nth-child(3),
  .stat-card:nth-child(4) {
    border-bottom: 0;
  }

  .trophy-row {
    flex-wrap: wrap;
    justify-content: center;
  }

  .start-session {
    margin: 12px auto 0;
  }
}

@media (max-width: 420px) {
  .brand-block {
    gap: 14px;
  }

  .user-avatar {
    width: 58px !important;
    height: 58px !important;
  }

  .trophy-item {
    min-width: 90px;
    font-size: 0.85rem;
  }

  .trophy-icon {
    width: 76px;
    height: 76px;
  }
}
</style>