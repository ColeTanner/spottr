import { createRouter, createWebHistory } from 'vue-router'

import Friends from '@/views/friends.vue'
import Goals from '@/views/goals.vue'
import GroupWorkout from '@/views/groupworkout.vue'
import Groups from '@/views/groups.vue'
import Home from '@/views/home.vue'
import Login from '@/views/login.vue'
import Profile from '@/views/profile.vue'
import Workout from '@/views/workout.vue'
import WorkoutHistory from '@/views/WorkoutHIstory.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: '/login' },
    { path: '/login', name: 'login', component: Login },
    { path: '/home', name: 'home', component: Home },
    { path: '/groups', name: 'groups', component: Groups },
    { path: '/goals', name: 'goals', component: Goals },
    { path: '/friends', name: 'friends', component: Friends },
    { path: '/profile', name: 'profile', component: Profile },
    { path: '/workout', name: 'workout', component: Workout },
    { path: '/workouts', name: 'workouts', component: WorkoutHistory },
    { path: '/groupworkout', name: 'groupworkout', component: GroupWorkout },
    { path: '/:pathMatch(.*)*', redirect: '/login' },
  ],
})

export default router