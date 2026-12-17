<script setup lang="ts">
definePageMeta({
  middleware: 'auth'
})


const opciones = [
  { titulo: 'Productos', ruta: '/administrador' },
  { titulo: 'Ventas', ruta: '/ventas' },
  { titulo: 'Clientes Fiados', ruta: '/clientes' },  
  { titulo: 'Usuarios Administradores', ruta: '/usuarios'}
]

const { user, clear } = useUserSession()
async function cerrarSesion() {
    await $fetch('/api/auth/logout', { method: 'POST' })
    await clear()
    await navigateTo('/login')
}
</script>
<template>

 <nav class="bg-red-600 sticky top-0 z-50">
            <div class="max-w-7xl mx-auto px-6 py-4 flex justify-between items-center">
                <!-- Texto de -> titulo y "panel admin" -->
                <span class="text-xl font-bold">Ají <span class="text-emerald-400">con</span> Botas
                </span>
                <!-- nombre del usuario que inició sesión y boton para cerrar sesión -->
                <div class="flex items-center gap-6">
                    <span class="text-xs font-normal text-gray-300 ml-2">Panel de Administración</span>
                    <!-- <span class="text-sm text-gray-300">
                         {{ user?.nombre }} {{ user?.apellido }}
                        Nombre Apellido
                    </span> -->
                    <UButton @click="cerrarSesion" label="Cerrar sesión" href="/" class="text-white bg-[#00A640]" />
                    <UButton @click="" label="Volver" href="/" class="text-white bg-[#00A640]"/>
                </div>
            </div>
        </nav>
  <div class="min-h-screen bg-linear-to-r from-green-600 to-emerald-600 flex items-center justify-center px-6">

    <div class="w-full max-w-sm bg-white rounded-2xl shadow-xl border-t-4 border-emerald-500 p-8">

      <h1 class="text-2xl font-black text-gray-900 text-center mb-6">
        Panel de Administración
      </h1>

      <div class="flex flex-col gap-3">
        <NuxtLink
          v-for="opcion in opciones"
          :key="opcion.ruta"
          :to="opcion.ruta"
          class="bg-emerald-600 hover:bg-emerald-500 text-white text-center px-4 py-3 rounded-lg font-semibold transition-colors"
        >
          {{ opcion.titulo }}
        </NuxtLink>
      </div>

    </div>

  </div>

  
  



</template>