import { createRouter, createWebHistory } from 'vue-router'

import GroupWorkout from '@/views/groupworkout.vue'
import Home from '@/views/home.vue'
import Login from '@/views/login.vue'
import Workout from '@/views/workout.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: '/login' },
    { path: '/login', name: 'login', component: Login },
    { path: '/home', name: 'home', component: Home },
    { path: '/workout', name: 'workout', component: Workout },
    { path: '/groupworkout', name: 'groupworkout', component: GroupWorkout },
    { path: '/:pathMatch(.*)*', redirect: '/login' },
  ],
})

export default router