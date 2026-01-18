<script setup>
import { ref, computed } from 'vue'

// Données mock des élèves
const students = ref([
  { id: 1, matricule: '2024-LKN-001', lastName: 'ADAMOU', firstName: 'Ibrahim', dateOfBirth: '2008-03-15', gender: 'Male', classroom: { id: 1, name: 'Seconde C' }, status: 'Active' },
  { id: 2, matricule: '2024-LKN-002', lastName: 'BOUBACAR', firstName: 'Aïcha', dateOfBirth: '2009-07-22', gender: 'Female', classroom: { id: 1, name: 'Seconde C' }, status: 'Active' },
  { id: 3, matricule: '2024-LKN-003', lastName: 'CHAIBOU', firstName: 'Moussa', dateOfBirth: '2008-11-08', gender: 'Male', classroom: { id: 2, name: 'Première D' }, status: 'Active' },
  { id: 4, matricule: '2024-LKN-004', lastName: 'DIALLO', firstName: 'Fatima', dateOfBirth: '2009-01-30', gender: 'Female', classroom: { id: 3, name: 'Terminale D' }, status: 'Active' },
  { id: 5, matricule: '2024-LKN-005', lastName: 'GARBA', firstName: 'Abdoul', dateOfBirth: '2008-05-12', gender: 'Male', classroom: { id: 2, name: 'Première D' }, status: 'Active' }
])

const searchQuery = ref('')
const showModal = ref(false)

const filteredStudents = computed(() => {
  if (!searchQuery.value) return students.value
  const query = searchQuery.value.toLowerCase()
  return students.value.filter(s => 
    s.matricule.toLowerCase().includes(query) ||
    s.lastName.toLowerCase().includes(query) ||
    s.firstName.toLowerCase().includes(query)
  )
})

const formatDate = (date) => new Date(date).toLocaleDateString('fr-NE')
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Gestion des Élèves</h1>
        <p class="text-gray-500">{{ students.length }} élèves enregistrés</p>
      </div>
      <button @click="showModal = true" class="btn-primary">
        <svg class="w-5 h-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        Nouvel Élève
      </button>
    </div>
    
    <!-- Recherche -->
    <div class="bg-white rounded-xl p-4 shadow-sm">
      <div class="relative">
        <svg class="w-5 h-5 text-gray-400 absolute left-3 top-1/2 -translate-y-1/2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
        </svg>
        <input v-model="searchQuery" type="text" placeholder="Rechercher un élève..." class="input pl-10" />
      </div>
    </div>
    
    <!-- Tableau -->
    <div class="bg-white rounded-xl shadow-sm overflow-hidden">
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Matricule</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Nom & Prénom</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Date de Naissance</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Classe</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Actions</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-200">
          <tr v-for="student in filteredStudents" :key="student.id" class="hover:bg-gray-50">
            <td class="px-6 py-4 font-mono text-sm">{{ student.matricule }}</td>
            <td class="px-6 py-4 font-medium">{{ student.lastName }} {{ student.firstName }}</td>
            <td class="px-6 py-4 text-sm text-gray-500">{{ formatDate(student.dateOfBirth) }}</td>
            <td class="px-6 py-4">
              <span class="px-2 py-1 bg-primary-100 text-primary-700 rounded-full text-xs font-medium">
                {{ student.classroom?.name }}
              </span>
            </td>
            <td class="px-6 py-4">
              <div class="flex space-x-2">
                <button class="text-blue-600 hover:text-blue-800">Voir</button>
                <button class="text-niger-orange hover:text-orange-700">Modifier</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    
    <!-- Modal simple (placeholder) -->
    <div v-if="showModal" class="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-50" @click.self="showModal = false">
      <div class="bg-white rounded-xl p-6 w-full max-w-md">
        <h2 class="text-xl font-bold mb-4">Nouvel Élève</h2>
        <p class="text-gray-500 mb-4">Formulaire d'inscription à venir...</p>
        <button @click="showModal = false" class="btn-primary w-full">Fermer</button>
      </div>
    </div>
  </div>
</template>
