<script setup>
import { ref } from 'vue'

const selectedClass = ref('')
const selectedSubject = ref('')
const selectedPeriod = ref('')

const classes = ref([
  { id: 1, name: 'Seconde C' },
  { id: 2, name: 'Première D' },
  { id: 3, name: 'Terminale D' }
])

const subjects = ref([
  { id: 1, name: 'Mathématiques', code: 'MATH' },
  { id: 2, name: 'Physique-Chimie', code: 'PC' },
  { id: 3, name: 'Français', code: 'FR' }
])

const periods = ref([
  { id: 1, name: '1er Trimestre' },
  { id: 2, name: '2ème Trimestre' },
  { id: 3, name: '3ème Trimestre' }
])

const students = ref([
  { id: 1, name: 'ADAMOU Ibrahim', grades: { interro: 14, devoir: 12, composition: 15 } },
  { id: 2, name: 'BOUBACAR Aïcha', grades: { interro: 16, devoir: 15, composition: 17 } },
  { id: 3, name: 'CHAIBOU Moussa', grades: { interro: 10, devoir: 11, composition: 12 } },
  { id: 4, name: 'DIALLO Fatima', grades: { interro: 13, devoir: 14, composition: 14 } },
  { id: 5, name: 'GARBA Abdoul', grades: { interro: 8, devoir: 9, composition: 10 } }
])

const calculateAverage = (grades) => {
  const avg = (grades.interro * 0.1 + grades.devoir * 0.3 + grades.composition * 0.6)
  return avg.toFixed(2)
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Saisie des Notes</h1>
        <p class="text-gray-500">Sélectionnez une classe, matière et période</p>
      </div>
    </div>
    
    <!-- Filtres -->
    <div class="bg-white rounded-xl p-6 shadow-sm">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Classe</label>
          <select v-model="selectedClass" class="input">
            <option value="">Sélectionner une classe</option>
            <option v-for="c in classes" :key="c.id" :value="c.id">{{ c.name }}</option>
          </select>
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Matière</label>
          <select v-model="selectedSubject" class="input">
            <option value="">Sélectionner une matière</option>
            <option v-for="s in subjects" :key="s.id" :value="s.id">{{ s.name }}</option>
          </select>
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Période</label>
          <select v-model="selectedPeriod" class="input">
            <option value="">Sélectionner une période</option>
            <option v-for="p in periods" :key="p.id" :value="p.id">{{ p.name }}</option>
          </select>
        </div>
      </div>
    </div>
    
    <!-- Tableau de saisie -->
    <div class="bg-white rounded-xl shadow-sm overflow-hidden">
      <div class="px-6 py-4 border-b border-gray-200 flex items-center justify-between">
        <h3 class="font-semibold text-gray-900">Grille de Notes</h3>
        <button class="btn-primary text-sm">
          <svg class="w-4 h-4 mr-1" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7H5a2 2 0 00-2 2v9a2 2 0 002 2h14a2 2 0 002-2V9a2 2 0 00-2-2h-3m-1 4l-3 3m0 0l-3-3m3 3V4" />
          </svg>
          Enregistrer
        </button>
      </div>
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Élève</th>
            <th class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase">Interro (10%)</th>
            <th class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase">Devoir (30%)</th>
            <th class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase">Compo (60%)</th>
            <th class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase bg-niger-orange/10">Moyenne</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-200">
          <tr v-for="student in students" :key="student.id" class="hover:bg-gray-50">
            <td class="px-6 py-4 font-medium">{{ student.name }}</td>
            <td class="px-6 py-4 text-center">
              <input type="number" v-model="student.grades.interro" min="0" max="20" step="0.5" class="w-16 text-center border border-gray-300 rounded px-2 py-1" />
            </td>
            <td class="px-6 py-4 text-center">
              <input type="number" v-model="student.grades.devoir" min="0" max="20" step="0.5" class="w-16 text-center border border-gray-300 rounded px-2 py-1" />
            </td>
            <td class="px-6 py-4 text-center">
              <input type="number" v-model="student.grades.composition" min="0" max="20" step="0.5" class="w-16 text-center border border-gray-300 rounded px-2 py-1" />
            </td>
            <td class="px-6 py-4 text-center bg-niger-orange/5">
              <span class="font-bold text-niger-orange">{{ calculateAverage(student.grades) }}</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
