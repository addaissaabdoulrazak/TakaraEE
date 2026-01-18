import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

// Pages
import LoginPage from '../pages/LoginPage.vue'
import ModulesPage from '../pages/ModulesPage.vue'
import SchoolYearsPage from '../pages/SchoolYearsPage.vue'
import DashboardLayout from '../layouts/DashboardLayout.vue'
import HomePage from '../pages/HomePage.vue'
import StudentsPage from '../pages/StudentsPage.vue'
import ClassroomsPage from '../pages/ClassroomsPage.vue'
import SubjectsPage from '../pages/SubjectsPage.vue'
import GradesPage from '../pages/GradesPage.vue'
import ReportCardsPage from '../pages/ReportCardsPage.vue'
import PeriodsPage from '../pages/PeriodsPage.vue'
import SettingsPage from '../pages/SettingsPage.vue'
import LevelsPage from '../pages/LevelsPage.vue'
import TimetablePage from '../pages/TimetablePage.vue'
import TeachersPage from '../pages/TeachersPage.vue'
import SessionsPage from '../pages/SessionsPage.vue'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: LoginPage,
    meta: { requiresAuth: false }
  },
  {
    path: '/',
    name: 'Modules',
    component: ModulesPage,
    meta: { requiresAuth: true }
  },
  {
    path: '/school-years',
    name: 'SchoolYears',
    component: SchoolYearsPage,
    meta: { requiresAuth: true }
  },
  {
    path: '/app',
    component: DashboardLayout,
    meta: { requiresAuth: true },
    children: [
      {
        path: '',
        name: 'Home',
        component: HomePage
      },
      {
        path: 'students',
        name: 'Students',
        component: StudentsPage
      },
      {
        path: 'classrooms',
        name: 'Classrooms',
        component: ClassroomsPage
      },
      {
        path: 'subjects',
        name: 'Subjects',
        component: SubjectsPage
      },
      {
        path: 'grades',
        name: 'Grades',
        component: GradesPage
      },
      {
        path: 'report-cards',
        name: 'ReportCards',
        component: ReportCardsPage
      },
      {
        path: 'periods',
        name: 'Periods',
        component: PeriodsPage
      },
      {
        path: 'levels',
        name: 'Levels',
        component: LevelsPage
      },
      {
        path: 'timetable',
        name: 'Timetable',
        component: TimetablePage
      },
      {
        path: 'teachers',
        name: 'Teachers',
        component: TeachersPage
      },
      {
        path: 'sessions',
        name: 'Sessions',
        component: SessionsPage
      },
      {
        path: 'settings',
        name: 'Settings',
        component: SettingsPage
      }
    ]
  },
  // Route directe pour paramètres depuis les modules
  {
    path: '/settings',
    component: DashboardLayout,
    meta: { requiresAuth: true },
    children: [{ path: '', component: SettingsPage }]
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Navigation guard pour l'authentification
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next('/login')
  } else if (to.path === '/login' && authStore.isAuthenticated) {
    next('/')
  } else {
    next()
  }
})

export default router
