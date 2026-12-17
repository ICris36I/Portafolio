import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  return await prisma.usuarios.findMany({
    select: { cod_usuario: true, nombre: true, correo: true, rol: true },
    orderBy: { cod_usuario: 'asc' },
})
})