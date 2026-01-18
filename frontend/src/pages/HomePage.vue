<script setup>
import { ref } from 'vue'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()

// Statistiques du tableau de bord
const stats = ref([
  { 
    title: 'Total Élèves', 
    value: '1,248', 
    change: '+12%',
    changeType: 'increase',
    icon: 'users',
    color: 'bg-blue-500'
  },
  { 
    title: 'Classes', 
    value: '32', 
    change: '+2',
    changeType: 'increase',
    icon: 'academic-cap',
    color: 'bg-purple-500'
  },
  { 
    title: 'Moyenne Générale', 
    value: '12.45', 
    change: '+0.5',
    changeType: 'increase',
    icon: 'chart-bar',
    color: 'bg-niger-green'
  },
  { 
    title: 'Taux de Réussite', 
    value: '78%', 
    change: '+5%',
    changeType: 'increase',
    icon: 'badge-check',
    color: 'bg-niger-orange'
  }
])

// Activités récentes
const recentActivities = ref([
  { id: 1, action: 'Notes ajoutées', detail: 'Maths - Terminale D', time: 'Il y a 5 min', user: 'M. Diallo' },
  { id: 2, action: 'Nouvel élève inscrit', detail: 'AMADOU Ibrahim', time: 'Il y a 30 min', user: 'Secrétariat' },
  { id: 3, action: 'Bulletin généré', detail: 'Seconde C - 1er Trimestre', time: 'Il y a 1h', user: 'M. Boubacar' },
  { id: 4, action: 'Classe créée', detail: '6ème A - 2025-2026', time: 'Il y a 2h', user: 'Admin' }
])

// Classes avec meilleures moyennes
const topClasses = ref([
  { name: 'Terminale D', average: 14.2, students: 45 },
  { name: 'Première C', average: 13.8, students: 38 },
  { name: 'Seconde A', average: 13.5, students: 52 },
  { name: '3ème B', average: 12.9, students: 48 }
])
</script>

