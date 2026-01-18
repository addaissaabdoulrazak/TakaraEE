<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const authStore = useAuthStore()

// Liste des années scolaires
const schoolYears = ref([
  {
    id: 1,
    name: '2025-2026',
    startDate: '2025-10-01',
    endDate: '2026-07-15',
    isCurrent: true,
    status: 'active'
  },
  {
    id: 2,
    name: '2024-2025',
    startDate: '2024-10-01',
    endDate: '2025-07-15',
    isCurrent: false,
    status: 'closed'
  },
  {
    id: 3,
    name: '2023-2024',
    startDate: '2023-10-01',
    endDate: '2024-07-15',
    isCurrent: false,
    status: 'archived'
  }
])

// Modal pour ajouter une année scolaire
const showAddModal = ref(false)
const newSchoolYear = ref({
  name: '',
  startDate: '',
  endDate: ''
})

// Sélectionner une année scolaire et aller au dashboard
const selectSchoolYear = (year) => {
  // Stocker l'année scolaire sélectionnée dans le store
  authStore.setCurrentSchoolYear(year)
  // Rediriger vers le dashboard
  router.push('/app')
}

// Ajouter une nouvelle année scolaire
const addSchoolYear = () => {
  if (newSchoolYear.value.name && newSchoolYear.value.startDate && newSchoolYear.value.endDate) {
    schoolYears.value.unshift({
      id: Date.now(),
      name: newSchoolYear.value.name,
      startDate: newSchoolYear.value.startDate,
      endDate: newSchoolYear.value.endDate,
      isCurrent: false,
      status: 'active'
    })
    showAddModal.value = false
    newSchoolYear.value = { name: '', startDate: '', endDate: '' }
  }
}

// Retourner aux modules
const goBack = () => {
  router.push('/')
}

// Formatage de la date
const formatDate = (dateStr) => {
  const date = new Date(dateStr)
  return date.toLocaleDateString('fr-FR', { day: '2-digit', month: 'long', year: 'numeric' })
}

// Couleur du statut
const getStatusColor = (status) => {
  switch (status) {
    case 'active': return 'bg-green-100 text-green-800'
    case 'closed': return 'bg-yellow-100 text-yellow-800'
    case 'archived': return 'bg-gray-100 text-gray-600'
    default: return 'bg-gray-100 text-gray-600'
  }
}

const getStatusLabel = (status) => {
  switch (status) {
    case 'active': return 'Active'
    case 'closed': return 'Clôturée'
    case 'archived': return 'Archivée'
    default: return status
  }
}
</script>

