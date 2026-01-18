<script setup>
import { ref, computed } from 'vue'

// ===== MOCK DATA - Données d'exemple pour le Niger =====
const students = ref([
  {
    id: 1,
    matricule: '2024-LKN-001',
    lastName: 'ADAMOU',
    firstName: 'Ibrahim',
    dateOfBirth: '2008-03-15',
    gender: 'Male',
    photoUrl: 'https://ui-avatars.com/api/?name=Ibrahim+Adamou&background=E05206&color=fff',
    status: 'Active',
    classroom: { id: 1, name: 'Seconde C' }
  },
  {
    id: 2,
    matricule: '2024-LKN-002',
    lastName: 'BOUBACAR',
    firstName: 'Aïcha',
    dateOfBirth: '2009-07-22',
    gender: 'Female',
    photoUrl: 'https://ui-avatars.com/api/?name=Aicha+Boubacar&background=0DB02B&color=fff',
    status: 'Active',
    classroom: { id: 1, name: 'Seconde C' }
  },
  {
    id: 3,
    matricule: '2024-LKN-003',
    lastName: 'CHAIBOU',
    firstName: 'Moussa',
    dateOfBirth: '2008-11-08',
    gender: 'Male',
    photoUrl: 'https://ui-avatars.com/api/?name=Moussa+Chaibou&background=E05206&color=fff',
    status: 'Active',
    classroom: { id: 2, name: 'Première D' }
  },
  {
    id: 4,
    matricule: '2024-LKN-004',
    lastName: 'DIALLO',
    firstName: 'Fatima',
    dateOfBirth: '2009-01-30',
    gender: 'Female',
    photoUrl: 'https://ui-avatars.com/api/?name=Fatima+Diallo&background=0DB02B&color=fff',
    status: 'Active',
    classroom: { id: 3, name: 'Terminale D' }
  },
  {
    id: 5,
    matricule: '2024-LKN-005',
    lastName: 'GARBA',
    firstName: 'Abdoul',
    dateOfBirth: '2008-05-12',
    gender: 'Male',
    photoUrl: 'https://ui-avatars.com/api/?name=Abdoul+Garba&background=E05206&color=fff',
    status: 'Active',
    classroom: { id: 2, name: 'Première D' }
  },
  {
    id: 6,
    matricule: '2024-LKN-006',
    lastName: 'HAROUNA',
    firstName: 'Mariama',
    dateOfBirth: '2009-09-05',
    gender: 'Female',
    photoUrl: 'https://ui-avatars.com/api/?name=Mariama+Harouna&background=0DB02B&color=fff',
    status: 'Active',
    classroom: { id: 1, name: 'Seconde C' }
  },
  {
    id: 7,
    matricule: '2024-LKN-007',
    lastName: 'ISSAKA',
    firstName: 'Amadou',
    dateOfBirth: '2008-12-18',
    gender: 'Male',
    photoUrl: 'https://ui-avatars.com/api/?name=Amadou+Issaka&background=E05206&color=fff',
    status: 'Active',
    classroom: { id: 3, name: 'Terminale D' }
  },
  {
    id: 8,
    matricule: '2024-LKN-008',
    lastName: 'KADER',
    firstName: 'Zeinabou',
    dateOfBirth: '2009-04-25',
    gender: 'Female',
    photoUrl: 'https://ui-avatars.com/api/?name=Zeinabou+Kader&background=0DB02B&color=fff',
    status: 'Active',
    classroom: { id: 2, name: 'Première D' }
  }
])

// ===== ÉTAT DE RECHERCHE =====
const searchQuery = ref('')

// ===== FILTRAGE EN TEMPS RÉEL =====
const filteredStudents = computed(() => {
  if (!searchQuery.value.trim()) {
    return students.value
  }
  
  const query = searchQuery.value.toLowerCase().trim()
  
  return students.value.filter(student => 
    student.matricule.toLowerCase().includes(query) ||
    student.lastName.toLowerCase().includes(query) ||
    student.firstName.toLowerCase().includes(query) ||
    student.classroom?.name.toLowerCase().includes(query)
  )
})

// ===== MÉTHODES =====
const viewGrades = (student) => {
  alert(`Voir les notes de ${student.firstName} ${student.lastName}\nMatricule: ${student.matricule}`)
  // En production, naviguer vers la page des notes
}

