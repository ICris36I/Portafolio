import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  const id = Number(getRouterParam(event, 'id'))
  if (!Number.isInteger(id)) {
    throw createError({ statusCode: 400, statusMessage: 'Falta el id del Producto' })
  }

  try {
    await prisma.productos.update({
      where: { cod_producto: id },
      data: { activo: false },
    })
  } catch {
    throw createError({ statusCode: 404, statusMessage: 'El producto no existe' })
  }

  return { ok: true }
})