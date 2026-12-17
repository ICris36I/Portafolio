import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async () => {

    return await prisma.productos.findMany({
        where: { activo: true },
        orderBy: [{ cod_producto: 'desc' }, { precio: 'asc' }]
    })
})