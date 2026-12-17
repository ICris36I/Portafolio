import { prisma } from '~~/server/utils/prisma'
import { normalizarRut } from '~~/server/utils/rut'

export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  const rut = normalizarRut(getRouterParam(event, 'rut') ?? '')
  if (!rut) {
    throw createError({ statusCode: 400, statusMessage: 'Falta el RUT del cliente' })
  }

  const cliente = await prisma.clientes_fiados.findUnique({ where: { rut_cliente: rut } })
  if (!cliente || !cliente.activo) {
    throw createError({ statusCode: 404, statusMessage: 'El cliente no existe' })
  }
  if (cliente.total_deuda > 0) {
    throw createError({
      statusCode: 409,
      statusMessage: `No se puede eliminar: el cliente aún debe $${cliente.total_deuda.toLocaleString('es-CL')}`,
    })
  }

  await prisma.clientes_fiados.update({
    where: { rut_cliente: rut },
    data: { activo: false },
  })

  return { ok: true }
})