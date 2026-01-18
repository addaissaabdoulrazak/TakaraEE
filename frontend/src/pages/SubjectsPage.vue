<script setup>
import { ref, computed } from 'vue'

const searchQuery = ref('')
const showCoefModal = ref(false)
const selectedSubject = ref(null)

// Données des matières avec enseignants
const subjects = ref([
  { 
    id: 1, 
    name: 'Mathématiques', 
    code: 'MATH', 
    category: 'Scientific', 
    coursesCount: 12,
    teachers: [
      { id: 1, name: 'M. ABDOU Ibrahim', phone: '96 12 34 56', classes: ['Seconde C', 'Première D'] },
      { id: 2, name: 'Mme MARIAMA Aïssa', phone: '97 45 67 89', classes: ['Terminale D', '3ème A'] }
    ]
  },
  { 
    id: 2, 
    name: 'Français', 
    code: 'FR', 
    category: 'Literary', 
    coursesCount: 12,
    teachers: [
      { id: 3, name: 'M. BOUBACAR Moussa', phone: '96 78 90 12', classes: ['Toutes les classes'] }
    ]
  },
  { 
    id: 3, 
    name: 'Physique-Chimie', 
    code: 'PC', 
    category: 'Scientific', 
    coursesCount: 8,
    teachers: [
      { id: 4, name: 'M. AMADOU Souleymane', phone: '99 11 22 33', classes: ['Seconde C', 'Première D', 'Terminale D'] }
    ]
  },
  { 
    id: 4, 
    name: 'Sciences de la Vie et de la Terre', 
    code: 'SVT', 
    category: 'Scientific', 
    coursesCount: 8,
    teachers: [
      { id: 5, name: 'Mme FATIMA Zara', phone: '96 44 55 66', classes: ['Seconde C', 'Première D', 'Terminale D'] }
    ]
  },
  { 
    id: 5, 
    name: 'Histoire-Géographie', 
    code: 'HG', 
    category: 'SocialScience', 
    coursesCount: 12,
    teachers: [
      { id: 6, name: 'M. HAROUNA Issa', phone: '97 77 88 99', classes: ['Collège et Lycée'] }
    ]
  },
  { 
    id: 6, 
    name: 'Anglais', 
    code: 'ANG', 
    category: 'Literary', 
    coursesCount: 12,
    teachers: [
      { id: 7, name: 'Mme AICHATOU Balkissa', phone: '96 00 11 22', classes: ['Toutes les classes'] }
    ]
  },
  { 
    id: 7, 
    name: 'Philosophie', 
    code: 'PHILO', 
    category: 'Literary', 
    coursesCount: 3,
    teachers: [
      { id: 8, name: 'M. OUMAROU Sani', phone: '99 33 44 55', classes: ['Terminales'] }
    ]
  },
  { 
    id: 8, 
    name: 'Éducation Physique et Sportive', 
    code: 'EPS', 
    category: 'Physical', 
    coursesCount: 12,
    teachers: [
      { id: 9, name: 'M. GARBA Adamou', phone: '96 66 77 88', classes: ['Toutes les classes'] }
    ]
  }
])

// Coefficients par classe
const coefficients = ref({
  'MATH': { 'Seconde C': 4, 'Première D': 4, 'Terminale D': 5 },
  'FR': { 'Seconde C': 3, 'Première D': 3, 'Terminale D': 2 },
  'PC': { 'Seconde C': 3, 'Première D': 4, 'Terminale D': 5 },
  'SVT': { 'Seconde C': 2, 'Première D': 3, 'Terminale D': 5 },
  'HG': { 'Seconde C': 2, 'Première D': 2, 'Terminale D': 2 },
  'ANG': { 'Seconde C': 2, 'Première D': 2, 'Terminale D': 2 },
  'PHILO': { 'Terminale D': 2 },
  'EPS': { 'Seconde C': 1, 'Première D': 1, 'Terminale D': 1 }
})

const filteredSubjects = computed(() => {
  if (!searchQuery.value) return subjects.value
  const query = searchQuery.value.toLowerCase()
  return subjects.value.filter(s => 
    s.name.toLowerCase().includes(query) || 
    s.code.toLowerCase().includes(query) ||
    s.teachers.some(t => t.name.toLowerCase().includes(query))
  )
})

const getCategoryInfo = (category) => {
  const info = {
    'Scientific': { label: 'Scientifique', color: 'bg-blue-100 text-blue-700', icon: '🔬' },
    'Literary': { label: 'Littéraire', color: 'bg-purple-100 text-purple-700', icon: '📚' },
    'SocialScience': { label: 'Sciences Sociales', color: 'bg-green-100 text-green-700', icon: '🌍' },
    'Physical': { label: 'Sport', color: 'bg-orange-100 text-orange-700', icon: '⚽' }
  }
  return info[category] || { label: category, color: 'bg-gray-100 text-gray-700', icon: '📖' }
}

