<script setup>
import { ref, computed } from 'vue'

// Définition des séries disponibles (uniquement pour le Lycée)
const allSeries = ref([
  // Séries générales - Bac nigérien
  { id: 1, code: 'A', name: 'Littéraire', type: 'general' },
  { id: 2, code: 'C', name: 'Mathématiques', type: 'general' },
  { id: 3, code: 'D', name: 'Sciences Expérimentales', type: 'general' },
  // Séries générales - Bac français
  { id: 13, code: 'S', name: 'Scientifique (Bac français)', type: 'francais' },
  { id: 14, code: 'L', name: 'Littéraire (Bac français)', type: 'francais' },
  { id: 15, code: 'ES', name: 'Économique et Social (Bac français)', type: 'francais' },
  // Séries techniques
  { id: 4, code: 'E', name: 'Mathématiques et Techniques', type: 'technique' },
  { id: 5, code: 'F1', name: 'Fabrication Mécanique', type: 'technique' },
  { id: 6, code: 'F2', name: 'Électronique', type: 'technique' },
  { id: 7, code: 'F3', name: 'Électrotechnique', type: 'technique' },
  { id: 8, code: 'F4', name: 'Génie Civil', type: 'technique' },
  { id: 9, code: 'G1', name: 'Techniques Administratives', type: 'technique' },
  { id: 10, code: 'G2', name: 'Techniques Quantitatives de Gestion', type: 'technique' },
  { id: 11, code: 'G3', name: 'Techniques Commerciales', type: 'technique' },
  { id: 12, code: 'H', name: 'Informatique', type: 'technique' }
])

// Cycles (Sections) avec leurs niveaux
const cycles = ref([
  {
    id: 1,
    code: 'PRIM',
    name: 'Primaire',
    description: 'Enseignement primaire',
    color: 'from-blue-500 to-blue-600',
    hasSeries: false,
    levels: [
      { id: 1, code: 'CI', name: 'Cours d\'Initiation', order: 1 },
      { id: 2, code: 'CP', name: 'Cours Préparatoire', order: 2 },
      { id: 3, code: 'CE1', name: 'Cours Élémentaire 1', order: 3 },
      { id: 4, code: 'CE2', name: 'Cours Élémentaire 2', order: 4 },
      { id: 5, code: 'CM1', name: 'Cours Moyen 1', order: 5 },
      { id: 6, code: 'CM2', name: 'Cours Moyen 2', order: 6 }
    ]
  },
  {
    id: 2,
    code: 'COL',
    name: 'Collège',
    description: 'Enseignement secondaire premier cycle',
    color: 'from-green-500 to-green-600',
    hasSeries: false,
    levels: [
      { id: 7, code: '6E', name: 'Sixième', order: 1 },
      { id: 8, code: '5E', name: 'Cinquième', order: 2 },
      { id: 9, code: '4E', name: 'Quatrième', order: 3 },
      { id: 10, code: '3E', name: 'Troisième', order: 4 }
    ]
  },
  {
    id: 3,
    code: 'LYC',
    name: 'Lycée',
    description: 'Enseignement secondaire second cycle',
    color: 'from-purple-500 to-purple-600',
    hasSeries: true,
    levels: [
      { id: 11, code: '2NDE', name: 'Seconde', order: 1, seriesIds: [1, 2, 3, 4] },
      { id: 12, code: '1ERE', name: 'Première', order: 2, seriesIds: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12] },
      { id: 13, code: 'TLE', name: 'Terminale', order: 3, seriesIds: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12] }
    ]
  }
])

// État d'expansion des cycles
const expandedCycles = ref([1, 2, 3])

const toggleCycle = (cycleId) => {
  const index = expandedCycles.value.indexOf(cycleId)
  if (index === -1) {
    expandedCycles.value.push(cycleId)
  } else {
    expandedCycles.value.splice(index, 1)
  }
}

const isExpanded = (cycleId) => expandedCycles.value.includes(cycleId)

// Modals
const showCycleModal = ref(false)
const showLevelModal = ref(false)
const showSeriesModal = ref(false)

const editingCycle = ref(null)
const editingLevel = ref(null)
const selectedCycleId = ref(null)
const selectedLevelId = ref(null)

// Formulaires
const newCycle = ref({ code: '', name: '', description: '', hasSeries: false })
const newLevel = ref({ code: '', name: '', order: 1, seriesIds: [] })

