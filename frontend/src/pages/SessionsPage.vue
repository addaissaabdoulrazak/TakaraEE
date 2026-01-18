<script setup>
import { ref, computed } from 'vue'

// Configuration des créneaux par défaut
const sessions = ref([
  { id: 1, order: 1, startTime: '07:30', endTime: '08:30', type: 'course', label: '1ère heure' },
  { id: 2, order: 2, startTime: '08:30', endTime: '09:30', type: 'course', label: '2ème heure' },
  { id: 3, order: 3, startTime: '09:30', endTime: '10:00', type: 'break', label: 'Récréation' },
  { id: 4, order: 4, startTime: '10:00', endTime: '11:00', type: 'course', label: '3ème heure' },
  { id: 5, order: 5, startTime: '11:00', endTime: '12:00', type: 'course', label: '4ème heure' },
  { id: 6, order: 6, startTime: '12:00', endTime: '13:00', type: 'course', label: '5ème heure' },
  { id: 7, order: 7, startTime: '13:00', endTime: '15:00', type: 'lunch', label: 'Pause déjeuner' },
  { id: 8, order: 8, startTime: '15:00', endTime: '16:00', type: 'course', label: '6ème heure' },
  { id: 9, order: 9, startTime: '16:00', endTime: '17:00', type: 'course', label: '7ème heure' },
  { id: 10, order: 10, startTime: '17:00', endTime: '18:00', type: 'course', label: '8ème heure' }
])

// Jours de la semaine
const weekDays = ref([
  { id: 1, code: 'LUN', name: 'Lundi', active: true },
  { id: 2, code: 'MAR', name: 'Mardi', active: true },
  { id: 3, code: 'MER', name: 'Mercredi', active: true },
  { id: 4, code: 'JEU', name: 'Jeudi', active: true },
  { id: 5, code: 'VEN', name: 'Vendredi', active: true },
  { id: 6, code: 'SAM', name: 'Samedi', active: false },
  { id: 7, code: 'DIM', name: 'Dimanche', active: false }
])

// Types de séances
const sessionTypes = [
  { value: 'course', label: 'Cours', color: 'bg-blue-100 text-blue-700', icon: 'book' },
  { value: 'break', label: 'Récréation', color: 'bg-green-100 text-green-700', icon: 'sun' },
  { value: 'lunch', label: 'Pause déjeuner', color: 'bg-orange-100 text-orange-700', icon: 'utensils' }
]

// Configuration générale
const config = ref({
  schoolStartTime: '07:30',
  schoolEndTime: '18:00',
  defaultSessionDuration: 60, // minutes
  breakDuration: 30, // minutes
  lunchDuration: 120 // minutes
})

// Modal
const showSessionModal = ref(false)
const editingSession = ref(null)
const newSession = ref({
  order: 1,
  startTime: '',
  endTime: '',
  type: 'course',
  label: ''
})

// Computed
const courseSessions = computed(() => sessions.value.filter(s => s.type === 'course'))
const breakSessions = computed(() => sessions.value.filter(s => s.type === 'break' || s.type === 'lunch'))
const activeDays = computed(() => weekDays.value.filter(d => d.active))

const getSessionTypeInfo = (type) => {
  return sessionTypes.find(t => t.value === type) || sessionTypes[0]
}

const formatTime = (time) => {
  return time
}

const calculateDuration = (start, end) => {
  const [startH, startM] = start.split(':').map(Number)
  const [endH, endM] = end.split(':').map(Number)
  const startMinutes = startH * 60 + startM
  const endMinutes = endH * 60 + endM
  return endMinutes - startMinutes
}

// CRUD Séances
const openAddSession = () => {
  editingSession.value = null
  const lastSession = sessions.value[sessions.value.length - 1]
  newSession.value = {
    order: sessions.value.length + 1,
    startTime: lastSession ? lastSession.endTime : config.value.schoolStartTime,
    endTime: '',
    type: 'course',
    label: ''
  }
  // Calculer l'heure de fin automatiquement
  const [h, m] = newSession.value.startTime.split(':').map(Number)
  const endMinutes = h * 60 + m + config.value.defaultSessionDuration
  const endH = Math.floor(endMinutes / 60)
  const endM = endMinutes % 60
  newSession.value.endTime = `${String(endH).padStart(2, '0')}:${String(endM).padStart(2, '0')}`
  showSessionModal.value = true
}

