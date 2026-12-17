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

const { data: clientes, refresh } = await useFetch('/api/clientes')

const clp = (n: number) => '$' + n.toLocaleString('es-CL')
const formatoFecha = (f: string) => new Date(f).toLocaleString('es-CL', { dateStyle: 'short', timeStyle: 'short' })


const busqueda = ref('')
const errorGeneral = ref('')
const abierto = ref<string | null>(null)

const filtrados = computed(() => {
  const q = busqueda.value.trim().toLowerCase()
  return (clientes.value ?? []).filter(c =>
    !q || c.nombre.toLowerCase().includes(q) || c.rut_cliente.toLowerCase().includes(q),
  )
})
const deudaTotal = computed(() => (clientes.value ?? []).reduce((s, c) => s + c.total_deuda, 0))


const TIPOS = ['Abono (disminuye la deuda)', 'Cargo (suma a la deuda)']

const modalAbono = ref(false)
const clienteSel = ref<any>(null)
const tipoMov = ref(TIPOS[0]!)
const monto = ref('')
const guardando = ref(false)
const errorMov = ref('')

const esAbono = computed(() => tipoMov.value === TIPOS[0])
const deudaResultante = computed(() => {
  const m = Number(monto.value)
  if (!clienteSel.value || !Number.isFinite(m) || m <= 0) return null
  return clienteSel.value.total_deuda + (esAbono.value ? -m : m)
})

function abrirAbono(cliente: any) {
  clienteSel.value = cliente
  tipoMov.value = TIPOS[0]!
  monto.value = ''
  errorMov.value = ''
  modalAbono.value = true
}

async function guardarMovimiento() {
  errorMov.value = ''
  guardando.value = true
  try {
    await $fetch(`/api/clientes/${encodeURIComponent(clienteSel.value.rut_cliente)}/abonos`, {
      method: 'POST',
      body: { monto: Number(monto.value), tipo: esAbono.value ? 'abono' : 'cargo' },
    })
    await refresh()
    modalAbono.value = false
  } catch (e: any) {
    errorMov.value = e?.data?.statusMessage || 'No se pudo registrar el movimiento'
  } finally {
    guardando.value = false
  }
}

// ---------- Eliminar cliente fiado ----------
const modalEliminar = ref(false)
const clienteAEliminar = ref<any>(null)
const eliminando = ref(false)

function pedirEliminar(cliente: any) {
  clienteAEliminar.value = cliente
  modalEliminar.value = true
}

async function confirmarEliminar() {
  if (!clienteAEliminar.value) return
  eliminando.value = true
  errorGeneral.value = ''
  try {
    await $fetch(`/api/clientes/${encodeURIComponent(clienteAEliminar.value.rut_cliente)}`, { method: 'DELETE' })
    await refresh()
  } catch (e: any) {
    errorGeneral.value = e?.data?.statusMessage || 'No se pudo eliminar al cliente'
  } finally {
    eliminando.value = false
    modalEliminar.value = false
    clienteAEliminar.value = null
  }
}
</script>

<template>
  <div class="text-white bg-linear-to-r from-green-600 to-emerald-600 min-h-screen flex flex-col">

    <!-- NAVBAR -->
    <nav class="bg-red-600 sticky top-0 z-50">
      <div class="max-w-7xl mx-auto px-6 py-4 flex justify-between items-center">
        <span class="text-xl font-bold">Ají <span class="text-emerald-400">con</span> Botas</span>
        <div class="flex items-center gap-6">
          <span class="text-xs font-normal text-gray-300 ml-2">Panel de Administración
