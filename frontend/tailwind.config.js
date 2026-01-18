/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{vue,js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        // Couleurs inspirées du drapeau du Niger
        'niger-orange': '#E05206',
        'niger-green': '#0DB02B',
        'niger-white': '#FFFFFF',
        // Palette principale de l'application
        'primary': {
          50: '#FEF3E2',
          100: '#FDE4C4',
          200: '#FAC589',
          300: '#F7A64E',
          400: '#F48713',
          500: '#E05206',
          600: '#B34105',
          700: '#863104',
          800: '#5A2103',
          900: '#2D1001',
        },
        'secondary': {
          50: '#E8FCE8',
          100: '#C4F7C4',
          200: '#89EF8F',
          300: '#4EE75A',
          400: '#1AD92B',
          500: '#0DB02B',
          600: '#0A8D22',
          700: '#086A1A',
          800: '#054711',
          900: '#032309',
        }
      },
      fontFamily: {
        'sans': ['Inter', 'system-ui', '-apple-system', 'sans-serif'],
      }
    },
  },
  plugins: [],
}