// CRUD Cycles
const openAddCycle = () => {
  editingCycle.value = null
  newCycle.value = { code: '', name: '', description: '', hasSeries: false }
  showCycleModal.value = true
}

const openEditCycle = (cycle) => {
  editingCycle.value = cycle
  newCycle.value = { ...cycle }
  showCycleModal.value = true
}

const saveCycle = () => {
  if (editingCycle.value) {
    const index = cycles.value.findIndex(c => c.id === editingCycle.value.id)
    if (index !== -1) {
      cycles.value[index] = { ...cycles.value[index], ...newCycle.value }
    }
  } else {
    cycles.value.push({
      id: Date.now(),
      ...newCycle.value,
      color: 'from-gray-500 to-gray-600',
      levels: []
    })
  }
  showCycleModal.value = false
}

const deleteCycle = (cycle) => {
  if (confirm(`Supprimer le cycle "${cycle.name}" et tous ses niveaux ?`)) {
    cycles.value = cycles.value.filter(c => c.id !== cycle.id)
  }
}

// CRUD Niveaux
const openAddLevel = (cycleId) => {
  selectedCycleId.value = cycleId
  editingLevel.value = null
  const cycle = cycles.value.find(c => c.id === cycleId)
  newLevel.value = { code: '', name: '', order: (cycle?.levels.length || 0) + 1, seriesIds: [] }
  showLevelModal.value = true
}

const openEditLevel = (cycleId, level) => {
  selectedCycleId.value = cycleId
  editingLevel.value = level
  newLevel.value = { ...level, seriesIds: level.seriesIds ? [...level.seriesIds] : [] }
  showLevelModal.value = true
}

const saveLevel = () => {
  const cycle = cycles.value.find(c => c.id === selectedCycleId.value)
  if (!cycle) return
  if (editingLevel.value) {
    const index = cycle.levels.findIndex(l => l.id === editingLevel.value.id)
    if (index !== -1) {
      cycle.levels[index] = { ...cycle.levels[index], ...newLevel.value }
    }
  } else {
    cycle.levels.push({ id: Date.now(), ...newLevel.value })
  }
  showLevelModal.value = false
}

const deleteLevel = (cycleId, level) => {
  if (confirm(`Supprimer le niveau "${level.name}" ?`)) {
    const cycle = cycles.value.find(c => c.id === cycleId)
    if (cycle) {
      cycle.levels = cycle.levels.filter(l => l.id !== level.id)
    }
  }
}

// Gestion des séries
const openSeriesModal = (cycleId, level) => {
  selectedCycleId.value = cycleId
  selectedLevelId.value = level.id
  editingLevel.value = level
  newLevel.value = { ...level, seriesIds: level.seriesIds ? [...level.seriesIds] : [] }
  showSeriesModal.value = true
}

const toggleSeries = (seriesId) => {
  const index = newLevel.value.seriesIds.indexOf(seriesId)
  if (index === -1) {
    newLevel.value.seriesIds.push(seriesId)
  } else {
    newLevel.value.seriesIds.splice(index, 1)
  }
}

const saveSeries = () => {
  const cycle = cycles.value.find(c => c.id === selectedCycleId.value)
  if (cycle) {
    const level = cycle.levels.find(l => l.id === selectedLevelId.value)
    if (level) {
      level.seriesIds = [...newLevel.value.seriesIds]
    }
  }
  showSeriesModal.value = false
}

const getSeriesNames = (seriesIds) => {
  if (!seriesIds || seriesIds.length === 0) return []
  return seriesIds.map(id => allSeries.value.find(s => s.id === id)).filter(Boolean)
}

const getSeriesBadgeClass = (type) => {
  switch (type) {
    case 'general':
      return 'bg-blue-100 text-blue-700'
    case 'francais':
      return 'bg-green-100 text-green-700'
    case 'technique':
      return 'bg-orange-100 text-orange-700'
    default:
      return 'bg-gray-100 text-gray-700'
  }
}

