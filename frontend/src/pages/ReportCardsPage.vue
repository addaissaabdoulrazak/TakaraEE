<script setup>
import { ref } from 'vue'

const selectedClass = ref('Terminale D')
const selectedPeriod = ref('1er Trimestre')
const showBulletinPreview = ref(false)
const selectedStudent = ref(null)

const classes = ['6ème A', '5ème A', '4ème A', '3ème A', 'Seconde C', 'Première D', 'Terminale D']
const periods = ['1er Trimestre', '2ème Trimestre', '3ème Trimestre']

const students = ref([
  { id: 1, matricule: '2024-LKN-007', lastName: 'ISSAKA', firstName: 'Amadou', average: 15.87, rank: 1, status: 'generated' },
  { id: 2, matricule: '2024-LKN-004', lastName: 'DIALLO', firstName: 'Fatima', average: 15.23, rank: 2, status: 'generated' },
  { id: 3, matricule: '2024-LKN-001', lastName: 'ADAMOU', firstName: 'Ibrahim', average: 14.52, rank: 3, status: 'generated' },
  { id: 4, matricule: '2024-LKN-010', lastName: 'MOUSSA', firstName: 'Halima', average: 13.45, rank: 4, status: 'pending' },
  { id: 5, matricule: '2024-LKN-012', lastName: 'SANI', firstName: 'Oumarou', average: 12.89, rank: 5, status: 'pending' }
])

// Données complètes du bulletin
const bulletinData = ref({
  school: { name: 'Lycée Kassaï de Niamey', address: 'Avenue de la République, Niamey', phone: '20 73 45 67' },
  student: { matricule: '2024-LKN-007', lastName: 'ISSAKA', firstName: 'Amadou', dateOfBirth: '18/12/2008', placeOfBirth: 'Niamey', gender: 'M', className: 'Terminale D', effectif: 45 },
  period: { name: '1er Trimestre', year: '2025-2026' },
  subjects: [
    { name: 'Mathématiques', coef: 5, interro: 14, devoir: 15, compo: 16, moyenne: 15.40, moyenneClasse: 12.50, rang: 2, appreciation: 'Excellent travail' },
    { name: 'Physique-Chimie', coef: 5, interro: 15, devoir: 14, compo: 15, moyenne: 14.70, moyenneClasse: 11.80, rang: 3, appreciation: 'Très bien' },
    { name: 'SVT', coef: 5, interro: 16, devoir: 17, compo: 18, moyenne: 17.40, moyenneClasse: 13.20, rang: 1, appreciation: 'Excellent' },
    { name: 'Français', coef: 2, interro: 12, devoir: 13, compo: 14, moyenne: 13.40, moyenneClasse: 12.10, rang: 5, appreciation: 'Bon travail' },
    { name: 'Anglais', coef: 2, interro: 14, devoir: 15, compo: 16, moyenne: 15.40, moyenneClasse: 13.50, rang: 2, appreciation: 'Very good' },
    { name: 'Philosophie', coef: 2, interro: 13, devoir: 14, compo: 15, moyenne: 14.40, moyenneClasse: 11.90, rang: 4, appreciation: 'Réflexion pertinente' },
    { name: 'Histoire-Géo', coef: 2, interro: 15, devoir: 14, compo: 16, moyenne: 15.20, moyenneClasse: 12.80, rang: 3, appreciation: 'Très satisfaisant' },
    { name: 'EPS', coef: 1, interro: null, devoir: null, compo: 17, moyenne: 17.00, moyenneClasse: 14.50, rang: 2, appreciation: 'Très sportif' }
  ],
  summary: { totalCoef: 24, totalPoints: 379.20, generalAverage: 15.80, classAverage: 12.45, rank: 1, totalStudents: 45, absences: 2, delays: 1, conduct: 'Excellent', principalComment: 'Élève sérieux et travailleur. Félicitations du conseil de classe. Continuez ainsi pour le BAC !', decision: 'Admis(e) - Tableau d\'Honneur' }
})

const openBulletin = (student) => {
  selectedStudent.value = student
  showBulletinPreview.value = true
}

const getAverageColor = (avg) => {
  if (avg >= 14) return 'text-green-600'
  if (avg >= 10) return 'text-yellow-600'
  return 'text-red-600'
}