const formatDate = (dateString) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('fr-NE', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  })
}

const getGenderLabel = (gender) => {
  return gender === 'Male' ? 'M' : 'F'
}

const getGenderBadgeClass = (gender) => {
  return gender === 'Male' 
    ? 'bg-blue-100 text-blue-800' 
    : 'bg-pink-100 text-pink-800'
}
</script>

<template>
  <div class="space-y-6">
    <!-- En-tête de la page -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Liste des Élèves</h1>
        <p class="mt-1 text-sm text-gray-500">
          {{ filteredStudents.length }} élève(s) sur {{ students.length }}
        </p>
      </div>
      
      <button class="btn-primary">
        <svg class="w-5 h-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        Nouvel Élève
      </button>
    </div>
    
    <!-- Barre de recherche -->
    <div class="relative">
      <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
        <svg class="h-5 w-5 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
        </svg>
      </div>
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Rechercher par matricule, nom, prénom ou classe..."
        class="input pl-10"
      />
    </div>
    
    <!-- ===== VUE DESKTOP : Tableau ===== -->
    <div class="hidden md:block">
      <div class="card overflow-hidden">
        <table class="min-w-full divide-y divide-gray-200">
          <thead class="bg-gray-50">
            <tr>
              <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Élève
              </th>
              <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Matricule
              </th>
              <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Date de naissance
              </th>
              <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Classe
              </th>
              <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Genre
              </th>
              <th scope="col" class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                Actions
              </th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-gray-200">
            <tr 
              v-for="student in filteredStudents" 
              :key="student.id"
              class="hover:bg-gray-50 transition-colors"
            >
              <td class="px-6 py-4 whitespace-nowrap">
                <div class="flex items-center">
                  <img 
                    class="h-10 w-10 rounded-full object-cover"
                    :src="student.photoUrl"
                    :alt="`Photo de ${student.firstName}`"
                  />
                  <div class="ml-4">
                    <div class="text-sm font-medium text-gray-900">
                      {{ student.lastName }} {{ student.firstName }}
                    </div>
                  </div>
                </div>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span class="text-sm font-mono text-gray-600">{{ student.matricule }}</span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span class="text-sm text-gray-600">{{ formatDate(student.dateOfBirth) }}</span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-primary-100 text-primary-800">
                  {{ student.classroom?.name || 'Non affecté' }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span 
                  class="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium"
                  :class="getGenderBadgeClass(student.gender)"
                >
                  {{ getGenderLabel(student.gender) }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                <button 
                  @click="viewGrades(student)"
                  class="text-niger-orange hover:text-primary-700 transition-colors mr-3"
                >
                  Voir Notes
                </button>
                <button class="text-gray-400 hover:text-gray-600 transition-colors">
                  <svg class="h-5 w-5 inline" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 5v.01M12 12v.01M12 19v.01M12 6a1 1 0 110-2 1 1 0 010 2zm0 7a1 1 0 110-2 1 1 0 010 2zm0 7a1 1 0 110-2 1 1 0 010 2z" />
                  </svg>
                </button>
              </td>
            </tr>
            
            <!-- Message si aucun résultat -->
            <tr v-if="filteredStudents.length === 0">
              <td colspan="6" class="px-6 py-12 text-center">
                <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.172 16.172a4 4 0 015.656 0M9 10h.01M15 10h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                <h3 class="mt-2 text-sm font-medium text-gray-900">Aucun élève trouvé</h3>
                <p class="mt-1 text-sm text-gray-500">
                  Essayez de modifier vos critères de recherche.
                </p>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
    
    <!-- ===== VUE MOBILE : Cartes ===== -->
    <div class="md:hidden space-y-4">
      <!-- Message si aucun résultat -->
      <div v-if="filteredStudents.length === 0" class="card p-8 text-center">
        <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.172 16.172a4 4 0 015.656 0M9 10h.01M15 10h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
        <h3 class="mt-2 text-sm font-medium text-gray-900">Aucun élève trouvé</h3>
        <p class="mt-1 text-sm text-gray-500">
          Essayez de modifier vos critères de recherche.
        </p>
      </div>
      
      <!-- Cartes des élèves -->
      <div 
        v-for="student in filteredStudents" 
        :key="student.id"
        class="card p-4"
      >
        <div class="flex items-start space-x-4">
          <!-- Photo -->
          <img 
            class="h-16 w-16 rounded-full object-cover flex-shrink-0 ring-2 ring-primary-100"
            :src="student.photoUrl"
            :alt="`Photo de ${student.firstName}`"
          />
          
          <!-- Informations -->
          <div class="flex-1 min-w-0">
            <div class="flex items-start justify-between">
              <div>
                <h3 class="text-lg font-bold text-gray-900 truncate">
                  {{ student.lastName }} {{ student.firstName }}
                </h3>
                <p class="text-sm font-mono text-gray-500">{{ student.matricule }}</p>
              </div>
              <span 
                class="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium flex-shrink-0"
                :class="getGenderBadgeClass(student.gender)"
              >
                {{ getGenderLabel(student.gender) }}
              </span>
            </div>
            
            <div class="mt-2 flex flex-wrap gap-2">
              <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-primary-100 text-primary-800">
                {{ student.classroom?.name || 'Non affecté' }}
              </span>
              <span class="text-xs text-gray-500">
                Né(e) le {{ formatDate(student.dateOfBirth) }}
              </span>
            </div>
            
            <!-- Bouton d'action -->
            <div class="mt-4">
              <button 
                @click="viewGrades(student)"
                class="w-full btn-primary text-sm py-2"
              >
                <svg class="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
                </svg>
                Voir Notes
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Pagination (Desktop) -->
    <div class="hidden md:flex items-center justify-between border-t border-gray-200 bg-white px-4 py-3 sm:px-6 rounded-lg">
      <div class="flex flex-1 justify-between sm:hidden">
        <button class="btn-outline text-sm">Précédent</button>
        <button class="btn-outline text-sm">Suivant</button>
      </div>
      <div class="hidden sm:flex sm:flex-1 sm:items-center sm:justify-between">
        <div>
          <p class="text-sm text-gray-700">
            Affichage de <span class="font-medium">1</span> à 
            <span class="font-medium">{{ filteredStudents.length }}</span> sur 
            <span class="font-medium">{{ students.length }}</span> résultats
          </p>
        </div>
        <div>
          <nav class="isolate inline-flex -space-x-px rounded-md shadow-sm" aria-label="Pagination">
            <button class="relative inline-flex items-center rounded-l-md px-2 py-2 text-gray-400 ring-1 ring-inset ring-gray-300 hover:bg-gray-50">
              <svg class="h-5 w-5" viewBox="0 0 20 20" fill="currentColor">
                <path fill-rule="evenodd" d="M12.79 5.23a.75.75 0 01-.02 1.06L8.832 10l3.938 3.71a.75.75 0 11-1.04 1.08l-4.5-4.25a.75.75 0 010-1.08l4.5-4.25a.75.75 0 011.06.02z" clip-rule="evenodd" />
              </svg>
            </button>
            <button class="relative inline-flex items-center px-4 py-2 text-sm font-semibold text-white bg-niger-orange ring-1 ring-inset ring-niger-orange">
              1
            </button>
            <button class="relative inline-flex items-center px-4 py-2 text-sm font-semibold text-gray-900 ring-1 ring-inset ring-gray-300 hover:bg-gray-50">
              2
            </button>
            <button class="relative inline-flex items-center px-4 py-2 text-sm font-semibold text-gray-900 ring-1 ring-inset ring-gray-300 hover:bg-gray-50">
              3
            </button>
            <button class="relative inline-flex items-center rounded-r-md px-2 py-2 text-gray-400 ring-1 ring-inset ring-gray-300 hover:bg-gray-50">
              <svg class="h-5 w-5" viewBox="0 0 20 20" fill="currentColor">
                <path fill-rule="evenodd" d="M7.21 14.77a.75.75 0 01.02-1.06L11.168 10 7.23 6.29a.75.75 0 111.04-1.08l4.5 4.25a.75.75 0 010 1.08l-4.5 4.25a.75.75 0 01-1.06-.02z" clip-rule="evenodd" />
              </svg>
            </button>
          </nav>
        </div>
      </div>
    </div>
  </div>
</template>
