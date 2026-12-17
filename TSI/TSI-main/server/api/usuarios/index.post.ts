import bcrypt from 'bcryptjs'
import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  await requireUserSession(event)

  const body = await readBody(event)
  const nombre = String(body.nombre ?? '').trim()
  const correo = String(body.correo ?? '').trim().toLowerCase()
  const password = String(body.password ?? '')

  if (!nombre || !correo || !password) {
    throw createError({ statusCode: 400, statusMessage: 'Nombre, correo y contraseña son obligatorios' })
  }
  if (nombre.length > 100 || correo.length > 150) {
    throw createError({ statusCode: 400, statusMessage: 'Nombre o correo demasiado largo' })
  }
  if (!/^\S+@\S+\.\S+$/.test(correo)) {
    throw createError({ statusCode: 400, statusMessage: 'El correo no tiene un formato válido' })
  }
  if (password.length < 8 || password.length > 72) {
    throw createError({ statusCode: 400, statusMessage: 'La contraseña debe tener entre 8 y 72 caracteres' })
  }

  if (await prisma.usuarios.findUnique({ where: { correo } })) {
    throw createError({ statusCode: 409, statusMessage: 'Ya existe un usuario con ese correo' })
  }

  return await prisma.usuarios.create({
    data: {
      nombre,
      correo,
      password: await bcrypt.hash(password, 12),
      rol: 'admin', // usa el mismo valor que tienen tus usuarios actuales
    },
    select: { cod_usuario: true, nombre: true, correo: true, rol: true },
  })
})