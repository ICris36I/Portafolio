import { prisma } from '~~/server/utils/prisma'


export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  return await prisma.clientes_fiados.findMany({
    where: { activo: true },
    orderBy: [{ total_deuda: 'desc' }, { nombre: 'asc' }],
    include: {
      abonos: { orderBy: { fecha: 'desc' }, take: 10 },
      ventas: {
        where: { fiado: true },
        orderBy: { fecha: 'desc' },
        take: 10,
        select: { cod_venta: true, fecha: true, monto_total: true },
      },
    },
  })
})