</span>
          <UButton @click="cerrarSesion" label="Cerrar sesión" class="text-white bg-[#00A640]" />
          <UButton label="Volver" to="/PanelAdministrador" class="text-white bg-[#00A640]" />
        </div>
      </div>
    </nav>

    <main class="flex-1 max-w-7xl mx-auto px-6 py-10 w-full">

      <div class="flex flex-col md:flex-row md:items-end md:justify-between gap-4 mb-8">
        <div>
          <h2 class="text-2xl font-black">Clientes Fiados</h2>
          <p class="text-sm mt-1">Consulta deudas, registra abonos y elimina clientes sin deuda.</p>
        </div>
        <div class="bg-white text-gray-900 rounded-xl px-5 py-3">
          <p class="text-xs text-gray-600">Total por cobrar</p>
          <p class="text-xl font-black">{{ clp(deudaTotal) }}</p>
        </div>
      </div>

      <UInput v-model="busqueda" placeholder="Buscar por nombre o RUT..." class="w-full sm:w-96 mb-4" />

      <UAlert v-if="errorGeneral" color="error" variant="soft" :title="errorGeneral" class="mb-4" />

      <div class="space-y-3">
        <div v-for="c in filtrados" :key="c.rut_cliente" class="bg-white text-gray-950 rounded-xl px-5 py-4">
          <div class="flex flex-col md:flex-row md:items-center justify-between gap-3">
            <div>
              <p class="font-semibold">{{ c.nombre }}</p>
              <p class="text-xs text-gray-600 mt-1">
                RUT {{ c.rut_cliente }}<template v-if="c.telefono"> · {{ c.telefono }}</template>
                · Registrado el {{ new Date(c.fecha_registro).toLocaleDateString('es-CL') }}
              </p>
            </div>

            <div class="flex items-center gap-3 flex-wrap">
              <span class="font-black text-lg" :class="c.total_deuda > 0 ? 'text-red-600' : 'text-emerald-600'">
                {{ clp(c.total_deuda) }}
              </span>
              <UButton size="xs" class="text-white bg-[#00A640]" label="Abonos" @click="abrirAbono(c)" />
              <UButton size="xs" variant="outline" color="neutral"
                :label="abierto === c.rut_cliente ? 'Ocultar historial' : 'Ver historial'"
                @click="abierto = abierto === c.rut_cliente ? null : c.rut_cliente" />
              <UButton size="xs" class="text-white bg-[#E7000B]" label="Eliminar" @click="pedirEliminar(c)" />
            </div>
          </div>

          <!-- Historial -->
          <div v-if="abierto === c.rut_cliente" class="mt-4 pt-4 border-t border-gray-200 grid grid-cols-1 md:grid-cols-2 gap-6 text-sm">
            <div>
              <p class="font-semibold mb-2">Últimas ventas fiadas</p>
              <p v-if="c.ventas.length === 0" class="text-gray-600">Sin ventas fiadas</p>
              <ul v-else class="space-y-1">
                <li v-for="v in c.ventas" :key="v.cod_venta" class="flex justify-between">
                  <span>Venta #{{ v.cod_venta }} · {{ formatoFecha(v.fecha) }}</span>
                  <span class="text-red-600">+ {{ clp(v.monto_total) }}</span>
                </li>
              </ul>
            </div>
            <div>
              <p class="font-semibold mb-2">Últimos abonos y ajustes</p>
              <p v-if="c.abonos.length === 0" class="text-gray-600">Sin movimientos</p>
              <ul v-else class="space-y-1">
                <li v-for="a in c.abonos" :key="a.cod_abono" class="flex justify-between">
                  <span>{{ a.monto > 0 ? 'Abono' : 'Cargo manual' }} · {{ formatoFecha(a.fecha) }}</span>
                  <span :class="a.monto > 0 ? 'text-emerald-600' : 'text-red-600'">
                    {{ a.monto > 0 ? '−' : '+' }} {{ clp(Math.abs(a.monto)) }}
                  </span>
                </li>
              </ul>
            </div>
          </div>
        </div>

        <p v-if="filtrados.length === 0" class="text-sm text-center py-8">
        </p>
      </div>
    </main>

    <!-- MODAL: ABONOS (sumar o disminuir deuda) -->
    <UModal v-model:open="modalAbono" :title="`Abonos de ${clienteSel?.nombre ?? ''}`">
      <template #body>
        <div class="space-y-4">
          <p class="text-sm">Deuda actual: <span class="font-bold">{{ clp(clienteSel?.total_deuda ?? 0) }}</span></p>

          <UFormField label="Tipo de movimiento">
            <USelect v-model="tipoMov" :items="TIPOS" class="w-full" />
          </UFormField>

          <UFormField label="Monto">
            <UInput v-model="monto" type="number" min="1" step="1" placeholder="Monto en pesos" class="w-full" />
          </UFormField>

          <p v-if="deudaResultante !== null" class="text-sm">
            Deuda después del movimiento: <span class="font-bold">{{ clp(deudaResultante) }}</span>
          </p>

          <UAlert v-if="errorMov" color="error" variant="soft" :title="errorMov" />
        </div>
      </template>
      <template #footer>
        <div class="flex justify-end gap-2 w-full">
          <UButton label="Cancelar" color="neutral" variant="outline" @click="modalAbono = false" />
          <UButton label="Guardar" color="primary" :loading="guardando" :disabled="!monto" @click="guardarMovimiento" />
        </div>
      </template>
    </UModal>

    <!-- MODAL: CONFIRMAR ELIMINACIÓN -->
    <UModal v-model:open="modalEliminar" title="Eliminar cliente fiado">
      <template #body>
        <p class="text-sm">
          ¿Estás seguro de que quieres eliminar a
          <span class="font-bold">{{ clienteAEliminar?.nombre }}</span>?
          Solo se puede eliminar si no tiene deuda.
        </p>
      </template>
      <template #footer>
        <div class="flex justify-end gap-2 w-full">
          <UButton label="Cancelar" color="neutral" variant="outline" @click="modalEliminar = false" />
          <UButton label="Sí, eliminar" color="error" :loading="eliminando" @click="confirmarEliminar" />
        </div>
      </template>
    </UModal>

    <footer class="bg-black border-t border-gray-900 mt-auto">
      <div class="max-w-6xl mx-auto px-6 py-8 flex flex-col md:flex-row justify-between items-center gap-4 text-sm text-gray-600">
        <span>Ají<span class="text-emerald-400"> con </span> botas</span>
        <span>© 2026</span>
      </div>
    </footer>
  </div>
</template>