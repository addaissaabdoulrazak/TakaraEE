<script setup>
import { ref, computed } from 'vue'

// Liste des matières disponibles
const subjects = ref([
  { id: 1, name: 'Mathématiques', code: 'MATH' },
  { id: 2, name: 'Français', code: 'FR' },
  { id: 3, name: 'Physique-Chimie', code: 'PC' },
  { id: 4, name: 'Sciences de la Vie et de la Terre', code: 'SVT' },
  { id: 5, name: 'Histoire-Géographie', code: 'HG' },
  { id: 6, name: 'Anglais', code: 'ANG' },
  { id: 7, name: 'Philosophie', code: 'PHILO' },
  { id: 8, name: 'Éducation Physique et Sportive', code: 'EPS' },
  { id: 9, name: 'Arabe', code: 'AR' },
  { id: 10, name: 'Économie', code: 'ECO' },
  { id: 11, name: 'Comptabilité', code: 'COMPTA' },
  { id: 12, name: 'Informatique', code: 'INFO' },
  { id: 13, name: 'Dessin Technique', code: 'DT' },
  { id: 14, name: 'Électrotechnique', code: 'ELEC' }
])

// Liste des enseignants
const teachers = ref([
  {
    id: 1,
    matricule: 'ENS-2024-001',
    firstName: 'Moussa',
    lastName: 'IBRAHIM',
    gender: 'M',
    phone: '+227 90 12 34 56',
    email: 'moussa.ibrahim@education.ne',
    address: 'Quartier Plateau, Niamey',
    subjectIds: [1],
    status: 'active',
    hireDate: '2015-10-01'
  },
  {
    id: 2,
    matricule: 'ENS-2024-002',
    firstName: 'Aïcha',
    lastName: 'DIALLO',
    gender: 'F',
    phone: '+227 91 23 45 67',
    email: 'aicha.diallo@education.ne',
    address: 'Quartier Yantala, Niamey',
    subjectIds: [2],
    status: 'active',
    hireDate: '2018-10-01'
  },
  {
    id: 3,
    matricule: 'ENS-2024-003',
    firstName: 'Ali',
    lastName: 'BOUBACAR',
    gender: 'M',
    phone: '+227 92 34 56 78',
    email: 'ali.boubacar@education.ne',
    address: 'Quartier Koira Kano, Niamey',
    subjectIds: [3, 4],
    status: 'active',
    hireDate: '2012-10-01'
  },
  {
    id: 4,
    matricule: 'ENS-2024-004',
    firstName: 'Fatima',
    lastName: 'AMADOU',
    gender: 'F',
    phone: '+227 93 45 67 89',
    email: 'fatima.amadou@education.ne',
    address: 'Quartier Dar es Salam, Niamey',
    subjectIds: [4],
    status: 'active',
    hireDate: '2020-10-01'
  },
  {
    id: 5,
    matricule: 'ENS-2024-005',
    firstName: 'Issoufou',
    lastName: 'GARBA',
    gender: 'M',
    phone: '+227 94 56 78 90',
    email: 'issoufou.garba@education.ne',
    address: 'Quartier Gamkallé, Niamey',
    subjectIds: [5],
    status: 'active',
    hireDate: '2016-10-01'
  },
  {
    id: 6,
    matricule: 'ENS-2024-006',
    firstName: 'Mariama',
    lastName: 'SANI',
    gender: 'F',
    phone: '+227 95 67 89 01',
    email: 'mariama.sani@education.ne',
    address: 'Quartier Lazaret, Niamey',
    subjectIds: [6],
    status: 'active',
    hireDate: '2019-10-01'
  },
  {
    id: 7,
    matricule: 'ENS-2024-007',
    firstName: 'Hamidou',
    lastName: 'ABDOU',
    gender: 'M',
    phone: '+227 96 78 90 12',
    email: 'hamidou.abdou@education.ne',
    address: 'Quartier Nouveau Marché, Niamey',
    subjectIds: [7],
    status: 'active',
    hireDate: '2010-10-01'
  },
  {
    id: 8,
    matricule: 'ENS-2024-008',
    firstName: 'Daouda',
    lastName: 'YACOUBA',
    gender: 'M',
    phone: '+227 97 89 01 23',
    email: 'daouda.yacouba@education.ne',
    address: 'Quartier Talladjé, Niamey',
    subjectIds: [8],
    status: 'active',
    hireDate: '2017-10-01'
  }
])

