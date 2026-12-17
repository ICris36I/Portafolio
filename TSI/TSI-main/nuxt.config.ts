// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
   app: {
    head: {
      htmlAttrs: {
        lang: 'es'
      }
    }
  },
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },
  modules: ['@nuxt/ui','nuxt-auth-utils'],
  css: ['~/assets/css/main.css'],
})
