<script setup lang="ts">
definePageMeta({
  middleware: 'auth'
})

const { clear } = useUserSession()

async function cerrarSesion() {
  await $fetch('/api/auth/logout', { method: 'POST' })
  await clear()
  await navigateTo('/login')
}

const { data: productos } = await useFetch('/api/productos')
const { data: ventas, refresh: refreshVentas } = await useFetch('/api/ventas')

const TIPOS_PAGO = ['Efectivo', 'Débito', 'Crédito', 'Transferencia', 'Fiado']

//Datos del cliente
const cliente = reactive({ rut: '', nombre: '', telefono: '' })

//Productos y cantidad
const busqueda = ref('')
const categoriaSel = ref('Todas')
const carrito = ref<Record<number, number>>({}) // cod_producto -> cantidad

const productosActivos = computed(() => (productos.value ?? []).filter(p => p.activo))

const categorias = computed(() => [
  'Todas',
  ...new Set(productosActivos.value.map(p => p.categoria)),
])

const productosFiltrados = computed(() => {
  const q = busqueda.value.trim().toLowerCase()
  return productosActivos.value.filter(p =>
    (categoriaSel.value === 'Todas' || p.categoria === categoriaSel.value)
    && (!q || p.nom_producto.toLowerCase().includes(q)),
  )
})

function agregar(cod: number) {
  carrito.value[cod] = Math.min((carrito.value[cod] ?? 0) + 1, 999)
}
function cambiarCantidad(cod: number, delta: number) {
  const nueva = (carrito.value[cod] ?? 0) + delta
  if (nueva <= 0) delete carrito.value[cod]
  else carrito.value[cod] = Math.min(nueva, 999)
}

const lineas = computed(() =>
  Object.entries(carrito.value).flatMap(([cod, cantidad]) => {
    const p = productosActivos.value.find(x => x.cod_producto === Number(cod))
    return p ? [{ ...p, cantidad, subtotal: p.precio * cantidad }] : []
  }),
)
const total = computed(() => lineas.value.reduce((s, l) => s + l.subtotal, 0))

//Tipo de pago 
const tipoPago = ref('Efectivo')
const esFiado = computed(() => tipoPago.value === 'Fiado')

const registrando = ref(false)
const errorVenta = ref('')
const exito = ref('')

async function registrarVenta() {
  errorVenta.value = ''
  exito.value = ''
  registrando.value = true
  try {
    const venta = await $fetch('/api/ventas', {
      method: 'POST',
      body: {
        items: lineas.value.map(l => ({ cod_producto: l.cod_producto, cantidad: l.cantidad })),
        tipo_pago: tipoPago.value,
        cliente: { ...cliente },
      },
    })
    exito.value = `Venta #${venta.cod_venta} registrada por $${venta.monto_total.toLocaleString('es-CL')}`
    carrito.value = {}
    cliente.rut = ''
    cliente.nombre = ''
    cliente.telefono = ''
    tipoPago.value = 'Efectivo'
    await refreshVentas()
  } catch (e: any) {
    errorVenta.value = e?.data?.statusMessage || 'No se pudo registrar la venta'
  } finally {
    registrando.value = false
  }
}

//Historial 
const abierta = ref<number | null>(null)
function formatoFecha(f: string) {
  return new Date(f).toLocaleString('es-CL', { dateStyle: 'short', timeStyle: 'short' })
}
</script>

