// Deja el RUT como "12345678-9" (sin puntos, con guion y DV en mayúscula)
export function normalizarRut(valor: string): string {
  const limpio = String(valor ?? '').replace(/[^0-9kK]/g, '').toUpperCase()
  if (limpio.length < 2) return ''
  return `${limpio.slice(0, -1)}-${limpio.slice(-1)}`
}

// Valida el dígito verificador con módulo 11
export function rutValido(rut: string): boolean {
  const m = /^(\d{1,8})-([\dK])$/.exec(rut)
  if (!m) return false
  const cuerpo = m[1]!
  let suma = 0
  let mult = 2
  for (let i = cuerpo.length - 1; i >= 0; i--) {
    suma += Number(cuerpo[i]) * mult
    mult = mult === 7 ? 2 : mult + 1
  }
  const resto = 11 - (suma % 11)
  const dv = resto === 11 ? '0' : resto === 10 ? 'K' : String(resto)
  return dv === m[2]
}