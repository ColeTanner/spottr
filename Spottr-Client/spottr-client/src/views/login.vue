<template>
  <main class="login-page">
    <v-card class="login-card" rounded="xl" elevation="0">
      <div class="brand-mark">
        <v-icon icon="mdi-dumbbell" size="30" />
      </div>

      <p class="eyebrow">SPOTTR</p>
      <h1>{{ isSignUp ? 'Create account' : 'Welcome back' }}</h1>
      <p class="intro">
        {{ isSignUp ? 'Sign up to start tracking and building consistency with your friends.' : 'Sign in and keep building consistency with your friends.' }}
      </p>

      <v-form class="login-form" @submit.prevent="handleSubmit">
        <v-text-field
          v-if="isSignUp"
          v-model="username"
          label="Username"
          type="text"
          autocomplete="username"
          prepend-inner-icon="mdi-account-outline"
          variant="outlined"
          color="primary"
          :disabled="isLoading"
          required
        />

        <v-text-field
          v-model="email"
          :label="isSignUp ? 'Email' : 'Email or Username'"
          :type="isSignUp ? 'email' : 'text'"
          :autocomplete="isSignUp ? 'email' : 'username'"
          prepend-inner-icon="mdi-email-outline"
          variant="outlined"
          color="primary"
          :disabled="isLoading"
          required
        />

        <v-text-field
          v-model="password"
          label="Password"
          :type="showPassword ? 'text' : 'password'"
          :autocomplete="isSignUp ? 'new-password' : 'current-password'"
          prepend-inner-icon="mdi-lock-outline"
          :append-inner-icon="showPassword ? 'mdi-eye-off' : 'mdi-eye'"
          variant="outlined"
          color="primary"
          :disabled="isLoading"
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
          :loading="isLoading"
          :disabled="isLoading"
          block
        >
          {{ isSignUp ? 'Sign up' : 'Sign in' }}
        </v-btn>
      </v-form>

      <div class="toggle-mode-container">
        <span>{{ isSignUp ? 'Already have an account?' : "Don't have an account?" }}</span>
        <button type="button" class="toggle-mode-btn" :disabled="isLoading" @click="toggleMode">
          {{ isSignUp ? 'Sign in' : 'Sign up' }}
        </button>
      </div>

      <p class="login-footer">Your next session starts here.</p>
    </v-card>
  </main>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { userApi } from '@/Services/API'

const router = useRouter()

const isSignUp = ref(false)
const username = ref('')
const email = ref('')
const password = ref('')
const showPassword = ref(false)
const errorMessage = ref('')
const isLoading = ref(false)

function toggleMode() {
  isSignUp.value = !isSignUp.value
  errorMessage.value = ''
}

async function handleSubmit() {
  if (isSignUp.value) {
    await handleSignUp()
  } else {
    await handleLogin()
  }
}

async function handleLogin() {
  const loginIdentifier = email.value.trim()
  if (!loginIdentifier || !password.value.trim()) {
    errorMessage.value = 'Enter your email or username and password to continue.'
    return
  }

  try {
    isLoading.value = true
    errorMessage.value = ''

    const response = await userApi.login({
      username: loginIdentifier,
      password: password.value,
    })

    localStorage.setItem('userId', response.userId)
    localStorage.setItem('username', response.username)

    router.push('/home')
  } catch (err: any) {
    errorMessage.value = err.message || 'Invalid username or password.'
  } finally {
    isLoading.value = false
  }
}

async function handleSignUp() {
  if (!username.value.trim() || !email.value.trim() || !password.value.trim()) {
    errorMessage.value = 'Please provide a username, email, and password.'
    return
  }

  if (username.value.trim().length > 20) {
    errorMessage.value = 'Username must be 20 characters or fewer.'
    return
  }

  if (!email.value.includes('@')) {
    errorMessage.value = 'Please enter a valid email address.'
    return
  }

  try {
    isLoading.value = true
    errorMessage.value = ''

    const response = await userApi.createUser({
      username: username.value.trim(),
      email: email.value.trim(),
      passwordHash: password.value,
    })

    localStorage.setItem('userId', response.userId)
    localStorage.setItem('username', response.username)

    router.push('/home')
  } catch (err: any) {
    errorMessage.value = err.message || 'Account creation failed. Please try again.'
  } finally {
    isLoading.value = false
  }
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

.toggle-mode-container {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  margin-top: 20px;
  font-size: 0.9rem;
  color: #8aabc6;
}

.toggle-mode-btn {
  background: none;
  border: none;
  color: #00cfff;
  font-weight: 600;
  cursor: pointer;
  padding: 0;
  font-size: 0.9rem;
  text-decoration: underline;
  transition: color 0.2s;
}

.toggle-mode-btn:hover {
  color: #328aff;
}

.toggle-mode-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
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