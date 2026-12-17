import type { Usuarios } from '@prisma/client'

declare module '#auth-utils' {
  interface User extends Omit<Usuarios, 'password'> {} //omite guardar contraseña
}

export {}