const openEditSession = (session) => {
  editingSession.value = session
  newSession.value = { ...session }
  showSessionModal.value = true
}

const saveSession = () => {
  if (editingSession.value) {
    const index = sessions.value.findIndex(s => s.id === editingSession.value.id)
    if (index !== -1) {
      sessions.value[index] = { ...newSession.value, id: editingSession.value.id }
    }
  } else {
    sessions.value.push({
      id: Date.now(),
      ...newSession.value
    })
  }
  // Réordonner
  sessions.value.sort((a, b) => {
    const timeA = a.startTime.split(':').map(Number)
    const timeB = b.startTime.split(':').map(Number)
    return (timeA[0] * 60 + timeA[1]) - (timeB[0] * 60 + timeB[1])
  })
  sessions.value.forEach((s, i) => s.order = i + 1)
  showSessionModal.value = false
}

const deleteSession = (session) => {
  if (confirm(`Supprimer la séance "${session.label}" ?`)) {
    sessions.value = sessions.value.filter(s => s.id !== session.id)
    sessions.value.forEach((s, i) => s.order = i + 1)
  }
}

const toggleDay = (day) => {
  day.active = !day.active
}

// Générer les créneaux automatiquement
const generateDefaultSessions = () => {
  if (!confirm('Régénérer tous les créneaux par défaut ? Les créneaux actuels seront supprimés.')) return
  
  sessions.value = []
  let currentTime = config.value.schoolStartTime
  let order = 1
  let courseNumber = 1
  
  const addMinutes = (time, minutes) => {
    const [h, m] = time.split(':').map(Number)
    const total = h * 60 + m + minutes
    return `${String(Math.floor(total / 60)).padStart(2, '0')}:${String(total % 60).padStart(2, '0')}`
  }
  
  // Matin
  for (let i = 0; i < 2; i++) {
    sessions.value.push({
      id: Date.now() + order,
      order: order++,
      startTime: currentTime,
      endTime: addMinutes(currentTime, config.value.defaultSessionDuration),
      type: 'course',
      label: `${courseNumber++}${courseNumber === 2 ? 'ère' : 'ème'} heure`
    })
    currentTime = addMinutes(currentTime, config.value.defaultSessionDuration)
  }
  
  // Récréation
  sessions.value.push({
    id: Date.now() + order,
    order: order++,
    startTime: currentTime,
    endTime: addMinutes(currentTime, config.value.breakDuration),
    type: 'break',
    label: 'Récréation'
  })
  currentTime = addMinutes(currentTime, config.value.breakDuration)
  
  // Suite matin
  for (let i = 0; i < 3; i++) {
    sessions.value.push({
      id: Date.now() + order,
      order: order++,
      startTime: currentTime,
      endTime: addMinutes(currentTime, config.value.defaultSessionDuration),
      type: 'course',
      label: `${courseNumber++}ème heure`
    })
    currentTime = addMinutes(currentTime, config.value.defaultSessionDuration)
  }
  
  // Pause déjeuner
  sessions.value.push({
    id: Date.now() + order,
    order: order++,
    startTime: currentTime,
    endTime: addMinutes(currentTime, config.value.lunchDuration),
    type: 'lunch',
    label: 'Pause déjeuner'
  })
  currentTime = addMinutes(currentTime, config.value.lunchDuration)
  
  // Après-midi
  while (currentTime < config.value.schoolEndTime) {
    const endTime = addMinutes(currentTime, config.value.defaultSessionDuration)
    if (endTime > config.value.schoolEndTime) break
    sessions.value.push({
      id: Date.now() + order,
      order: order++,
      startTime: currentTime,
      endTime: endTime,
      type: 'course',
      label: `${courseNumber++}ème heure`
    })
    currentTime = endTime
  }
}

