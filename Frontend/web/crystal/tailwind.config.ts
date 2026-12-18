import type { Config } from 'tailwindcss'

export default <Config>{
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