// Recherche
const searchQuery = ref('')

// Filtres
const filterStatus = ref('all')
const filterSubject = ref('all')

// Enseignants filtrés
const filteredTeachers = computed(() => {
  return teachers.value.filter(teacher => {
    // Filtre recherche
    const searchMatch = searchQuery.value === '' || 
      teacher.firstName.toLowerCase().includes(searchQuery.value.toLowerCase()) ||
      teacher.lastName.toLowerCase().includes(searchQuery.value.toLowerCase()) ||
      teacher.matricule.toLowerCase().includes(searchQuery.value.toLowerCase())
    
    // Filtre statut
    const statusMatch = filterStatus.value === 'all' || teacher.status === filterStatus.value
    
    // Filtre matière
    const subjectMatch = filterSubject.value === 'all' || 
      teacher.subjectIds.includes(parseInt(filterSubject.value))
    
    return searchMatch && statusMatch && subjectMatch
  })
})

// Modal
const showModal = ref(false)
const editingTeacher = ref(null)
const newTeacher = ref({
  firstName: '',
  lastName: '',
  gender: 'M',
  phone: '',
  email: '',
  address: '',
  subjectIds: [],
  status: 'active',
  hireDate: ''
})

// Ouvrir modal ajout
const openAddModal = () => {
  editingTeacher.value = null
  newTeacher.value = {
    firstName: '',
    lastName: '',
    gender: 'M',
    phone: '',
    email: '',
    address: '',
    subjectIds: [],
    status: 'active',
    hireDate: new Date().toISOString().split('T')[0]
  }
  showModal.value = true
}

// Ouvrir modal modification
const openEditModal = (teacher) => {
  editingTeacher.value = teacher
  newTeacher.value = { ...teacher, subjectIds: [...teacher.subjectIds] }
  showModal.value = true
}

// Sauvegarder
const saveTeacher = () => {
  if (editingTeacher.value) {
    // Modifier
    const index = teachers.value.findIndex(t => t.id === editingTeacher.value.id)
    if (index !== -1) {
      teachers.value[index] = { ...newTeacher.value, id: editingTeacher.value.id, matricule: editingTeacher.value.matricule }
    }
  } else {
    // Ajouter
    const year = new Date().getFullYear()
    const num = String(teachers.value.length + 1).padStart(3, '0')
    teachers.value.push({
      ...newTeacher.value,
      id: Date.now(),
      matricule: `ENS-${year}-${num}`
    })
  }
  showModal.value = false
}

// Supprimer
const deleteTeacher = (teacher) => {
  if (confirm(`Supprimer l'enseignant ${teacher.firstName} ${teacher.lastName} ?`)) {
    teachers.value = teachers.value.filter(t => t.id !== teacher.id)
  }
}

// Modal détail
const showDetailModal = ref(false)
const selectedTeacher = ref(null)

const openDetailModal = (teacher) => {
  selectedTeacher.value = teacher
  showDetailModal.value = true
}

// Obtenir les noms des matières d'un enseignant
const getSubjectNames = (subjectIds) => {
  return subjectIds.map(id => subjects.value.find(s => s.id === id)?.name || '').filter(Boolean)
}

// Formater la date
const formatDate = (dateStr) => {
  if (!dateStr) return ''
  const date = new Date(dateStr)
  return date.toLocaleDateString('fr-FR', { day: '2-digit', month: 'long', year: 'numeric' })
}