const openCoefModal = (subject) => {
  selectedSubject.value = subject
  showCoefModal.value = true
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Gestion des Matières</h1>
        <p class="text-gray-500">{{ subjects.length }} matières configurées avec leurs enseignants</p>
      </div>
      <button class="btn-primary">
        <svg class="w-5 h-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        Nouvelle Matière
      </button>
    </div>
    
    <!-- Barre de recherche -->
    <div class="relative">
      <input 
        v-model="searchQuery"
        type="text" 
        placeholder="Rechercher une matière ou un enseignant..."
        class="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
      />
      <svg class="absolute left-3 top-2.5 w-5 h-5 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
      </svg>
    </div>
    
    <!-- Liste des matières avec enseignants -->
    <div class="space-y-4">
      <div 
        v-for="subject in filteredSubjects" 
        :key="subject.id"
        class="bg-white rounded-xl shadow-sm overflow-hidden hover:shadow-md transition-shadow"
      >
        <!-- En-tête de la matière -->
        <div class="px-6 py-4 border-b border-gray-100 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div class="flex items-center space-x-4">
            <span class="px-3 py-1 bg-gray-100 rounded-lg font-mono text-sm font-bold">{{ subject.code }}</span>
            <div>
              <h3 class="font-semibold text-gray-900">{{ subject.name }}</h3>
              <span :class="['px-2 py-0.5 rounded-full text-xs font-medium', getCategoryInfo(subject.category).color]">
                {{ getCategoryInfo(subject.category).icon }} {{ getCategoryInfo(subject.category).label }}
              </span>
            </div>
          </div>
          
          <div class="flex items-center space-x-3">
            <span class="text-sm text-gray-500">{{ subject.coursesCount }} classes</span>
            <button 
              @click="openCoefModal(subject)"
              class="px-3 py-1.5 bg-blue-50 text-blue-600 rounded-lg text-sm font-medium hover:bg-blue-100 transition-colors"
            >
              Coefficients
            </button>
            <button class="px-3 py-1.5 bg-orange-50 text-niger-orange rounded-lg text-sm font-medium hover:bg-orange-100 transition-colors">
              Modifier
            </button>
          </div>
        </div>
        
        <!-- Section Enseignants -->
        <div class="px-6 py-4 bg-gray-50">
          <h4 class="text-sm font-medium text-gray-700 mb-3 flex items-center">
            <svg class="w-4 h-4 mr-2 text-gray-500" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
            </svg>
            Enseignant(s) affecté(s)
          </h4>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
            <div 
              v-for="teacher in subject.teachers" 
              :key="teacher.id"
              class="flex items-center justify-between bg-white rounded-lg px-4 py-3 border border-gray-200"
            >
              <div class="flex items-center space-x-3">
                <div class="w-10 h-10 rounded-full bg-blue-100 flex items-center justify-center">
                  <span class="text-blue-600 font-medium text-sm">
                    {{ teacher.name.split(' ').slice(0, 2).map(n => n[0]).join('') }}
                  </span>
                </div>
                <div>
                  <p class="font-medium text-gray-900">{{ teacher.name }}</p>
                  <p class="text-xs text-gray-500">{{ teacher.classes.join(', ') }}</p>
                </div>
              </div>
              <div class="text-right">
                <a :href="'tel:' + teacher.phone" class="text-sm text-blue-600 hover:underline">
                  {{ teacher.phone }}
                </a>
              </div>
            </div>
          </div>
          
          <button class="mt-3 flex items-center text-sm text-blue-600 hover:text-blue-800">
            <svg class="w-4 h-4 mr-1" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
            </svg>
            Ajouter un enseignant
          </button>
        </div>
      </div>
    </div>
    
    <!-- Modal Coefficients -->
    <div v-if="showCoefModal && selectedSubject" class="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div class="bg-white rounded-xl shadow-xl max-w-lg w-full mx-4 overflow-hidden">
        <div class="px-6 py-4 bg-gray-50 border-b border-gray-200 flex items-center justify-between">
          <h3 class="font-semibold text-gray-900">
            Coefficients - {{ selectedSubject.name }}
          </h3>
          <button @click="showCoefModal = false" class="text-gray-400 hover:text-gray-600">
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>
        
        <div class="px-6 py-4">
          <table class="w-full">
            <thead>
              <tr class="text-left text-sm text-gray-500">
                <th class="pb-3">Classe</th>
                <th class="pb-3 text-center">Coefficient</th>
                <th class="pb-3 text-center">Heures/Sem</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-100">
              <tr v-for="(coef, classe) in coefficients[selectedSubject.code]" :key="classe">
                <td class="py-3 font-medium text-gray-900">{{ classe }}</td>
                <td class="py-3 text-center">
                  <input type="number" :value="coef" min="1" max="10" class="w-16 text-center border border-gray-300 rounded px-2 py-1" />
                </td>
                <td class="py-3 text-center">
                  <input type="number" value="4" min="1" max="10" class="w-16 text-center border border-gray-300 rounded px-2 py-1" />
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        
        <div class="px-6 py-4 bg-gray-50 flex justify-end space-x-3">
          <button @click="showCoefModal = false" class="px-4 py-2 text-gray-600 hover:text-gray-800">Annuler</button>
          <button @click="showCoefModal = false" class="btn-primary">Enregistrer</button>
        </div>
      </div>
    </div>
  </div>
</template>