<template>
  <div class="space-y-6">
    <!-- Message de bienvenue -->
    <div class="bg-gradient-to-r from-niger-orange to-orange-500 rounded-xl p-6 text-white">
      <h2 class="text-2xl font-bold">Bienvenue, {{ authStore.user?.firstName }} 👋</h2>
      <p class="mt-1 text-orange-100">{{ authStore.school?.name }} - Année scolaire 2025-2026</p>
    </div>
    
    <!-- Statistiques -->
    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <div 
        v-for="stat in stats" 
        :key="stat.title"
        class="bg-white rounded-xl p-6 shadow-sm border border-gray-100 hover:shadow-md transition-shadow"
      >
        <div class="flex items-center justify-between">
          <div>
            <p class="text-sm text-gray-500">{{ stat.title }}</p>
            <p class="text-2xl font-bold text-gray-900 mt-1">{{ stat.value }}</p>
            <p class="text-sm mt-1" :class="stat.changeType === 'increase' ? 'text-green-600' : 'text-red-600'">
              {{ stat.change }} vs trimestre précédent
            </p>
          </div>
          <div :class="[stat.color, 'w-12 h-12 rounded-lg flex items-center justify-center']">
            <svg v-if="stat.icon === 'users'" class="w-6 h-6 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
            <svg v-else-if="stat.icon === 'academic-cap'" class="w-6 h-6 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 14l9-5-9-5-9 5 9 5zm0 0l6.16-3.422a12.083 12.083 0 01.665 6.479A11.952 11.952 0 0012 20.055a11.952 11.952 0 00-6.824-2.998 12.078 12.078 0 01.665-6.479L12 14zm-4 6v-7.5l4-2.222" />
            </svg>
            <svg v-else-if="stat.icon === 'chart-bar'" class="w-6 h-6 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
            </svg>
            <svg v-else-if="stat.icon === 'badge-check'" class="w-6 h-6 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4M7.835 4.697a3.42 3.42 0 001.946-.806 3.42 3.42 0 014.438 0 3.42 3.42 0 001.946.806 3.42 3.42 0 013.138 3.138 3.42 3.42 0 00.806 1.946 3.42 3.42 0 010 4.438 3.42 3.42 0 00-.806 1.946 3.42 3.42 0 01-3.138 3.138 3.42 3.42 0 00-1.946.806 3.42 3.42 0 01-4.438 0 3.42 3.42 0 00-1.946-.806 3.42 3.42 0 01-3.138-3.138 3.42 3.42 0 00-.806-1.946 3.42 3.42 0 010-4.438 3.42 3.42 0 00.806-1.946 3.42 3.42 0 013.138-3.138z" />
            </svg>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Grille principale -->
    <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <!-- Activités récentes -->
      <div class="lg:col-span-2 bg-white rounded-xl shadow-sm border border-gray-100">
        <div class="px-6 py-4 border-b border-gray-100">
          <h3 class="text-lg font-semibold text-gray-900">Activités Récentes</h3>
        </div>
        <div class="divide-y divide-gray-100">
          <div 
            v-for="activity in recentActivities" 
            :key="activity.id"
            class="px-6 py-4 hover:bg-gray-50 transition-colors"
          >
            <div class="flex items-center justify-between">
              <div>
                <p class="font-medium text-gray-900">{{ activity.action }}</p>
                <p class="text-sm text-gray-500">{{ activity.detail }}</p>
              </div>
              <div class="text-right">
                <p class="text-sm text-gray-400">{{ activity.time }}</p>
                <p class="text-xs text-gray-500">par {{ activity.user }}</p>
              </div>
            </div>
          </div>
        </div>
        <div class="px-6 py-3 bg-gray-50 rounded-b-xl">
          <button class="text-sm text-niger-orange hover:underline">Voir tout l'historique →</button>
        </div>
      </div>
      
      <!-- Meilleures classes -->
      <div class="bg-white rounded-xl shadow-sm border border-gray-100">
        <div class="px-6 py-4 border-b border-gray-100">
          <h3 class="text-lg font-semibold text-gray-900">Top Classes</h3>
          <p class="text-sm text-gray-500">Par moyenne générale</p>
        </div>
        <div class="p-6 space-y-4">
          <div 
            v-for="(classe, index) in topClasses" 
            :key="classe.name"
            class="flex items-center"
          >
            <div 
              class="w-8 h-8 rounded-full flex items-center justify-center font-bold text-sm"
              :class="index === 0 ? 'bg-yellow-100 text-yellow-700' : index === 1 ? 'bg-gray-100 text-gray-600' : index === 2 ? 'bg-orange-100 text-orange-700' : 'bg-blue-50 text-blue-600'"
            >
              {{ index + 1 }}
            </div>
            <div class="ml-3 flex-1">
              <p class="font-medium text-gray-900">{{ classe.name }}</p>
              <p class="text-xs text-gray-500">{{ classe.students }} élèves</p>
            </div>
            <div class="text-right">
              <p class="font-bold text-niger-green">{{ classe.average }}/20</p>
            </div>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Actions rapides -->
    <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
      <h3 class="text-lg font-semibold text-gray-900 mb-4">Actions Rapides</h3>
      <div class="grid grid-cols-2 md:grid-cols-4 gap-4">
        <button class="flex flex-col items-center p-4 rounded-lg border-2 border-dashed border-gray-200 hover:border-niger-orange hover:bg-orange-50 transition-all group">
          <svg class="w-8 h-8 text-gray-400 group-hover:text-niger-orange" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" />
          </svg>
          <span class="mt-2 text-sm font-medium text-gray-600 group-hover:text-niger-orange">Nouvel Élève</span>
        </button>
        
        <button class="flex flex-col items-center p-4 rounded-lg border-2 border-dashed border-gray-200 hover:border-niger-orange hover:bg-orange-50 transition-all group">
          <svg class="w-8 h-8 text-gray-400 group-hover:text-niger-orange" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-3 7h3m-3 4h3m-6-4h.01M9 16h.01" />
          </svg>
          <span class="mt-2 text-sm font-medium text-gray-600 group-hover:text-niger-orange">Saisir Notes</span>
        </button>
        
        <button class="flex flex-col items-center p-4 rounded-lg border-2 border-dashed border-gray-200 hover:border-niger-orange hover:bg-orange-50 transition-all group">
          <svg class="w-8 h-8 text-gray-400 group-hover:text-niger-orange" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z" />
          </svg>
          <span class="mt-2 text-sm font-medium text-gray-600 group-hover:text-niger-orange">Imprimer Bulletins</span>
        </button>
        
        <button class="flex flex-col items-center p-4 rounded-lg border-2 border-dashed border-gray-200 hover:border-niger-orange hover:bg-orange-50 transition-all group">
          <svg class="w-8 h-8 text-gray-400 group-hover:text-niger-orange" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 17v-2m3 2v-4m3 4v-6m2 10H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
          <span class="mt-2 text-sm font-medium text-gray-600 group-hover:text-niger-orange">Statistiques</span>
        </button>
      </div>
    </div>
  </div>
</template>
