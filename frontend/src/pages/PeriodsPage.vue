<script setup>
import { ref } from 'vue'

const periods = ref([
  { id: 1, name: '1er Trimestre', type: 'Trimester', startDate: '2025-10-01', endDate: '2025-12-20', isCurrent: false, academicYear: '2025-2026' },
  { id: 2, name: '2ème Trimestre', type: 'Trimester', startDate: '2026-01-06', endDate: '2026-03-27', isCurrent: true, academicYear: '2025-2026' },
  { id: 3, name: '3ème Trimestre', type: 'Trimester', startDate: '2026-04-06', endDate: '2026-06-30', isCurrent: false, academicYear: '2025-2026' }
])

const formatDate = (date) => new Date(date).toLocaleDateString('fr-NE', { day: '2-digit', month: 'short', year: 'numeric' })
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Gestion des Périodes</h1>
        <p class="text-gray-500">Configuration des trimestres et semestres</p>
      </div>
      <button class="btn-primary">
        <svg class="w-5 h-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        Nouvelle Période
      </button>
    </div>
    
    <!-- Timeline des périodes -->
    <div class="space-y-4">
      <div 
        v-for="period in periods" 
        :key="period.id"
        :class="[
          'bg-white rounded-xl p-6 shadow-sm border-l-4 transition-all',
          period.isCurrent ? 'border-niger-orange bg-orange-50/30' : 'border-gray-200'
        ]"
      >
        <div class="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div class="flex items-center space-x-4">
            <div :class="[
              'w-12 h-12 rounded-full flex items-center justify-center',
              period.isCurrent ? 'bg-niger-orange text-white' : 'bg-gray-100 text-gray-600'
            ]">
              <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
            </div>
            <div>
              <h3 class="text-lg font-bold text-gray-900 flex items-center">
                {{ period.name }}
                <span v-if="period.isCurrent" class="ml-2 px-2 py-0.5 bg-niger-orange text-white text-xs rounded-full">
                  En cours
                </span>
              </h3>
              <p class="text-sm text-gray-500">{{ period.academicYear }}</p>
            </div>
          </div>
          
          <div class="flex items-center space-x-6">
            <div class="text-sm">
              <span class="text-gray-500">Début:</span>
              <span class="ml-1 font-medium">{{ formatDate(period.startDate) }}</span>
            </div>
            <div class="text-sm">
              <span class="text-gray-500">Fin:</span>
              <span class="ml-1 font-medium">{{ formatDate(period.endDate) }}</span>
            </div>
            <button class="text-niger-orange hover:text-orange-700">Modifier</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