<template>
  <div class="text-white bg-linear-to-r from-green-600 to-emerald-600 min-h-screen flex flex-col">

    <!-- NAVBAR -->
    <nav class="bg-red-600 sticky top-0 z-50">
      <div class="max-w-7xl mx-auto px-6 py-4 flex justify-between items-center">
        <span class="text-xl font-bold">Ají <span class="text-emerald-400">con</span> Botas</span>
        <div class="flex items-center gap-6">
          <span class="text-xs font-normal text-gray-300 ml-2">Panel de Administración</span>         
          <UButton @click="cerrarSesion" label="Cerrar sesión" class="text-white bg-[#00A640]" />
          <UButton label="Volver" to="/PanelAdministrador" class="text-white bg-[#00A640]" />
        </div>
      </div>
    </nav>

    <main class="flex-1 max-w-7xl mx-auto px-6 py-10 w-full">

      <div class="mb-8">
        <h2 class="text-2xl font-black">Registrar venta</h2>
        <p class="text-sm mt-1">Datos del cliente, productos y tipo de pago.</p>
      </div>

      <div class="grid grid-cols-1 lg:grid-cols-3 gap-6 mb-16">

        <!--IZQUIERDA-->
        <div class="lg:col-span-2 space-y-6">

          <UCard class="bg-white text-gray-900">
            <template #header>
              <h3 class="font-bold text-lg">Datos del cliente</h3>
              <p class="text-xs text-gray-600">Opcional, salvo que la venta sea fiada.</p>
            </template>
            <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <UFormField label="RUT" :ui="{ label: 'text-gray-900' }">
                <UInput v-model="cliente.rut" placeholder="12.345.678-9" class="w-full" />
              </UFormField>
              <UFormField label="Nombre" :ui="{ label: 'text-gray-900' }">
                <UInput v-model="cliente.nombre" placeholder="Nombre del cliente" class="w-full" />
              </UFormField>
              <UFormField label="Teléfono" :ui="{ label: 'text-gray-900' }">
                <UInput v-model="cliente.telefono" placeholder="+56 9 1234 5678" class="w-full" />
              </UFormField>
            </div>
          </UCard>

          <UCard class="bg-white text-gray-900">
            <template #header>
              <h3 class="font-bold text-lg">Productos y cantidad</h3>
            </template>

            <div class="flex flex-col sm:flex-row gap-3 mb-4">
              <UInput v-model="busqueda" placeholder="Buscar producto..." class="flex-1" />
              <USelect v-model="categoriaSel" :items="categorias" class="sm:w-56" />
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <button v-for="p in productosFiltrados" :key="p.cod_producto" type="button"
                class="relative text-left border border-gray-300 hover:border-emerald-600 rounded-xl p-3 flex items-center gap-3 transition-colors"
                @click="agregar(p.cod_producto)">
                <img v-if="p.imagen_url" :src="p.imagen_url" :alt="p.nom_producto"
                  class="w-14 h-14 rounded-lg object-cover shrink-0" />
                <div>
                  <p class="font-semibold text-sm">{{ p.nom_producto }}</p>
                  <p class="text-xs text-gray-600">{{ p.categoria }} · ${{ p.precio.toLocaleString('es-CL') }}</p>
                </div>
                <span v-if="carrito[p.cod_producto]"
                  class="absolute top-2 right-2 bg-emerald-600 text-white text-xs font-bold rounded-full px-2 py-0.5">
                  {{ carrito[p.cod_producto] }}
                </span>
              </button>

              <p v-if="productosFiltrados.length === 0" class="text-sm text-gray-600 py-6 text-center col-span-full">
                No hay productos que coincidan
              </p>
            </div>
          </UCard>
        </div>

        <!--DERECHA-->
        <div>
          <UCard class="bg-white text-gray-900 lg:sticky lg:top-24">
            <template #header>
              <h3 class="font-bold text-lg">Resumen y pago</h3>
            </template>

            <div class="space-y-3">
              <p v-if="lineas.length === 0" class="text-sm text-gray-600 text-center py-4">
                Toca un producto para agregarlo
              </p>

              <div v-for="l in lineas" :key="l.cod_producto" class="flex items-center justify-between gap-2 text-sm">
                <div class="min-w-0">
                  <p class="font-semibold truncate">{{ l.nom_producto }}</p>
                  <p class="text-xs text-gray-600">${{ l.precio.toLocaleString('es-CL') }} c/u</p>
                </div>
                <div class="flex items-center gap-1 shrink-0">
                  <UButton size="xs" variant="outline" label="−" @click="cambiarCantidad(l.cod_producto, -1)" />
                  <span class="w-6 text-center">{{ l.cantidad }}</span>
                  <UButton size="xs" variant="outline" label="+" @click="cambiarCantidad(l.cod_producto, 1)" />
                </div>
                <span class="w-20 text-right font-semibold">${{ l.subtotal.toLocaleString('es-CL') }}</span>
              </div>

              <div class="border-t border-gray-300 pt-3 flex justify-between font-black text-lg">
                <span>Total</span>
                <span>${{ total.toLocaleString('es-CL') }}</span>
              </div>

              <UFormField label="Tipo de pago" :ui="{ label: 'text-gray-900' }">
                <USelect v-model="tipoPago" :items="TIPOS_PAGO" class="w-full" />
              </UFormField>

              <UAlert v-if="esFiado" color="warning" variant="soft"
                title="Venta fiada: se sumará a la deuda del cliente (requiere RUT)." />
              <UAlert v-if="errorVenta" color="error" variant="soft" :title="errorVenta" />
              <UAlert v-if="exito" color="success" variant="soft" :title="exito" />

              <UButton block color="primary" :loading="registrando" :disabled="lineas.length === 0"
                label="Registrar venta" @click="registrarVenta" />
            </div>
          </UCard>
        </div>
      </div>

      <!-- HISTORIAL -->
      <section>
        <h2 class="text-2xl font-black mb-1">Detalle de ventas</h2>
        <p class="text-sm mb-6">Las 50 ventas más recientes.</p>

        <div class="space-y-3">
          <div v-for="v in ventas" :key="v.cod_venta" class="bg-white text-gray-950 rounded-xl px-5 py-4">
            <button type="button" class="w-full flex justify-between items-center gap-4 text-left"
              @click="abierta = abierta === v.cod_venta ? null : v.cod_venta">
              <div>
                <p class="font-semibold text-sm">
                  Venta #{{ v.cod_venta }} · {{ formatoFecha(v.fecha) }}
                  <span v-if="v.fiado" class="ml-2 text-xs bg-amber-500 text-white rounded px-2 py-0.5">Fiado</span>
                </p>
                <p class="text-xs text-gray-600 mt-1">
                  {{ v.tipo_pago }} · Atendió {{ v.usuario.nombre }}
                  <template v-if="v.cliente"> · Cliente: {{ v.cliente.nombre }} ({{ v.cliente.rut_cliente }})</template>
                </p>
              </div>
              <span class="font-black shrink-0">${{ v.monto_total.toLocaleString('es-CL') }}</span>
            </button>

            <ul v-if="abierta === v.cod_venta" class="mt-3 pt-3 border-t border-gray-200 text-sm space-y-1">
              <li v-for="d in v.detalles" :key="d.cod_producto" class="flex justify-between">
                <span>{{ d.cantidad }} × {{ d.producto.nom_producto }}</span>
                <span>${{ (d.cantidad * d.precio_unitario).toLocaleString('es-CL') }}</span>
              </li>
            </ul>
          </div>

          <p v-if="!ventas || ventas.length === 0" class="text-sm text-center py-8">
            
          </p>
        </div>
      </section>
    </main>

    <footer class="bg-black border-t border-gray-900 mt-auto">
      <div class="max-w-6xl mx-auto px-6 py-8 flex flex-col md:flex-row justify-between items-center gap-4 text-sm text-gray-600">
        <span>Ají<span class="text-emerald-400"> con </span> botas</span>
        <span>© 2026</span>
      </div>
    </footer>
  </div>
</template>