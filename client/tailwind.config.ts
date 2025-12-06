import type { Config } from 'tailwindcss';

const config = {
  content: ['./src/**/*.{html,ts}'],
  theme: {
    extend: {
      colors: {
        'brand-navy': '#0F172A',
        'brand-yellow': '#FFD166',
        'brand-olive': '#3B4A27',
        'brand-accent': '#4ADE80',
        brand: {
          navy: '#0F172A',
          yellow: '#FFD166',
          olive: '#3B4A27',
          accent: '#4ADE80',
        },
      },
      fontFamily: {
        display: ['"Inter Tight"', 'Inter', 'system-ui', 'sans-serif'],
        body: ['"Inter"', 'system-ui', 'sans-serif'],
      },
      boxShadow: {
        card: '0 15px 35px -15px rgba(15, 23, 42, 0.35)',
      },
    },
  },
  plugins: [],
} satisfies Config;

export default config;
