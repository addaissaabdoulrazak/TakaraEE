<script setup>
import { ref } from 'vue'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()

const tabs = ref([
  { id: 'general', name: 'Général', icon: 'cog' },
  { id: 'school', name: 'Établissement', icon: 'building' },
  { id: 'users', name: 'Utilisateurs', icon: 'users' },
  { id: 'security', name: 'Sécurité', icon: 'shield' }
])

const activeTab = ref('general')

const schoolInfo = ref({
  name: 'Lycée Kassaï de Niamey',
  code: 'LKN',
  address: 'Avenue de l\'Afrique, Niamey',
  phone: '+227 20 73 XX XX',
  email: 'contact@lycee-kassai.ne',
  region: 'Niamey'
})
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div>
      <h1 class="text-2xl font-bold text-gray-900">Paramètres</h1>
      <p class="text-gray-500">Configuration de l'application</p>
    </div>
    
    <!-- Tabs -->
    <div class="bg-white rounded-xl shadow-sm">
      <div class="border-b border-gray-200">
        <nav class="flex space-x-8 px-6" aria-label="Tabs">
          <button
            v-for="tab in tabs"
            :key="tab.id"
            @click="activeTab = tab.id"
            :class="[
              'py-4 px-1 border-b-2 font-medium text-sm transition-colors',
              activeTab === tab.id
                ? 'border-niger-orange text-niger-orange'
                : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
            ]"
          >
            {{ tab.name }}
          </button>
        </nav>
      </div>
      
      <div class="p-6">
        <!-- Tab Général -->
        <div v-if="activeTab === 'general'" class="space-y-6">
          <h3 class="text-lg font-semibold">Paramètres Généraux</h3>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Année scolaire active</label>
              <select class="input">
                <option>2025-2026</option>
                <option>2024-2025</option>
              </select>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Type de période</label>
              <select class="input">
                <option>Trimestriel</option>
                <option>Semestriel</option>
              </select>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Langue</label>
              <select class="input">
                <option>Français</option>
              </select>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Fuseau horaire</label>
              <select class="input">
                <option>Africa/Niamey (UTC+1)</option>
              </select>
            </div>
          </div>
        </div>
        
        <!-- Tab Établissement -->
        <div v-if="activeTab === 'school'" class="space-y-6">
          <h3 class="text-lg font-semibold">Informations de l'Établissement</h3>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Nom de l'établissement</label>
              <input v-model="schoolInfo.name" type="text" class="input" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Code</label>
              <input v-model="schoolInfo.code" type="text" class="input" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Adresse</label>
              <input v-model="schoolInfo.address" type="text" class="input" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Région</label>
              <select v-model="schoolInfo.region" class="input">
                <option>Niamey</option>
                <option>Dosso</option>
                <option>Maradi</option>
                <option>Tahoua</option>
                <option>Zinder</option>
                <option>Agadez</option>
                <option>Diffa</option>
                <option>Tillabéri</option>
              </select>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Téléphone</label>
              <input v-model="schoolInfo.phone" type="tel" class="input" />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Email</label>
              <input v-model="schoolInfo.email" type="email" class="input" />
            </div>
          </div>
          
          <button class="btn-primary">Enregistrer les modifications</button>
        </div>
        
        <!-- Tab Utilisateurs -->
        <div v-if="activeTab === 'users'" class="space-y-6">
          <div class="flex items-center justify-between">
            <h3 class="text-lg font-semibold">Gestion des Utilisateurs</h3>
            <button class="btn-primary text-sm">+ Nouvel utilisateur</button>
          </div>
          
          <div class="bg-gray-50 rounded-lg p-8 text-center">
            <svg class="w-12 h-12 text-gray-400 mx-auto mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
            <p class="text-gray-500">Module de gestion des utilisateurs à venir...</p>
          </div>
        </div>
        
        <!-- Tab Sécurité -->
        <div v-if="activeTab === 'security'" class="space-y-6">
          <h3 class="text-lg font-semibold">Paramètres de Sécurité</h3>
          
          <div class="space-y-4">
            <div class="flex items-center justify-between p-4 bg-gray-50 rounded-lg">
              <div>
                <p class="font-medium">Changer le mot de passe</p>
                <p class="text-sm text-gray-500">Dernière modification: il y a 30 jours</p>
              </div>
              <button class="btn-outline text-sm">Modifier</button>
            </div>
            
            <div class="flex items-center justify-between p-4 bg-gray-50 rounded-lg">
              <div>
                <p class="font-medium">Authentification à deux facteurs</p>
                <p class="text-sm text-gray-500">Sécurisez votre compte avec 2FA</p>
              </div>
              <button class="btn-outline text-sm">Activer</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
