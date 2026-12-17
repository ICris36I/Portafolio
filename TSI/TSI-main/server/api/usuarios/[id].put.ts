import bcrypt from 'bcryptjs'
import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  const id = Number(getRouterParam(event, 'id'))
  if (!Number.isInteger(id)) {
    throw createError({ statusCode: 400, statusMessage: 'Id de usuario no válido' })
  }

  const body = await readBody(event)
  const nombre = String(body.nombre ?? '').trim()
  const correo = String(body.correo ?? '').trim().toLowerCase()
  const password = String(body.password ?? '')

  if (!nombre || !correo) {
    throw createError({ statusCode: 400, statusMessage: 'Nombre y correo son obligatorios' })
  }
  if (nombre.length > 100 || correo.length > 150) {
    throw createError({ statusCode: 400, statusMessage: 'Nombre o correo demasiado largo' })
  }
  if (!/^\S+@\S+\.\S+$/.test(correo)) {
    throw createError({ statusCode: 400, statusMessage: 'El correo no tiene un formato válido' })
  }
  // La contraseña es opcional al editar: vacía = no se cambia
    if (password && (password.length < 8 || password.length > 72)) {
    throw createError({ statusCode: 400, statusMessage: 'La contraseña debe tener entre 8 y 72 caracteres' })
    }

  // El correo no puede pertenecer a OTRO usuario
  const duplicado = await prisma.usuarios.findFirst({
    where: { correo, NOT: { cod_usuario: id } },
  })
  if (duplicado) {
    throw createError({ statusCode: 409, statusMessage: 'Ya existe otro usuario con ese correo' })
  }

  return await prisma.usuarios.update({
    where: { cod_usuario: id },
    data: {
      nombre,
      correo,
      ...(password ? { password: await bcrypt.hash(password, 12) } : {}),
    },
    select: { cod_usuario: true, nombre: true, correo: true, rol: true },
  })
})