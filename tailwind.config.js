/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./Views/**/*.cshtml",
    "./wwwroot/**/*.js"
  ],
  theme: {
    extend: {
      colors: {
        primary: '#1A1A1A',
        secondary: '#C9A227',
        background: '#F5F5F5',
        highlight: '#EAEAEA',
      },
      fontFamily: {
        'artistic': ['Playfair Display', 'serif'],
        'premium': ['Montserrat', 'sans-serif'],
      },
    },
  },
  plugins: [],
}
