import { prisma } from '~~/server/utils/prisma'
import { normalizarRut } from '~~/server/utils/rut'

export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  const rut = normalizarRut(getRouterParam(event, 'rut') ?? '')
  const body = await readBody(event)
  const tipo = String(body?.tipo ?? '')
  const monto = Number(body?.monto)

  if (!rut) {
    throw createError({ statusCode: 400, statusMessage: 'Falta el RUT del cliente' })
  }
  if (tipo !== 'abono' && tipo !== 'cargo') {
    throw createError({ statusCode: 400, statusMessage: 'Tipo de movimiento no válido' })
  }
  if (!Number.isInteger(monto) || monto < 1 || monto > 10_000_000) {
    throw createError({ statusCode: 400, statusMessage: 'El monto debe ser un número entero entre 1 y 10.000.000' })
  }

  return await prisma.$transaction(async (tx) => {
    const cliente = await tx.clientes_fiados.findUnique({ where: { rut_cliente: rut } })
    if (!cliente || !cliente.activo) {
      throw createError({ statusCode: 404, statusMessage: 'El cliente no existe' })
    }

    if (tipo === 'abono') {

      const r = await tx.clientes_fiados.updateMany({
        where: { rut_cliente: rut, total_deuda: { gte: monto } },
        data: { total_deuda: { decrement: monto } },
      })
      if (r.count === 0) {
        throw createError({
          statusCode: 400,
          statusMessage: `El abono no puede superar la deuda actual ($${cliente.total_deuda.toLocaleString('es-CL')})`,
        })
      }
    } else {
      await tx.clientes_fiados.update({
        where: { rut_cliente: rut },
        data: { total_deuda: { increment: monto } },
      })
    }

    await tx.abono.create({
      data: { rut_cliente: rut, monto: tipo === 'abono' ? monto : -monto },
    })

    const actualizado = await tx.clientes_fiados.findUnique({ where: { rut_cliente: rut } })
    return { total_deuda: actualizado!.total_deuda }
  })
})