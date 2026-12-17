import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  const session = await requireUserSession(event)

  const id = Number(getRouterParam(event, 'id'))
  if (!Number.isInteger(id)) {
    throw createError({ statusCode: 400, statusMessage: 'Id de usuario no válido' })
  }

  // No puedes borrar tu propia cuenta (ajusta el campo según lo que guardes en setUserSession)
  if ((session.user as any)?.cod_usuario === id) {
    throw createError({ statusCode: 400, statusMessage: 'No puedes eliminar tu propio usuario' })
  }

  // Siempre debe quedar al menos un administrador
  if (await prisma.usuarios.count() <= 1) {
    throw createError({ statusCode: 400, statusMessage: 'Debe existir al menos un administrador' })
  }

  try {
    await prisma.usuarios.delete({ where: { cod_usuario: id } })
  } catch (e: any) {
    // P2003: el usuario tiene ventas registradas
    if (e?.code === 'P2003') {
      throw createError({ statusCode: 409, statusMessage: 'No se puede eliminar: el usuario tiene ventas asociadas' })
    }
    throw e
  }

  return { ok: true }
})