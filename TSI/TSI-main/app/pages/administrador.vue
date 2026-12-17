<script setup lang="ts">
definePageMeta({
  middleware: 'auth'
})


const { user, clear } = useUserSession()

const { data: productos, refresh: refreshProductos } = await useFetch('/api/productos')

// <!-- llama al endpoint de logout, limpia la sesión local y redirige al login -->
async function cerrarSesion() {
    await $fetch('/api/auth/logout', { method: 'POST' })
    await clear()
    await navigateTo('/login')
}

// Formulario de nuevo producto
const nuevoProducto = reactive({
    cod_producto: '',
    nom_producto: '',
    categoria: '',
    descripcion: '',
    precio: '',
})

const CATEGORIAS_BASE = ['Almuerzos', 'Comida rápida', 'Extras', 'Bebestible', 'Abarrotes']
const categoriasNuevas = ref<string[]>([])

const categorias = computed(() => {
    const usadas = (productos.value ?? []).map(p => p.categoria)
    return [...new Set([...CATEGORIAS_BASE, ...usadas, ...categoriasNuevas.value])].sort((a, b) => a.localeCompare(b, 'es'))
})

function crearCategoria(nombre: string) {
    const limpio = nombre.trim()
    if (limpio.length > 20) {
        errorProducto.value = 'La categoría no puede superar los 20 caracteres'
        return
    }
    errorProducto.value = ''
    categoriasNuevas.value.push(limpio)
    nuevoProducto.categoria = limpio
}

// Buscador y filtro por categoría de la lista "Productos registrados"
const busqueda = ref('')
const categoriaFiltro = ref('Todas')

const categoriasFiltro = computed(() => [
    'Todas',
    ...[...new Set((productos.value ?? []).map(p => p.categoria))].sort((a, b) => a.localeCompare(b, 'es')),
])

// Si se elimina el último producto de la categoría elegida, vuelve a "Todas"
watch(categoriasFiltro, (lista) => {
    if (!lista.includes(categoriaFiltro.value)) categoriaFiltro.value = 'Todas'
})

const productosFiltrados = computed(() => {
    const q = busqueda.value.trim().toLowerCase()
    return (productos.value ?? []).filter(p =>
        (categoriaFiltro.value === 'Todas' || p.categoria === categoriaFiltro.value)
        && (!q || p.nom_producto.toLowerCase().includes(q) || String(p.cod_producto).includes(q)),
    )
})

const creandoProducto = ref(false)
const errorProducto = ref('')

//Guarda el archivo seleccionado con UFileUpload
const imagenArchivo = ref<File | null>(null)

async function agregarProducto() {
    errorProducto.value = ''
    creandoProducto.value = true

    try {

        //FormData permite enciar texto + archivo juntos en una sola petición
        const formData = new FormData()
        formData.append('cod_producto', nuevoProducto.cod_producto)
        formData.append('nom_producto', nuevoProducto.nom_producto)
        formData.append('categoria', nuevoProducto.categoria)
        formData.append('descripcion', nuevoProducto.descripcion)
        formData.append('precio', nuevoProducto.precio)

        //Solo agrega la imagen si el usuario seleccionó una
        if (imagenArchivo.value) {
            formData.append('imagen', imagenArchivo.value)
        }

        if (editandoId.value) {
            await $fetch(`/api/productos/${editandoId.value}`, { method: 'PUT', body: formData })
        } else {
            await $fetch('/api/productos', { method: 'POST', body: formData })
        }

        // al limpiar el formulario tras el éxito, agrega también:
        editandoId.value = null

        //Limpia el formulario tras crear con éxito
        nuevoProducto.cod_producto = ''
        nuevoProducto.nom_producto = ''
        nuevoProducto.categoria = ''
        nuevoProducto.descripcion = ''
        nuevoProducto.precio = ''
        imagenArchivo.value = null
        

        //Sin esta línea, el evento se guardaría bien en la BD pero no se veria en pantalla hasta recargar manualmente la página.
        await refreshProductos()

    } catch (e: any) {
        console.error('Error al agregar producto:', e)
        errorProducto.value = e?.data?.statusMessage || 'No se pudo Agregar el producto, revise los datos'
    } finally {
        creandoProducto.value = false
    }

}
const modalEliminar = ref(false)
const productoAEliminar = ref<any>(null)
const eliminando = ref(false)

