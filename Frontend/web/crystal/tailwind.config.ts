import type { Config } from 'tailwindcss'

export default <Config>{
  darkMode: 'class', // enable class based dark mode
  content: [
    './index.html',
    './src/**/*.{js,jsx,ts,tsx}',
  ],
  theme: {
    extend: {
      // you can add custom colors or gradients here if needed
    },
  },
  plugins: [],
}