// Mise à jour du label selon le type
const updateLabelByType = () => {
  if (newSession.value.type === 'break') {
    newSession.value.label = 'Récréation'
  } else if (newSession.value.type === 'lunch') {
    newSession.value.label = 'Pause déjeuner'
  } else if (!editingSession.value) {
    const courseCount = sessions.value.filter(s => s.type === 'course').length + 1
    newSession.value.label = `${courseCount}${courseCount === 1 ? 'ère' : 'ème'} heure`
  }
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Configuration des Séances</h1>
        <p class="text-gray-500 mt-1">Définissez les créneaux horaires de l'emploi du temps</p>
      </div>
      <div class="flex items-center gap-2">
        <button @click="generateDefaultSessions" class="flex items-center space-x-2 px-4 py-2.5 border border-gray-300 rounded-lg hover:bg-gray-50 transition-colors">
          <svg class="w-5 h-5 text-gray-500" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
          </svg>
          <span>Régénérer</span>
        </button>
        <button @click="openAddSession" class="flex items-center space-x-2 px-4 py-2.5 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors shadow-md">
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
          </svg>
          <span>Nouvelle séance</span>
        </button>
      </div>
    </div>

    <!-- Configuration générale -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
      <h2 class="text-lg font-semibold text-gray-900 mb-4 flex items-center gap-2">
        <svg class="w-5 h-5 text-niger-orange" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
        Horaires de l'établissement
      </h2>
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Heure de début</label>
          <input v-model="config.schoolStartTime" type="time" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Heure de fin</label>
          <input v-model="config.schoolEndTime" type="time" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Durée cours (min)</label>
          <input v-model.number="config.defaultSessionDuration" type="number" min="30" max="120" step="5" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Récréation (min)</label>
          <input v-model.number="config.breakDuration" type="number" min="10" max="60" step="5" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Pause déj. (min)</label>
          <input v-model.number="config.lunchDuration" type="number" min="30" max="180" step="15" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" />
        </div>
      </div>
    </div>

    <!-- Jours de la semaine -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
      <h2 class="text-lg font-semibold text-gray-900 mb-4 flex items-center gap-2">
        <svg class="w-5 h-5 text-niger-orange" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
        </svg>
        Jours de classe
      </h2>
      <div class="flex flex-wrap gap-3">
        <button v-for="day in weekDays" :key="day.id" @click="toggleDay(day)" :class="['flex items-center gap-2 px-4 py-2.5 rounded-lg border-2 transition-all', day.active ? 'border-niger-green bg-green-50 text-niger-green' : 'border-gray-200 bg-gray-50 text-gray-400']">
          <div :class="['w-4 h-4 rounded-full flex items-center justify-center', day.active ? 'bg-niger-green' : 'bg-gray-300']">
            <svg v-if="day.active" class="w-3 h-3 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M5 13l4 4L19 7" />
            </svg>
          </div>
          <span class="font-medium">{{ day.name }}</span>
        </button>
      </div>
      <p class="text-sm text-gray-500 mt-3">
        <span class="font-medium text-niger-green">{{ activeDays.length }} jour{{ activeDays.length > 1 ? 's' : '' }}</span> de classe par semaine
      </p>
    </div>

    <!-- Statistiques -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-4">
        <div class="flex items-center gap-3">
          <div class="w-12 h-12 bg-blue-100 rounded-lg flex items-center justify-center">
            <svg class="w-6 h-6 text-blue-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253" />
            </svg>
          </div>
          <div>
            <p class="text-2xl font-bold text-gray-900">{{ courseSessions.length }}</p>
            <p class="text-sm text-gray-500">Heures de cours/jour</p>
          </div>
        </div>
      </div>
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-4">
        <div class="flex items-center gap-3">
          <div class="w-12 h-12 bg-green-100 rounded-lg flex items-center justify-center">
            <svg class="w-6 h-6 text-green-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 3v1m0 16v1m9-9h-1M4 12H3m15.364 6.364l-.707-.707M6.343 6.343l-.707-.707m12.728 0l-.707.707M6.343 17.657l-.707.707M16 12a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
          </div>
          <div>
            <p class="text-2xl font-bold text-gray-900">{{ breakSessions.length }}</p>
            <p class="text-sm text-gray-500">Pauses/jour</p>
          </div>
        </div>
      </div>
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-4">
        <div class="flex items-center gap-3">
          <div class="w-12 h-12 bg-purple-100 rounded-lg flex items-center justify-center">
            <svg class="w-6 h-6 text-purple-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
          </div>
          <div>
            <p class="text-2xl font-bold text-gray-900">{{ courseSessions.length * activeDays.length }}</p>
            <p class="text-sm text-gray-500">Heures/semaine</p>
          </div>
        </div>
      </div>
    </div>

    <!-- Liste des créneaux -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
      <div class="p-4 border-b border-gray-200">
        <h2 class="text-lg font-semibold text-gray-900">Créneaux horaires</h2>
      </div>
      <div class="divide-y divide-gray-100">
        <div v-for="session in sessions" :key="session.id" :class="['flex items-center justify-between p-4 hover:bg-gray-50 transition-colors', session.type !== 'course' ? 'bg-gray-50/50' : '']">
          <div class="flex items-center gap-4">
            <!-- Numéro d'ordre -->
            <div class="w-8 h-8 bg-gray-100 rounded-full flex items-center justify-center text-gray-500 font-medium text-sm">
              {{ session.order }}
            </div>
            <!-- Horaires -->
            <div class="flex items-center gap-2 min-w-[140px]">
              <span class="font-mono text-lg font-semibold text-gray-900">{{ session.startTime }}</span>
              <svg class="w-4 h-4 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 8l4 4m0 0l-4 4m4-4H3" />
              </svg>
              <span class="font-mono text-lg font-semibold text-gray-900">{{ session.endTime }}</span>
            </div>
            <!-- Type badge -->
            <span :class="['px-3 py-1 rounded-full text-sm font-medium', getSessionTypeInfo(session.type).color]">
              {{ getSessionTypeInfo(session.type).label }}
            </span>
            <!-- Label -->
            <span class="text-gray-600">{{ session.label }}</span>
            <!-- Durée -->
            <span class="text-sm text-gray-400 bg-gray-100 px-2 py-0.5 rounded">
              {{ calculateDuration(session.startTime, session.endTime) }} min
            </span>
          </div>
          <!-- Actions -->
          <div class="flex items-center gap-1">
            <button @click="openEditSession(session)" class="p-2 text-gray-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
              </svg>
            </button>
            <button @click="deleteSession(session)" class="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
              </svg>
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Aperçu visuel -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
      <h2 class="text-lg font-semibold text-gray-900 mb-4">Aperçu de la journée</h2>
      <div class="flex gap-1 h-16 rounded-lg overflow-hidden">
        <div v-for="session in sessions" :key="session.id" :style="{ flex: calculateDuration(session.startTime, session.endTime) }" :class="['flex items-center justify-center text-xs font-medium', session.type === 'course' ? 'bg-blue-500 text-white' : session.type === 'break' ? 'bg-green-400 text-white' : 'bg-orange-400 text-white']" :title="`${session.label} (${session.startTime} - ${session.endTime})`">
          <span class="truncate px-1">{{ session.type === 'course' ? session.order : '' }}</span>
        </div>
      </div>
      <div class="flex justify-between text-xs text-gray-500 mt-2">
        <span>{{ config.schoolStartTime }}</span>
        <span>{{ config.schoolEndTime }}</span>
      </div>
    </div>

    <!-- Modal Séance -->
    <div v-if="showSessionModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <div class="fixed inset-0 bg-black/50" @click="showSessionModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-md w-full p-6 z-10">
          <h3 class="text-lg font-bold text-gray-900 mb-6">{{ editingSession ? 'Modifier la séance' : 'Nouvelle séance' }}</h3>
          <form @submit.prevent="saveSession" class="space-y-4">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Type de séance *</label>
              <div class="grid grid-cols-3 gap-2">
                <button v-for="type in sessionTypes" :key="type.value" type="button" @click="newSession.type = type.value; updateLabelByType()" :class="['p-3 rounded-lg border-2 transition-all text-center', newSession.type === type.value ? 'border-niger-orange bg-orange-50' : 'border-gray-200 hover:border-gray-300']">
                  <span :class="['text-sm font-medium', newSession.type === type.value ? 'text-niger-orange' : 'text-gray-700']">{{ type.label }}</span>
                </button>
              </div>
            </div>
            <div class="grid grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Heure de début *</label>
                <input v-model="newSession.startTime" type="time" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Heure de fin *</label>
                <input v-model="newSession.endTime" type="time" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
              </div>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Libellé *</label>
              <input v-model="newSession.label" type="text" placeholder="Ex: 1ère heure, Récréation" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
            </div>
            <div v-if="newSession.startTime && newSession.endTime" class="text-sm text-gray-500 bg-gray-50 rounded-lg p-3">
              Durée: <span class="font-semibold text-gray-700">{{ calculateDuration(newSession.startTime, newSession.endTime) }} minutes</span>
            </div>
            <div class="flex justify-end space-x-3 pt-4">
              <button type="button" @click="showSessionModal = false" class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">Annuler</button>
              <button type="submit" class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600">{{ editingSession ? 'Enregistrer' : 'Créer' }}</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>
