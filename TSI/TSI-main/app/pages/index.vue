<script setup lang="ts">
// Menú público: lee los productos activos desde la base de datos
const { data: productos, refresh } = await useFetch('/api/productos')

// Se actualiza solo cada 30 segundos, sin recargar la página
let timer: ReturnType<typeof setInterval> | undefined
onMounted(() => { timer = setInterval(refresh, 30_000) })
onBeforeUnmount(() => clearInterval(timer))

// Orden en que se muestran las categorías (las que no estén aquí van al final, en orden alfabético)
const ORDEN = ['Almuerzos', 'Comida rápida', 'Acompañamiento', 'Extras', 'Postre', 'Bebestible', 'Abarrotes']

const secciones = computed(() => {
  const porCategoria = new Map<string, NonNullable<typeof productos.value>>()
  for (const p of productos.value ?? []) {
    if (!porCategoria.has(p.categoria)) porCategoria.set(p.categoria, [])
    porCategoria.get(p.categoria)!.push(p)
  }
  const peso = (c: string) => (ORDEN.includes(c) ? ORDEN.indexOf(c) : ORDEN.length)

  return [...porCategoria.entries()]
    .sort(([a], [b]) => peso(a) - peso(b) || a.localeCompare(b, 'es'))
    .map(([nombre, items]) => ({
      nombre,
      items: [...items].sort((a, b) => a.nom_producto.localeCompare(b.nom_producto, 'es')),
    }))
})

// El tamaño de las tarjetas depende de cuántos productos tiene la categoría:
// pocos -> tarjetas grandes; muchos -> tarjetas compactas y más columnas.
// Se usa flex (y no grid) para que la última fila quede centrada.
function contenedorClase(n: number) {
  if (n <= 2) return 'max-w-3xl'
  if (n <= 4) return 'max-w-5xl'
  return 'max-w-6xl'
}
function tarjetaClase(n: number) {
  if (n <= 2) return 'w-full sm:w-[calc(50%_-_0.5rem)]'
  if (n <= 4) return 'w-[calc(50%_-_0.5rem)] lg:w-[calc(25%_-_0.75rem)]'
  if (n <= 8) return 'w-[calc(50%_-_0.5rem)] md:w-[calc(33.333%_-_0.667rem)] lg:w-[calc(25%_-_0.75rem)]'
  return 'w-[calc(50%_-_0.5rem)] md:w-[calc(25%_-_0.75rem)] lg:w-[calc(20%_-_0.8rem)]'
}
const esCompacta = (n: number) => n > 8

const precio = (n: number) => '$' + n.toLocaleString('es-CL')
</script>

<template>
  <div class="text-white bg-linear-to-r from-green-600 to-emerald-600 transition-all duration-500 min-h-screen flex flex-col">

    <!-- NAVBAR -->
    <nav class="bg-red-600 top-0 z-50">
      <div class="max-w-6xl mx-auto px-6 py-4 flex justify-between items-center">
        <div class="flex items-center gap-2">
          <span class="text-xl font-bold">Ají <span class="text-emerald-400">con</span> <span>Botas</span></span>
        </div>
        <div class="flex items-center gap-4">
          <a href="/login"
            class="text-sm bg-emerald-600 hover:bg-emerald-500 px-4 py-2 rounded-lg font-medium transition-colors">
            Acceso Administrador →
          </a>
        </div>
      </div>
    </nav>

    <section class="border-b border-gray-900 flex-1">
      <div class="max-w-6xl mx-auto px-6 py-16 flex flex-col items-center text-center">
        <h1 class="text-5xl md:text-7xl font-black leading-tight mb-6 py-6">
          Bienvenido a Ají con Botas
        </h1>
        <p class="text-gray-300 text-lg max-w-lg">
          Adentrate al destacado local de comida rápida y disfutra de la variedad de opciones que ofrecemos
        </p>
      </div>

      <!-- SECCIONES POR CATEGORÍA -->
      <div class="px-6 pb-20">
        <div v-for="seccion in secciones" :key="seccion.nombre" class="mb-16">
          <h2 class="text-3xl md:text-4xl font-black text-center mb-8">{{ seccion.nombre }}</h2>

          <div class="flex flex-wrap justify-center gap-4 mx-auto" :class="contenedorClase(seccion.items.length)">
            <div v-for="p in seccion.items" :key="p.cod_producto"
              class="bg-black/20 rounded-xl overflow-hidden shadow-lg hover:scale-[1.02] transition-transform duration-300 flex flex-col"
              :class="tarjetaClase(seccion.items.length)">
              <img v-if="p.imagen_url" :src="p.imagen_url" :alt="p.nom_producto" loading="lazy"
                class="w-full object-cover" :class="esCompacta(seccion.items.length) ? 'aspect-ratio[4/3]' : 'aspect-square'" />
              <div class="text-left flex-1 flex flex-col" :class="esCompacta(seccion.items.length) ? 'p-3' : 'p-4'">
                <h3 class="font-bold leading-tight" :class="esCompacta(seccion.items.length) ? 'text-base' : 'text-lg'">
                  {{ p.nom_producto }}
                </h3>
                <p v-if="p.descripcion" class="text-gray-200 mt-1"
                  :class="esCompacta(seccion.items.length) ? 'text-xs' : 'text-sm'">
                  {{ p.descripcion }}
                </p>
                <p class="font-black mt-auto pt-2" :class="esCompacta(seccion.items.length) ? 'text-base' : 'text-lg'">
                  {{ precio(p.precio) }}
                </p>
              </div>
            </div>
          </div>
        </div>

        <p v-if="secciones.length === 0" class="text-center text-gray-200 py-16">
          Pronto tendremos productos disponibles.
        </p>
      </div>
    </section>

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