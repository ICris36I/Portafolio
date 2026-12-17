import { prisma } from '~~/server/utils/prisma'

// Consultar detalles de ventas (las 50 más recientes)
export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  return await prisma.ventas.findMany({
    orderBy: { fecha: 'desc' },
    take: 50,
    include: {
      usuario: { select: { nombre: true } },
      cliente: { select: { nombre: true, rut_cliente: true } },
      detalles: {
        include: { producto: { select: { nom_producto: true } } },
      },
    },
  })
})