function pedirConfirmacion(producto: any) {
    productoAEliminar.value = producto
    modalEliminar.value = true
}

async function confirmarEliminacion() {
    if (!productoAEliminar.value) return
    eliminando.value = true
    try {
        const id = productoAEliminar.value.cod_producto
        await $fetch(`/api/productos/${id}`, { method: 'DELETE' })
        if (editandoId.value === id) cancelarEdicion()
        await refreshProductos()
        modalEliminar.value = false
        productoAEliminar.value = null
    } catch (e: any) {
        errorProducto.value = e?.data?.statusMessage || 'No se pudo eliminar el producto'
        modalEliminar.value = false
    } finally {
        eliminando.value = false
    }
}

const editandoId = ref<number | null>(null)

function editarProducto(producto: any) {
    nuevoProducto.cod_producto = String(producto.cod_producto)   // en editarProducto
    editandoId.value = producto.cod_producto
    nuevoProducto.nom_producto = producto.nom_producto
    nuevoProducto.categoria = producto.categoria
    nuevoProducto.descripcion = producto.descripcion ?? ''
    nuevoProducto.precio = String(producto.precio)
    imagenArchivo.value = null
}

function cancelarEdicion() {
    editandoId.value = null
    nuevoProducto.cod_producto = ''                              // al limpiar
    nuevoProducto.nom_producto = ''
    nuevoProducto.categoria = ''
    nuevoProducto.descripcion = ''
    nuevoProducto.precio = ''
    imagenArchivo.value = null
}

</script>