<template>
  <div class="min-h-screen bg-gray-100">
    <!-- Header -->
    <header class="bg-white shadow-sm">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between items-center h-16">
          <!-- Retour -->
          <button 
            @click="goBack"
            class="flex items-center space-x-2 text-gray-600 hover:text-gray-900 transition-colors"
          >
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            <span>Retour aux modules</span>
          </button>
          
          <!-- Logo -->
          <div class="flex items-center space-x-3">
            <div class="w-8 h-8 bg-niger-green rounded-lg flex items-center justify-center">
              <span class="text-white font-bold">T</span>
            </div>
            <span class="text-lg font-semibold text-gray-800">Takara</span>
          </div>
          
          <!-- User -->
          <div class="flex items-center space-x-2 text-gray-600">
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
            </svg>
            <span>{{ authStore.fullName }}</span>
          </div>
        </div>
      </div>
    </header>

    <!-- Contenu principal -->
    <main class="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- Titre et bouton ajouter -->
      <div class="flex justify-between items-center mb-8">
        <div>
          <h1 class="text-2xl font-bold text-gray-900">Années Scolaires</h1>
          <p class="text-gray-500 mt-1">Sélectionnez une année scolaire pour accéder au tableau de bord</p>
        </div>
        <button 
          @click="showAddModal = true"
          class="flex items-center space-x-2 px-4 py-2.5 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors shadow-md"
        >
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
          </svg>
          <span>Nouvelle Année</span>
        </button>
      </div>

      <!-- Liste des années scolaires -->
      <div class="grid gap-4">
        <div 
          v-for="year in schoolYears" 
          :key="year.id"
          @click="selectSchoolYear(year)"
          class="bg-white rounded-xl shadow-sm border border-gray-200 p-6 hover:shadow-md hover:border-niger-orange transition-all cursor-pointer group"
        >
          <div class="flex items-center justify-between">
            <div class="flex items-center space-x-4">
              <!-- Icône calendrier -->
              <div class="w-14 h-14 bg-gradient-to-br from-niger-orange to-orange-500 rounded-xl flex items-center justify-center group-hover:scale-105 transition-transform">
                <svg class="w-7 h-7 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
              </div>
              
              <!-- Infos année -->
              <div>
                <div class="flex items-center space-x-3">
                  <h3 class="text-xl font-bold text-gray-900">{{ year.name }}</h3>
                  <span v-if="year.isCurrent" class="px-2 py-0.5 bg-niger-green text-white text-xs rounded-full font-medium">
                    Année en cours
                  </span>
                  <span :class="['px-2 py-0.5 text-xs rounded-full font-medium', getStatusColor(year.status)]">
                    {{ getStatusLabel(year.status) }}
                  </span>
                </div>
                <p class="text-gray-500 mt-1">
                  Du {{ formatDate(year.startDate) }} au {{ formatDate(year.endDate) }}
                </p>
              </div>
            </div>
            
            <!-- Flèche -->
            <div class="flex items-center space-x-3">
              <span class="text-sm text-gray-400 group-hover:text-niger-orange transition-colors">
                Accéder au tableau de bord
              </span>
              <svg class="w-5 h-5 text-gray-400 group-hover:text-niger-orange group-hover:translate-x-1 transition-all" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      <!-- Message si aucune année -->
      <div v-if="schoolYears.length === 0" class="text-center py-16">
        <svg class="w-16 h-16 mx-auto text-gray-300" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
        </svg>
        <h3 class="mt-4 text-lg font-medium text-gray-900">Aucune année scolaire</h3>
        <p class="mt-2 text-gray-500">Créez votre première année scolaire pour commencer</p>
        <button 
          @click="showAddModal = true"
          class="mt-4 px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors"
        >
          Créer une année scolaire
        </button>
      </div>
    </main>

    <!-- Modal Ajouter une année scolaire -->
    <div v-if="showAddModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <!-- Overlay -->
        <div class="fixed inset-0 bg-black/50 transition-opacity" @click="showAddModal = false"></div>
        
        <!-- Modal -->
        <div class="relative bg-white rounded-xl shadow-xl max-w-md w-full p-6 z-10">
          <div class="flex items-center justify-between mb-6">
            <h3 class="text-lg font-bold text-gray-900">Nouvelle Année Scolaire</h3>
            <button @click="showAddModal = false" class="text-gray-400 hover:text-gray-600">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
          
          <form @submit.prevent="addSchoolYear" class="space-y-4">
            <!-- Nom de l'année -->
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Nom de l'année</label>
              <input 
                v-model="newSchoolYear.name"
                type="text"
                placeholder="Ex: 2026-2027"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                required
              />
            </div>
            
            <!-- Date de début -->
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Date de début</label>
              <input 
                v-model="newSchoolYear.startDate"
                type="date"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                required
              />
            </div>
            
            <!-- Date de fin -->
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Date de fin</label>
              <input 
                v-model="newSchoolYear.endDate"
                type="date"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                required
              />
            </div>
            
            <!-- Boutons -->
            <div class="flex justify-end space-x-3 pt-4">
              <button 
                type="button"
                @click="showAddModal = false"
                class="px-4 py-2 border border-gray-300 rounded-lg text-gray-700 hover:bg-gray-50 transition-colors"
              >
                Annuler
              </button>
              <button 
                type="submit"
                class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors"
              >
                Créer l'année
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>
