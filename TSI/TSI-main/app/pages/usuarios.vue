<script setup lang="ts">
const { user, clear } = useUserSession()
const { data: usuarios, refresh: refreshUsuarios } = await useFetch('/api/usuarios')

const form = reactive({ nombre: '', correo: '', password: '' })
const editandoId = ref<number | null>(null)
const guardando = ref(false)
const error = ref('')


async function cerrarSesion() {
    await $fetch('/api/auth/logout', { method: 'POST' })
    await clear()
    await navigateTo('/login')
}

const inputUi = {
    base: 'bg-gray-100 text-gray-900 placeholder:text-gray-500 ring-gray-300 focus-visible:ring-[#00A640]',
}

function limpiarFormulario() {
    editandoId.value = null
    form.nombre = ''
    form.correo = ''
    form.password = ''
}

function editarUsuario(u: any) {
    error.value = ''
    editandoId.value = u.cod_usuario
    form.nombre = u.nombre
    form.correo = u.correo
    form.password = ''
}

async function guardarUsuario() {
    error.value = ''
    guardando.value = true
    try {
        if (editandoId.value) {
            await $fetch(`/api/usuarios/${editandoId.value}`, { method: 'PUT', body: form })
        } else {
            await $fetch('/api/usuarios', { method: 'POST', body: form })
        }
        limpiarFormulario()
        await refreshUsuarios()
    } catch (e: any) {
        error.value = e?.data?.statusMessage || 'No se pudo guardar el usuario'
    } finally {
        guardando.value = false
    }
}

async function eliminarUsuario(u: any) {
    if (!confirm(`¿Seguro que quieres eliminar a ${u.nombre}?`)) return
    error.value = ''
    try {
        await $fetch(`/api/usuarios/${u.cod_usuario}`, { method: 'DELETE' })
        await refreshUsuarios()
    } catch (e: any) {
        error.value = e?.data?.statusMessage || 'No se pudo eliminar el usuario'
    }
}
</script>

<template>
    <div class="bg-linear-to-r from-green-600 to-emerald-600 min-h-screen flex flex-col text-white">

        <nav class="bg-red-600 sticky top-0 z-50">
            <div class="max-w-7xl mx-auto px-6 py-4 flex justify-between items-center">
                <!-- Texto de -> titulo y "panel admin" -->
                <span class="text-xl font-bold">Ají <span class="text-emerald-400">con</span> Botas
                </span>
                <!-- nombre del usuario que inició sesión y boton para cerrar sesión -->
                <div class="flex items-center gap-6">
                    <span class="text-xs font-normal text-gray-300 ml-2">Usuarios Administradores</span>
                    <span class="text-sm text-gray-300">
                        Secion iniciada con:
                        {{ user?.nombre }} {{ user?.apellido }}

                    </span>
                    <UButton @click="cerrarSesion" label="Cerrar sesión" href="/" class="text-white bg-[#00A640]" />
                    <UButton @click="" label="Volver" href="/PanelAdministrador" class="text-white bg-[#00A640]" />

                </div>
            </div>
        </nav>

        <main class="flex-1 max-w-7xl mx-auto px-6 py-10 w-full">
            <div class="mb-8">
                <h2 class="text-2xl font-black">Usuarios Administradores</h2>
                <p class="text-sm mt-1">Agrega, consulta, edita y elimina usuarios administradores.</p>
            </div>

            <UCard class="bg-white text-gray-900 max-w-xl mb-10">
                <template #header>
                    <h3 class="font-bold text-lg">{{ editandoId ? 'Editar usuario' : 'Agregar usuario' }}</h3>
                </template>

                <form @submit.prevent="guardarUsuario" class="form-claro space-y-4">
                    <UFormField label="Nombre">
                        <UInput v-model="form.nombre" placeholder="Nombre completo" class="w-full" :ui="inputUi" />
                    </UFormField>

                    <UFormField label="Correo">
                        <UInput v-model="form.correo" type="email" placeholder="correo@ejemplo.com" class="w-full"
                            :ui="inputUi" />
                    </UFormField>

                    <UFormField :label="editandoId ? 'Nueva contraseña (vacía = no cambiar)' : 'Contraseña'">
                        <UInput v-model="form.password" type="password" placeholder="Mínimo 8 caracteres" class="w-full"
                            :ui="inputUi" />
                    </UFormField>

                    <UAlert v-if="error" color="error" variant="soft" :title="error" />

                    <UButton type="submit" color="primary" block :loading="guardando"
                        :label="editandoId ? 'Guardar cambios' : 'Agregar usuario'" />
                    <UButton v-if="editandoId" color="neutral" variant="ghost" block label="Cancelar edición"
                        @click="limpiarFormulario" />
                </form>
            </UCard>

            <h3 class="font-bold text-lg mb-4">Usuarios registrados</h3>
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div v-for="u in usuarios" :key="u.cod_usuario"
                    class="bg-white text-gray-900 border border-black rounded-xl px-5 py-4 flex justify-between items-center gap-4">
                    <div>
                        <p class="font-semibold text-sm">{{ u.nombre }}</p>
                        <p class="text-xs text-gray-500 mt-1">{{ u.correo }}</p>
                    </div>
                    <div class="flex gap-2">
                        <UButton color="primary" size="xs" label="Editar" @click="editarUsuario(u)" />
                        <UButton color="error" size="xs" label="Eliminar" @click="eliminarUsuario(u)" />
                    </div>
                </div>
            </div>
        </main>
    </div>
</template>