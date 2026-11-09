<template>
  <main class="login-page">
    <v-card class="login-card" rounded="xl" elevation="0">
      <div class="brand-mark">
        <v-icon icon="mdi-dumbbell" size="30" />
      </div>

      <p class="eyebrow">SPOTTR</p>
      <h1>Welcome back</h1>
      <p class="intro">
        Sign in and keep building consistency with your friends.
      </p>

      <v-form class="login-form" @submit.prevent="handleLogin">
        <v-text-field
          v-model="email"
          label="Email"
          type="email"
          autocomplete="email"
          prepend-inner-icon="mdi-email-outline"
          variant="outlined"
          color="primary"
          required
        />

        <v-text-field
          v-model="password"
          label="Password"
          :type="showPassword ? 'text' : 'password'"
          autocomplete="current-password"
          prepend-inner-icon="mdi-lock-outline"
          :append-inner-icon="showPassword ? 'mdi-eye-off' : 'mdi-eye'"
          variant="outlined"
          color="primary"
          required
          @click:append-inner="showPassword = !showPassword"
        />

        <v-alert
          v-if="errorMessage"
          class="error-message"
          type="error"
          variant="tonal"
          density="compact"
        >
          {{ errorMessage }}
        </v-alert>

        <v-btn
          class="submit-button"
          type="submit"
          color="primary"
          size="large"
          block
        >
          Sign in
        </v-btn>
      </v-form>

      <p class="login-footer">Your next session starts here.</p>
    </v-card>
  </main>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const email = ref('')
const password = ref('')
const showPassword = ref(false)
const errorMessage = ref('')

function handleLogin() {
  if (!email.value.trim() || !password.value.trim()) {
    errorMessage.value = 'Enter your email and password to continue.'
    return
  }

  errorMessage.value = ''
  router.push('/home')
}
</script>

<style scoped>
.login-page {
  display: grid;
  min-height: 100%;
  place-items: center;
  padding: 32px 20px;
  background:
    radial-gradient(circle at 15% 10%, rgba(0, 207, 255, 0.12), transparent 32%),
    #041020;
  color: #f7fbff;
}

.login-card {
  width: min(100%, 440px);
  padding: 36px;
  border: 1px solid rgba(126, 170, 205, 0.18);
  background: #08172a;
  color: #f7fbff;
}

.brand-mark {
  display: grid;
  width: 58px;
  height: 58px;
  margin-bottom: 24px;
  place-items: center;
  border-radius: 50%;
  background: linear-gradient(135deg, #00cfff, #328aff);
  color: white;
}

.eyebrow {
  margin: 0 0 8px;
  color: #00cfff;
  font-size: 0.8rem;
  font-weight: 800;
  letter-spacing: 0.16em;
}

h1 {
  margin: 0;
  font-size: clamp(2rem, 6vw, 2.6rem);
}

.intro {
  margin: 12px 0 28px;
  color: #8aabc6;
  line-height: 1.6;
}

.login-form {
  display: grid;
  gap: 8px;
}

.submit-button {
  min-height: 52px;
  margin-top: 4px;
  color: white;
  font-weight: 700;
}

.error-message {
  margin-bottom: 8px;
}

.login-footer {
  margin: 24px 0 0;
  color: #7899b5;
  text-align: center;
}

@media (max-width: 480px) {
  .login-card {
    padding: 28px 22px;
  }
}
</style>