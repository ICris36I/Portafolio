<script setup lang="ts">
const correo = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

// Composable de nuxt-auth-utils: entrega estado de sesión y método fetch()
const { fetch: fetchSession } = useUserSession()


async function handleLogin() {
  error.value = ''
  loading.value = true

  try {
    // 1. Enviar credenciales al endpoint de login
    await $fetch('/api/auth/login', {
      method: 'POST',
      body: {
        correo: correo.value,
        password: password.value
      }
    })

    // 2. Refrescar la sesión del lado del cliente
    await fetchSession()

    // 3. Redireccionar a la página de bienvenida
    await navigateTo('/PanelAdministrador')
  } catch (e) {
    error.value = 'Credenciales incorrectas'
  } finally {
    loading.value = false
  }
}
definePageMeta({
  middleware: 'guest'
  })
</script>

<template>
  <!-- NAVBAR -->
  <nav class="bg-red-600 sticky top-0 z-50">
    <div class="max-w-6xl mx-auto px-6 py-4 flex justify-between items-center">
      <div class="flex items-center gap-2">
        <span class="text-xl font-bold">Ají <span class="text-emerald-400">con</span> <span>Botas</span></span>
      </div>
      <div class="flex items-center gap-4">

        <a href="/"
          class="text-sm bg-emerald-600 hover:bg-emerald-500 px-4 py-2 rounded-lg font-medium transition-colors">

          ← Volver
        </a>

      </div>
    </div>
  </nav>
  <div
    class="min-h-screen text-white bg-linear-to-r from-green-600 to-emerald-600 transition-all duration-500 flex items-center justify-center px-6">

    <div class="w-full max-w-md">

      <!-- Encabezado -->
      <div class="text-center mb-8">

        <h1 class="text-3xl font-black text-white tracking-tight">
          Acceso Administrador
        </h1>
        <p class="text-emerald-100 text-sm mt-2">
          Ingresa tus credenciales para continuar
        </p>
      </div>

      <!-- Card del formulario -->
      <form @submit.prevent="handleLogin"
        class="bg-white rounded-2xl shadow-2xl p-8 flex flex-col gap-5 border-t-4 border-emerald-500">
        <div class="flex flex-col gap-1.5">
          <label class="text-sm font-semibold text-gray-700">Correo</label>
          <input v-model="correo" type="email" placeholder="tucorreo@ejemplo.com"
            class="border border-gray-300 rounded-lg px-4 py-2.5 text-gray-900 focus:outline-none focus:ring-2 focus:ring-emerald-500 focus:border-emerald-500 transition-all"
            required />
        </div>

        <div class="flex flex-col gap-1.5">
          <label class="text-sm font-semibold text-gray-700">Contraseña</label>
          <input v-model="password" type="password" placeholder="••••••••"
            class="border border-gray-300 rounded-lg px-4 py-2.5 text-gray-900 focus:outline-none focus:ring-2 focus:ring-emerald-500 focus:border-emerald-500 transition-all"
            required />
        </div>

        <!-- Mensaje de error -->
        <transition name="fade">
          <div v-if="error"
            class="flex items-center gap-2 bg-red-50 border border-red-200 text-red-600 text-sm rounded-lg px-4 py-2.5">

            {{ error }}
          </div>
        </transition>

        <button type="submit" :disabled="loading"
          class="bg-emerald-600 hover:bg-emerald-500 text-white px-4 py-3 rounded-lg font-semibold transition-all duration-300 disabled:opacity-50 disabled:cursor-not-allowed shadow-lg shadow-emerald-600/30 hover:shadow-emerald-500/40 mt-1">
          <span v-if="!loading">Iniciar sesión</span>
          <span v-else class="flex items-center justify-center gap-2">

            Ingresando...
          </span>
        </button>
      </form>

      <p class="text-center text-emerald-100 text-xs mt-6">
        Acceso restringido solo para administradores
      </p>

    </div>
  </div>
</template>
