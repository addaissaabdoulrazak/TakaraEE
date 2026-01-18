<script setup>
import { ref, computed } from 'vue'

// Jours de la semaine
const days = ['Lundi', 'Mardi', 'Mercredi', 'Jeudi', 'Vendredi', 'Samedi']

// Créneaux horaires
const timeSlots = [
  { id: 1, start: '07:30', end: '08:30', label: '07:30 - 08:30' },
  { id: 2, start: '08:30', end: '09:30', label: '08:30 - 09:30' },
  { id: 3, start: '09:30', end: '10:30', label: '09:30 - 10:30' },
  { id: 4, start: '10:45', end: '11:45', label: '10:45 - 11:45', afterBreak: true },
  { id: 5, start: '11:45', end: '12:45', label: '11:45 - 12:45' },
  { id: 6, start: '15:00', end: '16:00', label: '15:00 - 16:00', afterLunch: true },
  { id: 7, start: '16:00', end: '17:00', label: '16:00 - 17:00' },
  { id: 8, start: '17:00', end: '18:00', label: '17:00 - 18:00' }
]

// Classes disponibles
const classes = ref([
  { id: 1, name: 'Seconde C', level: '2NDE' },
  { id: 2, name: 'Première D', level: '1ERE' },
  { id: 3, name: 'Terminale D', level: 'TLE' },
  { id: 4, name: '3ème A', level: '3E' }
])

// Matières avec couleurs
const subjects = ref([
  { id: 1, name: 'Mathématiques', code: 'MATH', color: 'bg-blue-500' },
  { id: 2, name: 'Français', code: 'FR', color: 'bg-green-500' },
  { id: 3, name: 'Physique-Chimie', code: 'PC', color: 'bg-purple-500' },
  { id: 4, name: 'SVT', code: 'SVT', color: 'bg-teal-500' },
  { id: 5, name: 'Histoire-Géo', code: 'HG', color: 'bg-orange-500' },
  { id: 6, name: 'Anglais', code: 'ANG', color: 'bg-red-500' },
  { id: 7, name: 'Philosophie', code: 'PHILO', color: 'bg-indigo-500' },
  { id: 8, name: 'EPS', code: 'EPS', color: 'bg-yellow-500' }
])

// Enseignants
const teachers = ref([
  { id: 1, name: 'M. IBRAHIM Moussa', subjects: [1] },
  { id: 2, name: 'Mme DIALLO Aïcha', subjects: [2] },
  { id: 3, name: 'M. BOUBACAR Ali', subjects: [3] },
  { id: 4, name: 'Mme AMADOU Fatima', subjects: [4] },
  { id: 5, name: 'M. GARBA Issoufou', subjects: [5] },
  { id: 6, name: 'Mme SANI Mariama', subjects: [6] },
  { id: 7, name: 'M. ABDOU Hamidou', subjects: [7] },
  { id: 8, name: 'M. YACOUBA Daouda', subjects: [8] }
])

// Classe sélectionnée
const selectedClassId = ref(1)

// Emploi du temps par défaut pour chaque classe
const timetables = ref({
  1: { // Seconde C
    'Lundi': {
      1: { subjectId: 1, teacherId: 1, room: 'S1' },
      2: { subjectId: 1, teacherId: 1, room: 'S1' },
      3: { subjectId: 2, teacherId: 2, room: 'S1' },
      4: { subjectId: 3, teacherId: 3, room: 'Labo' },
      5: { subjectId: 3, teacherId: 3, room: 'Labo' },
      6: { subjectId: 5, teacherId: 5, room: 'S1' },
      7: { subjectId: 6, teacherId: 6, room: 'S1' }
    },
    'Mardi': {
      1: { subjectId: 2, teacherId: 2, room: 'S1' },
      2: { subjectId: 2, teacherId: 2, room: 'S1' },
      3: { subjectId: 4, teacherId: 4, room: 'Labo' },
      4: { subjectId: 4, teacherId: 4, room: 'Labo' },
      5: { subjectId: 1, teacherId: 1, room: 'S1' },
      6: { subjectId: 8, teacherId: 8, room: 'Terrain' },
      7: { subjectId: 8, teacherId: 8, room: 'Terrain' }
    },
    'Mercredi': {
      1: { subjectId: 5, teacherId: 5, room: 'S1' },
      2: { subjectId: 5, teacherId: 5, room: 'S1' },
      3: { subjectId: 6, teacherId: 6, room: 'S1' },
      4: { subjectId: 1, teacherId: 1, room: 'S1' },
      5: { subjectId: 2, teacherId: 2, room: 'S1' }
    },
    'Jeudi': {
      1: { subjectId: 3, teacherId: 3, room: 'Labo' },
      2: { subjectId: 3, teacherId: 3, room: 'Labo' },
      3: { subjectId: 1, teacherId: 1, room: 'S1' },
      4: { subjectId: 6, teacherId: 6, room: 'S1' },
      5: { subjectId: 4, teacherId: 4, room: 'Labo' },
      6: { subjectId: 2, teacherId: 2, room: 'S1' },
      7: { subjectId: 5, teacherId: 5, room: 'S1' }
    },
    'Vendredi': {
      1: { subjectId: 1, teacherId: 1, room: 'S1' },
      2: { subjectId: 4, teacherId: 4, room: 'Labo' },
      3: { subjectId: 2, teacherId: 2, room: 'S1' },
      4: { subjectId: 3, teacherId: 3, room: 'S1' },
      5: { subjectId: 6, teacherId: 6, room: 'S1' },
      6: { subjectId: 5, teacherId: 5, room: 'S1' }
    },
    'Samedi': {
      1: { subjectId: 8, teacherId: 8, room: 'Terrain' },
      2: { subjectId: 8, teacherId: 8, room: 'Terrain' },
      3: { subjectId: 1, teacherId: 1, room: 'S1' },
      4: { subjectId: 2, teacherId: 2, room: 'S1' }
    }
  }
})