<template>
    <div
        class="text-white bg-linear-to-r from-green-600 to-emerald-600 transition-all duration-500 min-h-screen flex flex-col">
        <!-- NAVBAAAAAR -->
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
                    <UButton @click="" label="Volver" href="/PanelAdministrador" class="text-white bg-[#00A640]"/>

                </div>
            </div>
        </nav>

        <!-- MAIN -->
        <main class="flex-1 max-w-7xl mx-auto px-6 py-10 w-full">

            <!--SECCIÓN PRODUCTOS -->
            <section class="mb-16">
                <div class="mb-8">
                    <h2 class="text-2xl font-black">Gestión de Productos</h2>
                    <p class="text-white text-sm mt-1">Agrega, edita, lista y elimina Productos.</p>
                </div>

                <!-- Formulario arriba, con ancho limitado para que no se estire -->
                <div class="max-w-xl mb-12">
                    <UCard class="bg-white text-gray-900">
                        <template #header>
                            <h3 class="font-bold text-lg">{{ editandoId ? 'Editar producto' : 'Agregar producto' }}</h3>
                        </template>

                        <form @submit.prevent="agregarProducto" class="space-y-4">

                            <UFormField label="Código (1 a 3000) " :ui="{ label: 'text-gray-900' }">
                                <UInput v-model="nuevoProducto.cod_producto" type="number" min="1" max="3000"
                                    placeholder="Código del Producto" class="w-full" :disabled="!!editandoId" />
                            </UFormField>

                            <UFormField label="Nombre" :ui="{ label: 'text-gray-900' }">
                                <UInput v-model="nuevoProducto.nom_producto" placeholder="Nombre del Producto"
                                    class="w-full " />
                            </UFormField>

                            <UFormField label="Categoria" :ui="{ label: 'text-gray-900' }">
                                <USelectMenu v-model="nuevoProducto.categoria" :items="categorias" create-item
                                    placeholder="Selecciona o escribe una categoría" class="w-full"
                                    @create="crearCategoria" />
                            </UFormField>

                            <UFormField label="Descripcion" :ui="{ label: 'text-gray-900' }">
                                <UInput v-model="nuevoProducto.descripcion" placeholder="Descripción del Producto"
                                    class="w-full" />
                            </UFormField>

                            <UFormField label="Precio" :ui="{ label: 'text-gray-900' }">
                                <UInput v-model="nuevoProducto.precio" placeholder="Precio del Producto"
                                    class="w-full" />
                            </UFormField>

                            <UFormField label="Imagen del evento" :ui="{ label: 'text-gray-900' }">
                                <UFileUpload v-model="imagenArchivo" accept="image/*"
                                    label="Sube una imagen para el evento"
                                    description="Si no subes imagen se usará una por defecto" class="w-full" />
                            </UFormField>

                            <UAlert v-if="errorProducto" color="error" variant="soft" :title="errorProducto" />

                            <UButton type="submit" color="primary" block :loading="creandoProducto"
                                :label="editandoId ? 'Guardar cambios' : 'Agregar Producto'" />

                            <UButton v-if="editandoId" :ui="{ label: 'text-gray-900' }" variant="ghost" block
                                label="Cancelar edición" @click="cancelarEdicion" />

                        </form>
                    </UCard>
                </div>

                <!-- Productos a todo el ancho, en filas de varias columnas -->
                <div>
                    <h3 class="font-bold text-lg mb-6">Productos registrados</h3>

                    <!-- Buscador y filtro por categoría -->
                    <div class="flex flex-col sm:flex-row gap-3 mb-6">
                        <UInput v-model="busqueda" placeholder="Buscar por nombre o código..." class="flex-1" />
                        <USelect v-model="categoriaFiltro" :items="categoriasFiltro" class="sm:w-56" />
                    </div>

                    <div class="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-4">

                        <div v-for="producto in productosFiltrados" :key="producto.cod_producto"
                            class="bg-white border text-gray-950 border-gray-900 rounded-xl px-5 py-4 flex justify-between items-start gap-4">

                            <div class="flex items-center gap-4">
                                <img v-if="producto.imagen_url" :src="producto.imagen_url"
                                    :alt="producto.nom_producto" class="w-14 h-14 rounded-lg object-cover shrink-0" />
                                <div v-else
                                    class="w-14 h-14 rounded-lg bg-gray-900 flex items-center justify-center text-xs text-gray-600 shrink-0">
                                    Sin foto
                                </div>

                                <div>
                                    <p class="font-semibold text-sm">{{ producto.nom_producto }}</p>
                                    <p class="text-xs text-gray-600 mt-1">
                                        {{ producto.cod_producto }} · {{ producto.categoria }} · ${{
                                        producto.precio.toLocaleString('es-CL') }}
                                    </p>
                                    <p v-if="producto.descripcion" class="text-xs text-gray-600 mt-1">
                                        {{ producto.descripcion }}
                                    </p>
                                </div>
                            </div>
                            <div class="flex flex-col gap-2 shrink-0">
                                <UButton class="text-white bg-[#00A640]" variant="outline" size="xs" label="Editar"
                                    @click="editarProducto(producto)" />
                                <UButton class="text-white bg-[#E7000B]" variant="subtle" size="xs"
                                    label="Eliminar" @click="pedirConfirmacion(producto)" />
                            </div>
                        </div>

                        <p v-if="!productos || productos.length === 0" class="text-white text-sm text-center py-8 col-span-full">
                            --> No hay productos registrados todavía <--</p>
                        <p v-else-if="productosFiltrados.length === 0"
                            class="text-white text-sm text-center py-8 col-span-full">
                            --> No hay productos que coincidan con la búsqueda <--</p>

                    </div>
                </div>
            </section>
        </main>
        <UModal v-model:open="modalEliminar" title="Eliminar producto">
            <template #body>
                <p class="text-sm">
                 ¿Estás seguro de que quieres eliminar
                <span class="font-bold">{{ productoAEliminar?.nom_producto }}</span>?
                Dejará de mostrarse en el sistema.  </p>
            </template>
    
            <template #footer>
        <div class="flex justify-end gap-2 w-full">
            <UButton label="Cancelar" color="neutral" variant="outline" @click="modalEliminar = false" />
            <UButton label="Sí, eliminar" color="error" :loading="eliminando" @click="confirmarEliminacion" />
        </div>
    </template>
</UModal>
        <!-- FOOTER -->
        <footer class="bg-black border-t border-gray-900 mt-auto">
            <div
                class="max-w-6xl mx-auto px-6 py-8 flex flex-col md:flex-row justify-between items-center gap-4 text-sm text-gray-600">
                <span>Ají<span class="text-emerald-400"> con </span> botas</span>
                <span>© 2026</span>
            </div>
        </footer>
    </div>
</template>