// Toggle matière dans la sélection
const toggleSubject = (subjectId) => {
  const index = newTeacher.value.subjectIds.indexOf(subjectId)
  if (index === -1) {
    newTeacher.value.subjectIds.push(subjectId)
  } else {
    newTeacher.value.subjectIds.splice(index, 1)
  }
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Enseignants</h1>
        <p class="text-gray-500 mt-1">{{ teachers.length }} enseignants enregistrés</p>
      </div>
      <button 
        @click="openAddModal"
        class="flex items-center justify-center space-x-2 px-4 py-2.5 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors shadow-md"
      >
        <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
        </svg>
        <span>Nouvel Enseignant</span>
      </button>
    </div>

    <!-- Filtres et recherche -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-4">
      <div class="flex flex-col md:flex-row gap-4">
        <!-- Recherche -->
        <div class="flex-1 relative">
          <input 
            v-model="searchQuery"
            type="text"
            placeholder="Rechercher par nom ou matricule..."
            class="w-full pl-10 pr-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
          />
          <svg class="w-5 h-5 text-gray-400 absolute left-3 top-1/2 -translate-y-1/2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
          </svg>
        </div>
        
        <!-- Filtre statut -->
        <select 
          v-model="filterStatus"
          class="px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent bg-white"
        >
          <option value="all">Tous les statuts</option>
          <option value="active">Actif</option>
          <option value="inactive">Inactif</option>
          <option value="leave">En congé</option>
        </select>
        
        <!-- Filtre matière -->
        <select 
          v-model="filterSubject"
          class="px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent bg-white"
        >
          <option value="all">Toutes les matières</option>
          <option v-for="subject in subjects" :key="subject.id" :value="subject.id">
            {{ subject.name }}
          </option>
        </select>
      </div>
    </div>

    <!-- Liste des enseignants -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full">
          <thead class="bg-gray-50 border-b border-gray-200">
            <tr>
              <th class="px-4 py-3 text-left text-xs font-semibold text-gray-600 uppercase">Enseignant</th>
              <th class="px-4 py-3 text-left text-xs font-semibold text-gray-600 uppercase">Matricule</th>
              <th class="px-4 py-3 text-left text-xs font-semibold text-gray-600 uppercase hidden md:table-cell">Téléphone</th>
              <th class="px-4 py-3 text-left text-xs font-semibold text-gray-600 uppercase">Matières</th>
              <th class="px-4 py-3 text-left text-xs font-semibold text-gray-600 uppercase hidden lg:table-cell">Statut</th>
              <th class="px-4 py-3 text-center text-xs font-semibold text-gray-600 uppercase">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-200">
            <tr 
              v-for="teacher in filteredTeachers" 
              :key="teacher.id"
              class="hover:bg-gray-50 transition-colors"
            >
              <td class="px-4 py-3">
                <div class="flex items-center space-x-3">
                  <div :class="[
                    'w-10 h-10 rounded-full flex items-center justify-center text-white font-medium',
                    teacher.gender === 'F' ? 'bg-pink-500' : 'bg-blue-500'
                  ]">
                    {{ teacher.firstName.charAt(0) }}{{ teacher.lastName.charAt(0) }}
                  </div>
                  <div>
                    <p class="font-medium text-gray-900">{{ teacher.lastName }} {{ teacher.firstName }}</p>
                    <p class="text-sm text-gray-500 hidden sm:block">{{ teacher.email }}</p>
                  </div>
                </div>
              </td>
              <td class="px-4 py-3">
                <span class="text-sm font-mono text-gray-600">{{ teacher.matricule }}</span>
              </td>
              <td class="px-4 py-3 hidden md:table-cell">
                <span class="text-sm text-gray-600">{{ teacher.phone }}</span>
              </td>
              <td class="px-4 py-3">
                <div class="flex flex-wrap gap-1">
                  <span 
                    v-for="subjectId in teacher.subjectIds.slice(0, 2)" 
                    :key="subjectId"
                    class="px-2 py-0.5 bg-niger-green/10 text-niger-green text-xs rounded-full"
                  >
                    {{ subjects.find(s => s.id === subjectId)?.code }}
                  </span>
                  <span 
                    v-if="teacher.subjectIds.length > 2"
                    class="px-2 py-0.5 bg-gray-100 text-gray-600 text-xs rounded-full"
                  >
                    +{{ teacher.subjectIds.length - 2 }}
                  </span>
                </div>
              </td>
              <td class="px-4 py-3 hidden lg:table-cell">
                <span :class="[
                  'px-2 py-1 text-xs rounded-full font-medium',
                  teacher.status === 'active' ? 'bg-green-100 text-green-700' :
                  teacher.status === 'inactive' ? 'bg-red-100 text-red-700' :
                  'bg-yellow-100 text-yellow-700'
                ]">
                  {{ teacher.status === 'active' ? 'Actif' : teacher.status === 'inactive' ? 'Inactif' : 'En congé' }}
                </span>
              </td>
              <td class="px-4 py-3">
                <div class="flex items-center justify-center space-x-1">
                  <button 
                    @click="openDetailModal(teacher)"
                    class="p-2 text-gray-400 hover:text-niger-orange hover:bg-orange-50 rounded-lg transition-colors"
                    title="Voir détails"
                  >
                    <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                    </svg>
                  </button>
                  <button 
                    @click="openEditModal(teacher)"
                    class="p-2 text-gray-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors"
                    title="Modifier"
                  >
                    <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                    </svg>
                  </button>
                  <button 
                    @click="deleteTeacher(teacher)"
                    class="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
                    title="Supprimer"
                  >
                    <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                    </svg>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      
      <!-- Message si aucun résultat -->
      <div v-if="filteredTeachers.length === 0" class="text-center py-12">
        <svg class="w-16 h-16 mx-auto text-gray-300" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
        </svg>
        <h3 class="mt-4 text-lg font-medium text-gray-900">Aucun enseignant trouvé</h3>
        <p class="mt-2 text-gray-500">Modifiez vos critères de recherche ou ajoutez un nouvel enseignant</p>
      </div>
    </div>

    <!-- Modal Ajouter/Modifier -->
    <div v-if="showModal" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4 py-8">
        <div class="fixed inset-0 bg-black/50" @click="showModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-2xl w-full p-6 z-10 max-h-[90vh] overflow-y-auto">
          <h3 class="text-lg font-bold text-gray-900 mb-6">
            {{ editingTeacher ? 'Modifier l\'enseignant' : 'Nouvel enseignant' }}
          </h3>
          
          <form @submit.prevent="saveTeacher" class="space-y-6">
            <!-- Informations personnelles -->
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Prénom *</label>
                <input 
                  v-model="newTeacher.firstName"
                  type="text"
                  class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                  required
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Nom *</label>
                <input 
                  v-model="newTeacher.lastName"
                  type="text"
                  class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                  required
                />
              </div>
            </div>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Genre</label>
                <select 
                  v-model="newTeacher.gender"
                  class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                >
                  <option value="M">Masculin</option>
                  <option value="F">Féminin</option>
                </select>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Date d'embauche</label>
                <input 
                  v-model="newTeacher.hireDate"
                  type="date"
                  class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                />
              </div>
            </div>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Téléphone</label>
                <input 
                  v-model="newTeacher.phone"
                  type="tel"
                  placeholder="+227 XX XX XX XX"
                  class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Email</label>
                <input 
                  v-model="newTeacher.email"
                  type="email"
                  class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
                />
              </div>
            </div>
            
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Adresse</label>
              <input 
                v-model="newTeacher.address"
                type="text"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
              />
            </div>
            
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Statut</label>
              <select 
                v-model="newTeacher.status"
                class="w-full px-4 py-2.5 border border-gray-300 rounded-lg focus:ring-2 focus:ring-niger-orange focus:border-transparent"
              >
                <option value="active">Actif</option>
                <option value="inactive">Inactif</option>
                <option value="leave">En congé</option>
              </select>
            </div>
            
            <!-- Matières enseignées -->
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-2">Matières enseignées *</label>
              <div class="grid grid-cols-2 md:grid-cols-3 gap-2 max-h-48 overflow-y-auto p-3 bg-gray-50 rounded-lg border border-gray-200">
                <label 
                  v-for="subject in subjects" 
                  :key="subject.id"
                  class="flex items-center space-x-2 p-2 rounded hover:bg-white cursor-pointer"
                >
                  <input 
                    type="checkbox"
                    :checked="newTeacher.subjectIds.includes(subject.id)"
                    @change="toggleSubject(subject.id)"
                    class="w-4 h-4 text-niger-orange rounded border-gray-300 focus:ring-niger-orange"
                  />
                  <span class="text-sm text-gray-700">{{ subject.name }}</span>
                </label>
              </div>
              <p v-if="newTeacher.subjectIds.length === 0" class="mt-1 text-sm text-red-500">
                Sélectionnez au moins une matière
              </p>
            </div>
            
            <!-- Boutons -->
            <div class="flex justify-end space-x-3 pt-4 border-t">
              <button 
                type="button" 
                @click="showModal = false"
                class="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50 transition-colors"
              >
                Annuler
              </button>
              <button 
                type="submit"
                :disabled="newTeacher.subjectIds.length === 0"
                class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
              >
                {{ editingTeacher ? 'Enregistrer' : 'Ajouter' }}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>

    <!-- Modal Détail -->
    <div v-if="showDetailModal && selectedTeacher" class="fixed inset-0 z-50 overflow-y-auto">
      <div class="flex items-center justify-center min-h-screen px-4 py-8">
        <div class="fixed inset-0 bg-black/50" @click="showDetailModal = false"></div>
        <div class="relative bg-white rounded-xl shadow-xl max-w-lg w-full p-6 z-10">
          <!-- Header -->
          <div class="flex items-start justify-between mb-6">
            <div class="flex items-center space-x-4">
              <div :class="[
                'w-16 h-16 rounded-full flex items-center justify-center text-white text-xl font-bold',
                selectedTeacher.gender === 'F' ? 'bg-pink-500' : 'bg-blue-500'
              ]">
                {{ selectedTeacher.firstName.charAt(0) }}{{ selectedTeacher.lastName.charAt(0) }}
              </div>
              <div>
                <h3 class="text-xl font-bold text-gray-900">
                  {{ selectedTeacher.lastName }} {{ selectedTeacher.firstName }}
                </h3>
                <p class="text-sm text-gray-500 font-mono">{{ selectedTeacher.matricule }}</p>
              </div>
            </div>
            <button @click="showDetailModal = false" class="text-gray-400 hover:text-gray-600">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
          
          <!-- Infos -->
          <div class="space-y-4">
            <div class="grid grid-cols-2 gap-4">
              <div>
                <p class="text-sm text-gray-500">Téléphone</p>
                <p class="font-medium">{{ selectedTeacher.phone || '-' }}</p>
              </div>
              <div>
                <p class="text-sm text-gray-500">Email</p>
                <p class="font-medium text-sm">{{ selectedTeacher.email || '-' }}</p>
              </div>
            </div>
            
            <div>
              <p class="text-sm text-gray-500">Adresse</p>
              <p class="font-medium">{{ selectedTeacher.address || '-' }}</p>
            </div>
            
            <div class="grid grid-cols-2 gap-4">
              <div>
                <p class="text-sm text-gray-500">Date d'embauche</p>
                <p class="font-medium">{{ formatDate(selectedTeacher.hireDate) }}</p>
              </div>
              <div>
                <p class="text-sm text-gray-500">Statut</p>
                <span :class="[
                  'px-2 py-1 text-xs rounded-full font-medium',
                  selectedTeacher.status === 'active' ? 'bg-green-100 text-green-700' :
                  selectedTeacher.status === 'inactive' ? 'bg-red-100 text-red-700' :
                  'bg-yellow-100 text-yellow-700'
                ]">
                  {{ selectedTeacher.status === 'active' ? 'Actif' : selectedTeacher.status === 'inactive' ? 'Inactif' : 'En congé' }}
                </span>
              </div>
            </div>
            
            <div>
              <p class="text-sm text-gray-500 mb-2">Matières enseignées</p>
              <div class="flex flex-wrap gap-2">
                <span 
                  v-for="name in getSubjectNames(selectedTeacher.subjectIds)" 
                  :key="name"
                  class="px-3 py-1 bg-niger-green/10 text-niger-green text-sm rounded-full"
                >
                  {{ name }}
                </span>
              </div>
            </div>
          </div>
          
          <!-- Actions -->
          <div class="flex justify-end space-x-3 mt-6 pt-4 border-t">
            <button 
              @click="showDetailModal = false; openEditModal(selectedTeacher)"
              class="px-4 py-2 bg-niger-orange text-white rounded-lg hover:bg-orange-600 transition-colors"
            >
              Modifier
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