// Initialiser les autres classes avec un emploi du temps vide
classes.value.forEach(cls => {
  if (!timetables.value[cls.id]) {
    timetables.value[cls.id] = {}
    days.forEach(day => {
      timetables.value[cls.id][day] = {}
    })
  }
})

// Classe sélectionnée
const selectedClass = computed(() => classes.value.find(c => c.id === selectedClassId.value))

// Emploi du temps de la classe sélectionnée
const currentTimetable = computed(() => timetables.value[selectedClassId.value] || {})

// Obtenir le cours pour un jour et un créneau
const getCourse = (day, slotId) => {
  return currentTimetable.value[day]?.[slotId] || null
}

// Obtenir les infos de la matière
const getSubject = (subjectId) => subjects.value.find(s => s.id === subjectId)

// Obtenir les infos de l'enseignant
const getTeacher = (teacherId) => teachers.value.find(t => t.id === teacherId)

// Modal pour ajouter/modifier un cours
const showCourseModal = ref(false)
const editingSlot = ref({ day: '', slotId: null })
const newCourse = ref({
  subjectId: null,
  teacherId: null,
  room: ''
})

const openCourseModal = (day, slotId) => {
  editingSlot.value = { day, slotId }
  const existing = getCourse(day, slotId)
  if (existing) {
    newCourse.value = { ...existing }
  } else {
    newCourse.value = { subjectId: null, teacherId: null, room: '' }
  }
  showCourseModal.value = true
}

const saveCourse = () => {
  const { day, slotId } = editingSlot.value
  if (!timetables.value[selectedClassId.value]) {
    timetables.value[selectedClassId.value] = {}
  }
  if (!timetables.value[selectedClassId.value][day]) {
    timetables.value[selectedClassId.value][day] = {}
  }
  
  if (newCourse.value.subjectId) {
    timetables.value[selectedClassId.value][day][slotId] = { ...newCourse.value }
  } else {
    delete timetables.value[selectedClassId.value][day][slotId]
  }
  
  showCourseModal.value = false
}

const deleteCourse = () => {
  const { day, slotId } = editingSlot.value
  if (timetables.value[selectedClassId.value]?.[day]) {
    delete timetables.value[selectedClassId.value][day][slotId]
  }
  showCourseModal.value = false
}

// Génération automatique d'emploi du temps
const showGenerateModal = ref(false)
const generateOptions = ref({
  balanceSubjects: true,
  avoidConsecutive: true,
  respectConstraints: true
})

const generateTimetable = () => {
  // Génération simple d'exemple
  const newTimetable = {}
  
  days.forEach(day => {
    newTimetable[day] = {}
    const availableSlots = timeSlots.filter(s => {
      if (day === 'Samedi' && s.id > 4) return false
      if (day === 'Mercredi' && s.id > 5) return false
      return true
    })
    
    availableSlots.forEach((slot, index) => {
      const subjectIndex = (index + days.indexOf(day)) % subjects.value.length
      const subject = subjects.value[subjectIndex]
      const teacher = teachers.value.find(t => t.subjects.includes(subject.id))
      
      if (subject && teacher) {
        newTimetable[day][slot.id] = {
          subjectId: subject.id,
          teacherId: teacher.id,
          room: 'S' + selectedClassId.value
        }
      }
    })
  })
  
  timetables.value[selectedClassId.value] = newTimetable
  showGenerateModal.value = false
}

// Export PDF (simulation)
const exportPDF = () => {
  alert('Fonctionnalité d\'export PDF à implémenter avec une librairie comme jsPDF')
}