const selectedCycle = computed(() => cycles.value.find(c => c.id === selectedCycleId.value))
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Cycles, Niveaux & Séries</h1>
        <p class="text-gray-500 mt-1">Gérez la structure pédagogique de l'établissement</p>
      </div>
      <button @click="openAddCycle" class="flex items-center justify-center space-x-2 px-4 py-2.5 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors shadow-md">
        <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
        </svg>
        <span>Nouveau Cycle</span>
      </button>
    </div>

    <!-- Légende -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-4">
      <div class="flex flex-wrap items-center gap-4 text-sm">
        <div class="flex items-center gap-2">
          <div class="w-4 h-4 rounded bg-gradient-to-r from-blue-500 to-blue-600"></div>
          <span class="text-gray-600">Primaire (sans série)</span>
        </div>
        <div class="flex items-center gap-2">
          <div class="w-4 h-4 rounded bg-gradient-to-r from-green-500 to-green-600"></div>
          <span class="text-gray-600">Collège (sans série)</span>
        </div>
        <div class="flex items-center gap-2">
          <div class="w-4 h-4 rounded bg-gradient-to-r from-purple-500 to-purple-600"></div>
          <span class="text-gray-600">Lycée (avec séries A, C, D, E, F, G, H...)</span>
        </div>
      </div>
    </div>

    <!-- Liste des cycles -->
    <div class="space-y-4">
      <div v-for="cycle in cycles" :key="cycle.id" class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
        <!-- En-tête du cycle -->
        <div class="flex items-center justify-between p-4 cursor-pointer hover:bg-gray-50 transition-colors" @click="toggleCycle(cycle.id)">
          <div class="flex items-center space-x-4">
            <button class="p-1 rounded hover:bg-gray-200 transition-colors">
              <svg :class="['w-5 h-5 text-gray-500 transition-transform', isExpanded(cycle.id) ? 'rotate-90' : '']" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
              </svg>
            </button>
            <div :class="['w-14 h-14 bg-gradient-to-br rounded-xl flex items-center justify-center', cycle.color]">
              <span class="text-white font-bold text-lg">{{ cycle.code }}</span>
            </div>
            <div>
              <div class="flex items-center gap-2">
                <h3 class="text-lg font-semibold text-gray-900">{{ cycle.name }}</h3>
                <span v-if="cycle.hasSeries" class="px-2 py-0.5 bg-purple-100 text-purple-700 text-xs rounded-full">Avec séries</span>
              </div>
              <p class="text-sm text-gray-500">{{ cycle.description }}</p>
            </div>
          </div>
          <div class="flex items-center space-x-4">
            <span class="px-3 py-1 bg-niger-orange/10 text-niger-orange rounded-full text-sm font-medium">
              {{ cycle.levels.length }} niveau{{ cycle.levels.length > 1 ? 'x' : '' }}
            </span>
            <div class="flex items-center space-x-1" @click.stop>
              <button @click="openEditCycle(cycle)" class="p-2 text-gray-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors">
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </button>
              <button @click="deleteCycle(cycle)" class="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors">
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
              </button>
            </div>
          </div>
        </div>

        <!-- Niveaux du cycle -->
        <div v-show="isExpanded(cycle.id)" class="border-t border-gray-200 bg-gray-50/50">
          <div class="p-4">
            <div class="flex items-center justify-between mb-4">
              <h4 class="text-sm font-medium text-gray-700">Niveaux</h4>
              <button @click="openAddLevel(cycle.id)" class="flex items-center space-x-1 px-3 py-1.5 text-sm bg-white border border-gray-300 rounded-lg hover:bg-gray-50 transition-colors">
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
                </svg>
                <span>Ajouter un niveau</span>
              </button>
            </div>

            <!-- Affichage INLINE pour cycles SANS séries (Primaire, Collège) -->
            <div v-if="cycle.levels.length > 0 && !cycle.hasSeries" class="flex flex-wrap gap-2">
              <div v-for="level in cycle.levels" :key="level.id" class="group inline-flex items-center gap-2 bg-white border border-gray-200 rounded-lg px-3 py-2 hover:border-niger-orange hover:shadow-sm transition-all">
                <span class="w-6 h-6 bg-niger-orange/10 rounded flex items-center justify-center text-niger-orange font-bold text-xs">{{ level.order }}</span>
                <span class="font-medium text-gray-900">{{ level.name }}</span>
                <span class="text-xs text-gray-500 font-mono bg-gray-100 px-1.5 py-0.5 rounded">{{ level.code }}</span>
                <div class="hidden group-hover:flex items-center space-x-1 ml-1">
                  <button @click.stop="openEditLevel(cycle.id, level)" class="p-1 text-gray-400 hover:text-blue-600 rounded transition-colors">
                    <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                    </svg>
                  </button>
                  <button @click.stop="deleteLevel(cycle.id, level)" class="p-1 text-gray-400 hover:text-red-600 rounded transition-colors">
                    <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                    </svg>
                  </button>
                </div>
              </div>
            </div>

            <!-- Affichage CARDS pour cycles AVEC séries (Lycée) -->
            <div v-else-if="cycle.levels.length > 0 && cycle.hasSeries" class="space-y-3">
              <div v-for="level in cycle.levels" :key="level.id" class="bg-white rounded-lg border border-gray-200 p-4 hover:border-niger-orange hover:shadow-sm transition-all">
                <div class="flex items-start justify-between">
                  <div class="flex items-center space-x-3">
                    <div class="w-10 h-10 bg-niger-orange/10 rounded-lg flex items-center justify-center">
                      <span class="text-niger-orange font-bold text-sm">{{ level.order }}</span>
                    </div>
                    <div>
                      <div class="flex items-center gap-2">
                        <p class="font-medium text-gray-900">{{ level.name }}</p>
                        <span class="text-xs text-gray-500 font-mono bg-gray-100 px-1.5 py-0.5 rounded">{{ level.code }}</span>
                      </div>
                      <!-- Séries -->
                      <div v-if="level.seriesIds && level.seriesIds.length > 0" class="mt-2">
                        <div class="flex flex-wrap gap-1">
                          <span v-for="series in getSeriesNames(level.seriesIds)" :key="series.id" :class="['px-2 py-0.5 text-xs rounded-full', getSeriesBadgeClass(series.type)]">
                            {{ series.code }}
                          </span>
                        </div>
                      </div>
                      <p v-else class="text-xs text-gray-400 mt-1">Aucune série configurée</p>
                    </div>
                  </div>
                  <div class="flex items-center space-x-1">
                    <button v-if="cycle.hasSeries" @click="openSeriesModal(cycle.id, level)" class="p-2 text-gray-400 hover:text-purple-600 hover:bg-purple-50 rounded-lg transition-colors" title="Gérer les séries">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z" />
                      </svg>
                    </button>
                    <button @click="openEditLevel(cycle.id, level)" class="p-2 text-gray-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                      </svg>
                    </button>
                    <button @click="deleteLevel(cycle.id, level)" class="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                      </svg>
                    </button>
                  </div>
                </div>
              </div>
            </div>
            <div v-else class="text-center py-8 text-gray-500">
              <p>Aucun niveau défini pour ce cycle</p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal Cycle -->
    <div v-if="showCycleModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <div class="fixed inset-0 bg-black/50" @click="showCycleModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-md w-full p-6 z-10">
          <h3 class="text-lg font-bold text-gray-900 mb-6">{{ editingCycle ? 'Modifier le cycle' : 'Nouveau cycle' }}</h3>
          <form @submit.prevent="saveCycle" class="space-y-4">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Nom du cycle *</label>
              <input v-model="newCycle.name" type="text" placeholder="Ex: Primaire, Collège, Lycée" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Code *</label>
              <input v-model="newCycle.code" type="text" placeholder="Ex: PRIM, COL, LYC" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Description</label>
              <textarea v-model="newCycle.description" rows="2" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"></textarea>
            </div>
            <div>
              <label class="flex items-center space-x-3 cursor-pointer">
                <input v-model="newCycle.hasSeries" type="checkbox" class="w-4 h-4 text-niger-orange rounded border-gray-300 focus:ring-niger-orange" />
                <span class="text-sm text-gray-700">Ce cycle a des séries (A, C, D, E, F, G, H...)</span>
              </label>
              <p class="text-xs text-gray-500 mt-1 ml-7">Cocher uniquement pour le Lycée</p>
            </div>
            <div class="flex justify-end space-x-3 pt-4">
              <button type="button" @click="showCycleModal = false" class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">Annuler</button>
              <button type="submit" class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600">{{ editingCycle ? 'Enregistrer' : 'Créer' }}</button>
            </div>
          </form>
        </div>
      </div>
    </div>

    <!-- Modal Niveau -->
    <div v-if="showLevelModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <div class="fixed inset-0 bg-black/50" @click="showLevelModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-md w-full p-6 z-10">
          <h3 class="text-lg font-bold text-gray-900 mb-2">{{ editingLevel ? 'Modifier le niveau' : 'Nouveau niveau' }}</h3>
          <p class="text-sm text-gray-500 mb-6">Cycle: {{ selectedCycle?.name }}</p>
          <form @submit.prevent="saveLevel" class="space-y-4">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Nom du niveau *</label>
              <input v-model="newLevel.name" type="text" placeholder="Ex: Sixième, Seconde, CM2" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
            </div>
            <div class="grid grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Code *</label>
                <input v-model="newLevel.code" type="text" placeholder="Ex: 6E, 2NDE" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" required />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Ordre</label>
                <input v-model.number="newLevel.order" type="number" min="1" class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent" />
              </div>
            </div>
            <div class="flex justify-end space-x-3 pt-4">
              <button type="button" @click="showLevelModal = false" class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">Annuler</button>
              <button type="submit" class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600">{{ editingLevel ? 'Enregistrer' : 'Créer' }}</button>
            </div>
          </form>
        </div>
      </div>
    </div>

    <!-- Modal Séries -->
    <div v-if="showSeriesModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4">
        <div class="fixed inset-0 bg-black/50" @click="showSeriesModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-lg w-full p-6 z-10 max-h-[90vh] overflow-y-auto">
          <h3 class="text-lg font-bold text-gray-900 mb-2">Gérer les séries</h3>
          <p class="text-sm text-gray-500 mb-6">Niveau: {{ editingLevel?.name }}</p>
          <div class="space-y-4">
            <!-- Séries générales - Bac nigérien -->
            <div>
              <h4 class="text-sm font-medium text-blue-700 mb-2 flex items-center gap-2">
                <span class="w-3 h-3 rounded-full bg-blue-500"></span>
                Séries générales (Bac nigérien)
              </h4>
              <div class="grid grid-cols-2 gap-2">
                <label v-for="series in allSeries.filter(s => s.type === 'general')" :key="series.id" class="flex items-center space-x-2 p-2 rounded-lg border border-gray-200 hover:border-blue-400 cursor-pointer transition-colors" :class="newLevel.seriesIds.includes(series.id) ? 'bg-blue-50 border-blue-300' : ''">
                  <input type="checkbox" :checked="newLevel.seriesIds.includes(series.id)" @change="toggleSeries(series.id)" class="w-4 h-4 text-blue-600 rounded border-gray-300" />
                  <div>
                    <span class="font-medium text-gray-900">Série {{ series.code }}</span>
                    <p class="text-xs text-gray-500">{{ series.name }}</p>
                  </div>
                </label>
              </div>
            </div>
            <!-- Séries générales - Bac français -->
            <div>
              <h4 class="text-sm font-medium text-green-700 mb-2 flex items-center gap-2">
                <span class="w-3 h-3 rounded-full bg-green-500"></span>
                Séries générales (Bac français)
              </h4>
              <div class="grid grid-cols-2 gap-2">
                <label v-for="series in allSeries.filter(s => s.type === 'francais')" :key="series.id" class="flex items-center space-x-2 p-2 rounded-lg border border-gray-200 hover:border-green-400 cursor-pointer transition-colors" :class="newLevel.seriesIds.includes(series.id) ? 'bg-green-50 border-green-300' : ''">
                  <input type="checkbox" :checked="newLevel.seriesIds.includes(series.id)" @change="toggleSeries(series.id)" class="w-4 h-4 text-green-600 rounded border-gray-300" />
                  <div>
                    <span class="font-medium text-gray-900">Série {{ series.code }}</span>
                    <p class="text-xs text-gray-500">{{ series.name }}</p>
                  </div>
                </label>
              </div>
            </div>
            <!-- Séries techniques -->
            <div>
              <h4 class="text-sm font-medium text-orange-700 mb-2 flex items-center gap-2">
                <span class="w-3 h-3 rounded-full bg-orange-500"></span>
                Séries techniques
              </h4>
              <div class="grid grid-cols-2 gap-2 max-h-48 overflow-y-auto">
                <label v-for="series in allSeries.filter(s => s.type === 'technique')" :key="series.id" class="flex items-center space-x-2 p-2 rounded-lg border border-gray-200 hover:border-orange-400 cursor-pointer transition-colors" :class="newLevel.seriesIds.includes(series.id) ? 'bg-orange-50 border-orange-300' : ''">
                  <input type="checkbox" :checked="newLevel.seriesIds.includes(series.id)" @change="toggleSeries(series.id)" class="w-4 h-4 text-orange-600 rounded border-gray-300" />
                  <div>
                    <span class="font-medium text-gray-900">Série {{ series.code }}</span>
                    <p class="text-xs text-gray-500">{{ series.name }}</p>
                  </div>
                </label>
              </div>
            </div>
          </div>
          <div class="flex justify-end space-x-3 pt-6 mt-4 border-t">
            <button @click="showSeriesModal = false" class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">Annuler</button>
            <button @click="saveSeries" class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600">Enregistrer</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
