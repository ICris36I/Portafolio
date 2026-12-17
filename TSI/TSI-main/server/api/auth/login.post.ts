import bcrypt from 'bcryptjs'
import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  const { correo, password } = await readBody(event) // lee correo y contraseña
  if (!correo || !password) {
    throw createError({ statusCode: 400, statusMessage: 'Correo y contraseña son obligatorios' })
  }

  const usuario = await prisma.usuarios.findUnique({
    where: { correo }, // busca correo en la base de datos
  })

  if (!usuario) {
    throw createError({ statusCode: 401, statusMessage: 'Credenciales incorrectas' })
  }

  const passwordOk = await bcrypt.compare(password, usuario.password)

  if (!passwordOk) {
    throw createError({ statusCode: 401, statusMessage: 'Credenciales incorrectas' })
  }

await setUserSession(event, {
  user: {
    cod_usuario: usuario.cod_usuario,
    correo: usuario.correo,
    nombre: usuario.nombre,
    rol: usuario.rol,
  },
})

  return { ok: true }
})