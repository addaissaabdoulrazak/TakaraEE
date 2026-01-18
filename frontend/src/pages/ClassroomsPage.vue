<script setup>
import { ref } from 'vue'

const classrooms = ref([
  { id: 1, name: '6ème A', level: 'Sixieme', students: 45, mainTeacher: 'M. Amadou', academicYear: '2025-2026' },
  { id: 2, name: '6ème B', level: 'Sixieme', students: 48, mainTeacher: 'Mme Fatou', academicYear: '2025-2026' },
  { id: 3, name: '5ème A', level: 'Cinquieme', students: 42, mainTeacher: 'M. Ibrahim', academicYear: '2025-2026' },
  { id: 4, name: '4ème A', level: 'Quatrieme', students: 50, mainTeacher: 'Mme Aïcha', academicYear: '2025-2026' },
  { id: 5, name: '3ème A', level: 'Troisieme', students: 52, mainTeacher: 'M. Moussa', academicYear: '2025-2026' },
  { id: 6, name: 'Seconde C', level: 'Seconde', students: 40, mainTeacher: 'M. Diallo', academicYear: '2025-2026' },
  { id: 7, name: 'Première D', level: 'Premiere', students: 38, mainTeacher: 'Mme Mariama', academicYear: '2025-2026' },
  { id: 8, name: 'Terminale D', level: 'Terminale', students: 35, mainTeacher: 'M. Boubacar', academicYear: '2025-2026' }
])

const getLevelColor = (level) => {
  const colors = {
    'Sixieme': 'bg-blue-100 text-blue-700',
    'Cinquieme': 'bg-indigo-100 text-indigo-700',
    'Quatrieme': 'bg-purple-100 text-purple-700',
    'Troisieme': 'bg-pink-100 text-pink-700',
    'Seconde': 'bg-green-100 text-green-700',
    'Premiere': 'bg-yellow-100 text-yellow-700',
    'Terminale': 'bg-red-100 text-red-700'
  }
  return colors[level] || 'bg-gray-100 text-gray-700'
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Gestion des Classes</h1>
        <p class="text-gray-500">{{ classrooms.length }} classes pour l'année 2025-2026</p>
      </div>
      <button class="btn-primary">
        <svg class="w-5 h-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        Nouvelle Classe
      </button>
    </div>
    
    <!-- Grille de classes -->
    <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
      <div 
        v-for="classroom in classrooms" 
        :key="classroom.id"
        class="bg-white rounded-xl p-5 shadow-sm border border-gray-100 hover:shadow-md transition-shadow cursor-pointer"
      >
        <div class="flex items-start justify-between">
          <div>
            <h3 class="text-lg font-bold text-gray-900">{{ classroom.name }}</h3>
            <span :class="['px-2 py-0.5 rounded-full text-xs font-medium mt-1 inline-block', getLevelColor(classroom.level)]">
              {{ classroom.level }}
            </span>
          </div>
          <div class="w-10 h-10 bg-niger-orange rounded-lg flex items-center justify-center">
            <span class="text-white font-bold">{{ classroom.students }}</span>
          </div>
        </div>
        
        <div class="mt-4 space-y-2">
          <div class="flex items-center text-sm text-gray-500">
            <svg class="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
            </svg>
            {{ classroom.mainTeacher }}
          </div>
          <div class="flex items-center text-sm text-gray-500">
            <svg class="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
            {{ classroom.students }} élèves
          </div>
        </div>
        
        <div class="mt-4 pt-4 border-t border-gray-100 flex space-x-2">
          <button class="flex-1 text-sm text-niger-orange hover:bg-orange-50 py-1 rounded transition-colors">
            Voir élèves
          </button>
          <button class="flex-1 text-sm text-gray-500 hover:bg-gray-50 py-1 rounded transition-colors">
            Modifier
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