const getProgressWidth = (value) => `${(value / 20) * 100}%`
const getProgressColor = (value) => value >= 16 ? 'bg-green-500' : value >= 14 ? 'bg-blue-500' : value >= 10 ? 'bg-yellow-500' : 'bg-red-500'
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Bulletins de Notes</h1>
        <p class="text-gray-500">Génération et impression des bulletins scolaires</p>
      </div>
      <button class="btn-primary">
        <svg class="w-5 h-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z" />
        </svg>
        Imprimer Tout
      </button>
    </div>
    
    <!-- Filtres -->
    <div class="bg-white rounded-xl p-6 shadow-sm">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Classe</label>
          <select v-model="selectedClass" class="w-full border border-gray-300 rounded-lg px-3 py-2">
            <option v-for="c in classes" :key="c" :value="c">{{ c }}</option>
          </select>
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Période</label>
          <select v-model="selectedPeriod" class="w-full border border-gray-300 rounded-lg px-3 py-2">
            <option v-for="p in periods" :key="p" :value="p">{{ p }}</option>
          </select>
        </div>
        <div class="flex items-end">
          <button class="w-full px-4 py-2 bg-gray-100 text-gray-700 rounded-lg hover:bg-gray-200">Générer les bulletins</button>
        </div>
      </div>
    </div>
    
    <!-- Liste des bulletins -->
    <div class="bg-white rounded-xl shadow-sm overflow-hidden">
      <div class="px-6 py-4 border-b">
        <h2 class="font-semibold">{{ selectedClass }} - {{ selectedPeriod }}</h2>
      </div>
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Rang</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Matricule</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Élève</th>
            <th class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase">Moyenne</th>
            <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Progression</th>
            <th class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase">Statut</th>
            <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase">Actions</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-200">
          <tr v-for="student in students" :key="student.id" class="hover:bg-gray-50">
            <td class="px-6 py-4">
              <span :class="['w-8 h-8 rounded-full flex items-center justify-center font-bold text-sm', student.rank === 1 ? 'bg-yellow-100 text-yellow-700' : student.rank === 2 ? 'bg-gray-200 text-gray-700' : student.rank === 3 ? 'bg-orange-100 text-orange-700' : 'bg-gray-100 text-gray-600']">{{ student.rank }}</span>
            </td>
            <td class="px-6 py-4 font-mono text-sm text-gray-600">{{ student.matricule }}</td>
            <td class="px-6 py-4 font-medium">{{ student.lastName }} {{ student.firstName }}</td>
            <td class="px-6 py-4 text-center">
              <span :class="['font-bold text-lg', getAverageColor(student.average)]">{{ student.average.toFixed(2) }}/20</span>
            </td>
            <td class="px-6 py-4 w-40">
              <div class="w-full bg-gray-200 rounded-full h-2.5">
                <div :class="['h-2.5 rounded-full', getProgressColor(student.average)]" :style="{ width: getProgressWidth(student.average) }"></div>
              </div>
            </td>
            <td class="px-6 py-4 text-center">
              <span v-if="student.status === 'generated'" class="px-2 py-1 bg-green-100 text-green-700 rounded-full text-xs">✓ Généré</span>
              <span v-else class="px-2 py-1 bg-yellow-100 text-yellow-700 rounded-full text-xs">En attente</span>
            </td>
            <td class="px-6 py-4 text-right">
              <button @click="openBulletin(student)" class="text-blue-600 hover:text-blue-800 mr-3">Voir bulletin</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    
    <!-- Modal Aperçu Bulletin -->
    <div v-if="showBulletinPreview" class="fixed inset-0 bg-black/50 flex items-start justify-center z-50 overflow-y-auto py-8">
      <div class="bg-white shadow-2xl max-w-4xl w-full mx-4" id="bulletin">
        <div class="flex justify-between items-center p-4 border-b print:hidden">
          <h2 class="text-lg font-semibold">Aperçu du Bulletin</h2>
          <div class="flex space-x-2">
            <button @click="window.print()" class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700">Imprimer</button>
            <button @click="showBulletinPreview = false" class="text-gray-500 hover:text-gray-700">
              <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
            </button>
          </div>
        </div>
        
        <div class="p-8">
          <!-- En-tête Bulletin -->
          <div class="flex justify-between items-start border-b-2 border-gray-300 pb-4 mb-6">
            <div class="text-center flex-1">
              <p class="text-sm text-gray-600">RÉPUBLIQUE DU NIGER</p>
              <p class="text-xs text-gray-500">Ministère de l'Éducation Nationale</p>
              <h1 class="text-xl font-bold text-blue-800 mt-2">{{ bulletinData.school.name }}</h1>
              <p class="text-sm text-gray-600">{{ bulletinData.school.address }}</p>
            </div>
            <div class="text-center flex-1">
              <div class="inline-block border-2 border-blue-800 rounded-lg px-4 py-2">
                <h2 class="text-lg font-bold text-blue-800">BULLETIN DE NOTES</h2>
                <p class="text-sm">{{ bulletinData.period.name }}</p>
                <p class="text-sm font-medium">Année {{ bulletinData.period.year }}</p>
              </div>
            </div>
          </div>
          
          <!-- Infos élève -->
          <div class="grid grid-cols-2 gap-4 mb-6 text-sm">
            <div class="space-y-1">
              <p><span class="font-medium">Matricule:</span> {{ bulletinData.student.matricule }}</p>
              <p><span class="font-medium">Nom et Prénom:</span> {{ bulletinData.student.lastName }} {{ bulletinData.student.firstName }}</p>
              <p><span class="font-medium">Né(e) le:</span> {{ bulletinData.student.dateOfBirth }} à {{ bulletinData.student.placeOfBirth }}</p>
            </div>
            <div class="space-y-1 text-right">
              <p><span class="font-medium">Classe:</span> {{ bulletinData.student.className }}</p>
              <p><span class="font-medium">Effectif:</span> {{ bulletinData.student.effectif }} élèves</p>
            </div>
          </div>
          
          <!-- Tableau des notes -->
          <table class="w-full border-collapse border border-gray-400 text-sm mb-6">
            <thead>
              <tr class="bg-blue-800 text-white">
                <th class="border border-gray-400 px-2 py-2 text-left">MATIÈRES</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-12">Coef</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-14">Inter.</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-14">Devoir</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-14">Compo</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-16">Moy.</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-16">Moy.Cl</th>
                <th class="border border-gray-400 px-2 py-2 text-center w-12">Rang</th>
                <th class="border border-gray-400 px-2 py-2 text-left">Appréciation</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(s, i) in bulletinData.subjects" :key="i" :class="i % 2 === 0 ? 'bg-gray-50' : 'bg-white'">
                <td class="border border-gray-400 px-2 py-1.5 font-medium">{{ s.name }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center">{{ s.coef }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center">{{ s.interro ?? '-' }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center">{{ s.devoir ?? '-' }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center">{{ s.compo }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center font-bold" :class="s.moyenne >= 10 ? 'text-green-700' : 'text-red-600'">{{ s.moyenne.toFixed(2) }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center text-gray-600">{{ s.moyenneClasse.toFixed(2) }}</td>
                <td class="border border-gray-400 px-2 py-1.5 text-center">{{ s.rang }}e</td>
                <td class="border border-gray-400 px-2 py-1.5 text-xs italic">{{ s.appreciation }}</td>
              </tr>
            </tbody>
          </table>
          
          <!-- Résumé -->
          <div class="grid grid-cols-2 gap-6 mb-6">
            <div class="border border-gray-400 rounded-lg overflow-hidden">
              <div class="bg-blue-800 text-white px-4 py-2 font-medium">RÉSULTATS</div>
              <div class="p-4 space-y-2 text-sm">
                <div class="flex justify-between"><span>Total coefficients:</span><span class="font-bold">{{ bulletinData.summary.totalCoef }}</span></div>
                <div class="flex justify-between text-lg"><span class="font-medium">Moyenne Générale:</span><span class="font-bold text-blue-800">{{ bulletinData.summary.generalAverage.toFixed(2) }}/20</span></div>
                <div class="flex justify-between"><span>Rang:</span><span class="font-bold text-green-700">{{ bulletinData.summary.rank }}er / {{ bulletinData.summary.totalStudents }}</span></div>
              </div>
            </div>
            <div class="border border-gray-400 rounded-lg overflow-hidden">
              <div class="bg-blue-800 text-white px-4 py-2 font-medium">ASSIDUITÉ</div>
              <div class="p-4 space-y-2 text-sm">
                <div class="flex justify-between"><span>Absences:</span><span>{{ bulletinData.summary.absences }}h</span></div>
                <div class="flex justify-between"><span>Retards:</span><span>{{ bulletinData.summary.delays }}</span></div>
                <div class="flex justify-between"><span>Conduite:</span><span class="font-medium text-green-700">{{ bulletinData.summary.conduct }}</span></div>
              </div>
            </div>
          </div>
          
          <!-- Appréciation -->
          <div class="border border-gray-400 rounded-lg overflow-hidden mb-6">
            <div class="bg-blue-800 text-white px-4 py-2 font-medium">APPRÉCIATION DU CONSEIL DE CLASSE</div>
            <div class="p-4"><p class="italic">{{ bulletinData.summary.principalComment }}</p></div>
          </div>
          
          <!-- Décision -->
          <div class="text-center mb-6">
            <span class="inline-block px-6 py-2 bg-green-100 text-green-800 rounded-lg font-bold text-lg">{{ bulletinData.summary.decision }}</span>
          </div>
          
          <!-- Signatures -->
          <div class="grid grid-cols-3 gap-4 text-center text-sm mt-8">
            <div><p class="font-medium mb-8">Le Professeur Principal</p><div class="border-t border-gray-400 pt-2">Signature</div></div>
            <div><p class="font-medium mb-8">Le Parent</p><div class="border-t border-gray-400 pt-2">Signature</div></div>
            <div><p class="font-medium mb-8">Le Proviseur</p><div class="border-t border-gray-400 pt-2">Cachet et Signature</div></div>
          </div>
          
          <div class="mt-8 text-center text-xs text-gray-500 border-t pt-4">
            <p>Bulletin généré par Takara - Système de Gestion Scolaire</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
