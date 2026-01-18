import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useAuthStore = defineStore('auth', () => {
  // State
  const user = ref(JSON.parse(localStorage.getItem('user') || 'null'))
  const token = ref(localStorage.getItem('token') || null)
  const school = ref(JSON.parse(localStorage.getItem('school') || 'null'))
  const currentSchoolYear = ref(JSON.parse(localStorage.getItem('currentSchoolYear') || 'null'))
  
  // Getters
  const isAuthenticated = computed(() => !!token.value)
  const fullName = computed(() => user.value ? `${user.value.firstName} ${user.value.lastName}` : '')
  const initials = computed(() => {
    if (!user.value) return ''
    return `${user.value.firstName?.charAt(0) || ''}${user.value.lastName?.charAt(0) || ''}`.toUpperCase()
  })
  const schoolYearName = computed(() => currentSchoolYear.value?.name || '')
  
  // Actions
  async function login(email, password) {
    // TODO: Appeler l'API réelle
    // Pour le moment, simulation de connexion
    
    // Simulation d'un délai réseau
    await new Promise(resolve => setTimeout(resolve, 1000))
    
    // Vérification fictive (à remplacer par l'appel API)
    if (email && password) {
      const mockUser = {
        id: 1,
        email: email,
        firstName: 'Amadou',
        lastName: 'Diallo',
        role: 'admin'
      }
      
      const mockSchool = {
        id: 1,
        name: 'Lycée Kassaï de Niamey',
        code: 'LKN'
      }
      
      const mockToken = 'mock-jwt-token-' + Date.now()
      
      // Sauvegarder dans le state
      user.value = mockUser
      token.value = mockToken
      school.value = mockSchool
      
      // Persister dans localStorage
      localStorage.setItem('user', JSON.stringify(mockUser))
      localStorage.setItem('token', mockToken)
      localStorage.setItem('school', JSON.stringify(mockSchool))
      
      return { success: true }
    }
    
    throw new Error('Email ou mot de passe incorrect')
  }
  
  function setCurrentSchoolYear(year) {
    currentSchoolYear.value = year
    localStorage.setItem('currentSchoolYear', JSON.stringify(year))
  }
  
  function logout() {
    user.value = null
    token.value = null
    school.value = null
    currentSchoolYear.value = null
    
    localStorage.removeItem('user')
    localStorage.removeItem('token')
    localStorage.removeItem('school')
    localStorage.removeItem('currentSchoolYear')
  }
  
  return {
    // State
    user,
    token,
    school,
    currentSchoolYear,
    // Getters
    isAuthenticated,
    fullName,
    initials,
    schoolYearName,
    // Actions
    login,
    setCurrentSchoolYear,
    logout
  }
})