// Imprimer
const printTimetable = () => {
  window.print()
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Emploi du Temps</h1>
        <p class="text-gray-500 mt-1">Gérez et visualisez les emplois du temps par classe</p>
      </div>
      
      <div class="flex flex-wrap items-center gap-3">
        <!-- Sélecteur de classe -->
        <select 
          v-model="selectedClassId"
          class="px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent bg-white"
        >
          <option v-for="cls in classes" :key="cls.id" :value="cls.id">
            {{ cls.name }}
          </option>
        </select>
        
        <!-- Bouton générer -->
        <button 
          @click="showGenerateModal = true"
          class="flex items-center space-x-2 px-4 py-2.5 bg-niger-green text-white rounded-lg hover:bg-green-600 transition-colors"
        >
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
          </svg>
          <span>Générer</span>
        </button>
        
        <!-- Bouton imprimer -->
        <button 
          @click="printTimetable"
          class="flex items-center space-x-2 px-4 py-2.5 border border-gray-300 rounded-lg hover:bg-gray-50 transition-colors"
        >
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z" />
          </svg>
          <span class="hidden sm:inline">Imprimer</span>
        </button>
        
        <!-- Bouton export -->
        <button 
          @click="exportPDF"
          class="flex items-center space-x-2 px-4 py-2.5 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors"
        >
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
          <span class="hidden sm:inline">Exporter PDF</span>
        </button>
      </div>
    </div>

    <!-- Info classe -->
    <div class="bg-gradient-to-r from-niger-orange to-orange-500 rounded-xl p-4 text-white print:bg-gray-100 print:text-gray-900">
      <div class="flex items-center justify-between">
        <div>
          <h2 class="text-xl font-bold">{{ selectedClass?.name }}</h2>
          <p class="text-white/80 print:text-gray-600">Année scolaire 2025-2026 • Niveau: {{ selectedClass?.level }}</p>
        </div>
        <div class="text-right">
          <p class="text-sm text-white/80 print:text-gray-600">Dernière modification</p>
          <p class="font-medium">{{ new Date().toLocaleDateString('fr-FR') }}</p>
        </div>
      </div>
    </div>

    <!-- Tableau de l'emploi du temps -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full min-w-[900px]">
          <thead>
            <tr class="bg-gray-50">
              <th class="w-24 px-3 py-3 text-left text-xs font-semibold text-gray-600 uppercase border-b border-r border-gray-200">
                Horaire
              </th>
              <th 
                v-for="day in days" 
                :key="day"
                class="px-2 py-3 text-center text-xs font-semibold text-gray-600 uppercase border-b border-r border-gray-200 last:border-r-0"
              >
                {{ day }}
              </th>
            </tr>
          </thead>
          <tbody>
            <!-- Créneaux du matin -->
            <template v-for="(slot, index) in timeSlots" :key="slot.id">
              <!-- Séparateur pause -->
              <tr v-if="slot.afterBreak" class="bg-yellow-50">
                <td :colspan="days.length + 1" class="px-3 py-1 text-center text-xs text-yellow-700 font-medium border-b border-gray-200">
                  ☕ Pause (10:30 - 10:45)
                </td>
              </tr>
              <!-- Séparateur déjeuner -->
              <tr v-if="slot.afterLunch" class="bg-orange-50">
                <td :colspan="days.length + 1" class="px-3 py-2 text-center text-xs text-orange-700 font-medium border-b border-gray-200">
                  🍽️ Pause déjeuner (12:45 - 15:00)
                </td>
              </tr>
              
              <tr class="hover:bg-gray-50/50">
                <!-- Horaire -->
                <td class="px-3 py-2 text-xs font-medium text-gray-600 border-b border-r border-gray-200 whitespace-nowrap">
                  {{ slot.label }}
                </td>
                
                <!-- Cellules par jour -->
                <td 
                  v-for="day in days" 
                  :key="day"
                  @click="openCourseModal(day, slot.id)"
                  class="px-1 py-1 border-b border-r border-gray-200 last:border-r-0 cursor-pointer hover:bg-gray-100 transition-colors"
                >
                  <div v-if="getCourse(day, slot.id)" class="h-full">
                    <div 
                      :class="[
                        getSubject(getCourse(day, slot.id).subjectId)?.color || 'bg-gray-400',
                        'rounded-lg p-2 h-full text-white text-xs shadow-sm hover:shadow-md transition-shadow'
                      ]"
                    >
                      <p class="font-bold truncate">
                        {{ getSubject(getCourse(day, slot.id).subjectId)?.code }}
                      </p>
                      <p class="truncate text-white/90 text-[10px]">
                        {{ getTeacher(getCourse(day, slot.id).teacherId)?.name.split(' ')[1] }}
                      </p>
                      <p class="text-white/70 text-[10px]">
                        {{ getCourse(day, slot.id).room }}
                      </p>
                    </div>
                  </div>
                  <div v-else class="h-16 flex items-center justify-center text-gray-300">
                    <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1" d="M12 4v16m8-8H4" />
                    </svg>
                  </div>
                </td>
              </tr>
            </template>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Légende des matières -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-4">
      <h3 class="text-sm font-semibold text-gray-700 mb-3">Légende des matières</h3>
      <div class="flex flex-wrap gap-2">
        <div 
          v-for="subject in subjects" 
          :key="subject.id"
          class="flex items-center space-x-2"
        >
          <div :class="[subject.color, 'w-4 h-4 rounded']"></div>
          <span class="text-xs text-gray-600">{{ subject.code }} - {{ subject.name }}</span>
        </div>
      </div>
    </div>

    <!-- Modal ajouter/modifier cours -->
    <div v-if="showCourseModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <div class="fixed inset-0 bg-black/50" @click="showCourseModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-md w-full p-6 z-10">
          <h3 class="text-lg font-bold text-gray-900 mb-2">
            {{ getCourse(editingSlot.day, editingSlot.slotId) ? 'Modifier le cours' : 'Ajouter un cours' }}
          </h3>
          <p class="text-sm text-gray-500 mb-6">
            {{ editingSlot.day }} - {{ timeSlots.find(s => s.id === editingSlot.slotId)?.label }}
          </p>
          
          <form @submit.prevent="saveCourse" class="space-y-4">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Matière</label>
              <select 
                v-model="newCourse.subjectId"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
              >
                <option :value="null">-- Aucune (supprimer) --</option>
                <option v-for="subject in subjects" :key="subject.id" :value="subject.id">
                  {{ subject.name }}
                </option>
              </select>
            </div>
            
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Enseignant</label>
              <select 
                v-model="newCourse.teacherId"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
              >
                <option :value="null">-- Sélectionner --</option>
                <option v-for="teacher in teachers" :key="teacher.id" :value="teacher.id">
                  {{ teacher.name }}
                </option>
              </select>
            </div>
            
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Salle</label>
              <input 
                v-model="newCourse.room"
                type="text"
                placeholder="Ex: S1, Labo, Terrain"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
              />
            </div>
            
            <div class="flex justify-between pt-4">
              <button 
                v-if="getCourse(editingSlot.day, editingSlot.slotId)"
                type="button" 
                @click="deleteCourse"
                class="px-4 py-2 text-red-600 hover:bg-red-50 rounded-lg transition-colors"
              >
                Supprimer
              </button>
              <div class="flex-1"></div>
              <div class="flex space-x-3">
                <button type="button" @click="showCourseModal = false" class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">
                  Annuler
                </button>
                <button type="submit" class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600">
                  Enregistrer
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>
    </div>

    <!-- Modal générer emploi du temps -->
    <div v-if="showGenerateModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <div class="fixed inset-0 bg-black/50" @click="showGenerateModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-md w-full p-6 z-10">
          <h3 class="text-lg font-bold text-gray-900 mb-2">Générer l'emploi du temps</h3>
          <p class="text-sm text-gray-500 mb-6">
            Génération automatique pour {{ selectedClass?.name }}
          </p>
          
          <div class="space-y-4 mb-6">
            <div class="p-4 bg-yellow-50 rounded-lg border border-yellow-200">
              <p class="text-sm text-yellow-800">
                ⚠️ Cette action remplacera l'emploi du temps actuel de la classe sélectionnée.
              </p>
            </div>
            
            <label class="flex items-center space-x-3 p-3 bg-gray-50 rounded-lg cursor-pointer">
              <input v-model="generateOptions.balanceSubjects" type="checkbox" class="w-4 h-4 text-niger-orange rounded" />
              <span class="text-sm text-gray-700">Équilibrer les matières sur la semaine</span>
            </label>
            
            <label class="flex items-center space-x-3 p-3 bg-gray-50 rounded-lg cursor-pointer">
              <input v-model="generateOptions.avoidConsecutive" type="checkbox" class="w-4 h-4 text-niger-orange rounded" />
              <span class="text-sm text-gray-700">Éviter trop d'heures consécutives de la même matière</span>
            </label>
            
            <label class="flex items-center space-x-3 p-3 bg-gray-50 rounded-lg cursor-pointer">
              <input v-model="generateOptions.respectConstraints" type="checkbox" class="w-4 h-4 text-niger-orange rounded" />
              <span class="text-sm text-gray-700">Respecter les contraintes des enseignants</span>
            </label>
          </div>
          
          <div class="flex justify-end space-x-3">
            <button @click="showGenerateModal = false" class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">
              Annuler
            </button>
            <button @click="generateTimetable" class="px-4 py-2 bg-niger-green text-white rounded-lg hover:bg-green-600">
              Générer
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style>
@media print {
  .no-print {
    display: none !important;
  }
}
</style>
