<script setup>
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const authStore = useAuthStore()

// Définition des 2 modules principaux de l'application Takara
const modules = [
  {
    id: 'planning',
    name: 'Planification Année Scolaire',
    description: 'Gestion des années scolaires, classes, élèves, notes et bulletins',
    icon: 'calendar',
    route: '/school-years',
    color: 'from-niger-orange to-orange-600',
    bgColor: 'bg-gradient-to-br from-niger-orange to-orange-500'
  },
  {
    id: 'settings',
    name: 'Paramétrage',
    description: 'Configuration de l\'établissement, matières, périodes et utilisateurs',
    icon: 'settings',
    route: '/settings',
    color: 'from-niger-green to-green-600',
    bgColor: 'bg-gradient-to-br from-niger-green to-green-600'
  }
]

const navigateToModule = (module) => {
  router.push(module.route)
}
</script>

<template>
  <div class="min-h-screen bg-gray-100">
    <!-- Header avec barre supérieure -->
    <header class="bg-steelblue-600 text-white shadow-lg">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between items-center h-14">
          <!-- Logo -->
          <div class="flex items-center space-x-3">
            <div class="w-8 h-8 bg-white/20 rounded flex items-center justify-center">
              <span class="text-white font-bold text-lg">T</span>
            </div>
            <span class="text-lg font-semibold">Takara</span>
          </div>
          
          <!-- Nom de l'établissement -->
          <div class="text-center">
            <span class="font-medium">{{ authStore.school?.name || 'Établissement' }}</span>
          </div>
          
          <!-- Menu utilisateur -->
          <div class="flex items-center space-x-3">
            <div class="relative group">
              <button class="flex items-center space-x-2 hover:bg-white/10 px-3 py-2 rounded transition-colors">
                <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                </svg>
                <span>{{ authStore.fullName }}</span>
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
                </svg>
              </button>
              
              <!-- Dropdown -->
              <div class="absolute right-0 mt-2 w-48 bg-white rounded-md shadow-lg py-1 hidden group-hover:block z-50">
                <a href="#" class="block px-4 py-2 text-sm text-gray-700 hover:bg-gray-100">Mon profil</a>
                <a href="#" class="block px-4 py-2 text-sm text-gray-700 hover:bg-gray-100">Préférences</a>
                <hr class="my-1">
                <button @click="authStore.logout(); router.push('/login')" class="w-full text-left px-4 py-2 text-sm text-red-600 hover:bg-gray-100">
                  Déconnexion
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </header>
    
    <!-- Contenu principal -->
    <main class="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-16">
      <!-- Titre -->
      <div class="text-center mb-12">
        <h1 class="text-3xl font-bold text-gray-800 mb-2">Bienvenue sur Takara</h1>
        <p class="text-gray-500">Sélectionnez un module pour commencer</p>
      </div>
      
      <!-- Grille des 2 modules principaux -->
      <div class="grid grid-cols-1 md:grid-cols-2 gap-8">
        <div 
          v-for="module in modules" 
          :key="module.id"
          @click="navigateToModule(module)"
          class="relative overflow-hidden rounded-2xl shadow-lg hover:shadow-2xl transition-all duration-300 cursor-pointer hover:-translate-y-2 transform group"
        >
          <!-- Carte du module -->
          <div :class="[module.bgColor, 'text-white p-8 h-64 flex flex-col justify-between']">
            <!-- Icône principale -->
            <div class="w-20 h-20 bg-white/20 rounded-2xl flex items-center justify-center group-hover:scale-110 transition-transform">
              <!-- Icône Calendrier/Planning -->
              <svg v-if="module.icon === 'calendar'" class="w-12 h-12" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
              <!-- Icône Paramètres -->
              <svg v-else-if="module.icon === 'settings'" class="w-12 h-12" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z" />
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
              </svg>
            </div>
            
            <!-- Texte -->
            <div>
              <h2 class="text-2xl font-bold mb-2">{{ module.name }}</h2>
              <p class="text-white/80 text-sm">{{ module.description }}</p>
            </div>
            
            <!-- Flèche indicatrice -->
            <div class="absolute bottom-6 right-6">
              <div class="w-12 h-12 bg-white/20 rounded-full flex items-center justify-center group-hover:bg-white/30 transition-colors">
                <svg class="w-6 h-6 group-hover:translate-x-1 transition-transform" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                </svg>
              </div>
            </div>
          </div>
        </div>
      </div>
    </main>
    
    <!-- Footer -->
    <footer class="fixed bottom-0 left-0 right-0 bg-gray-200 py-3">
      <div class="text-center text-sm text-steelblue-500">
        © 2026 Takara Solutions - Système de Gestion Scolaire
      </div>
    </footer>
  </div>
</template>

<style scoped>
.bg-steelblue-600 {
  background-color: #4682B4;
}
.text-steelblue-500 {
  color: #5B93C5;
}
</style>
