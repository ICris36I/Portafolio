import { prisma } from '~~/server/utils/prisma'
import { normalizarRut, rutValido } from '~~/server/utils/rut'

const TIPOS_PAGO = ['Efectivo', 'Débito', 'Crédito', 'Transferencia', 'Fiado']

export default defineEventHandler(async (event) => {
  const { user } = await requireUserSession(event)
  const body = await readBody(event)

  // ---- Validar tipo de pago ----
  const tipo_pago = String(body?.tipo_pago ?? '')
  if (!TIPOS_PAGO.includes(tipo_pago)) {
    throw createError({ statusCode: 400, statusMessage: 'Tipo de pago no válido' })
  }
  const esFiado = tipo_pago === 'Fiado'

  // ---- Validar productos y juntar repetidos (la tabla detalle_venta tiene 1 fila por producto) ----
  if (!Array.isArray(body?.items) || body.items.length === 0) {
    throw createError({ statusCode: 400, statusMessage: 'Agrega al menos un producto a la venta' })
  }
  const cantidades = new Map<number, number>()
  for (const it of body.items) {
    const cod = Number(it?.cod_producto)
    const cant = Number(it?.cantidad)
    if (!Number.isInteger(cod) || !Number.isInteger(cant) || cant < 1 || cant > 999) {
      throw createError({ statusCode: 400, statusMessage: 'Producto o cantidad no válidos' })
    }
    cantidades.set(cod, (cantidades.get(cod) ?? 0) + cant)
  }

  // El precio se toma SIEMPRE de la base de datos, nunca del navegador
  const productos = await prisma.productos.findMany({
    where: { cod_producto: { in: [...cantidades.keys()] }, activo: true },
  })
  if (productos.length !== cantidades.size) {
    throw createError({ statusCode: 400, statusMessage: 'Algún producto no existe o está inactivo' })
  }

  const detalles = productos.map(p => ({
    cod_producto: p.cod_producto,
    cantidad: cantidades.get(p.cod_producto)!,
    precio_unitario: p.precio,
  }))
  const monto_total = detalles.reduce((s, d) => s + d.cantidad * d.precio_unitario, 0)

  // ---- Datos del cliente ----
  const rut = normalizarRut(body?.cliente?.rut ?? '')
  const nombre = String(body?.cliente?.nombre ?? '').trim()
  const telefono = String(body?.cliente?.telefono ?? '').trim()

  if (esFiado && !rut) {
    throw createError({ statusCode: 400, statusMessage: 'Una venta fiada necesita el RUT del cliente' })
  }
  if (rut && !rutValido(rut)) {
    throw createError({ statusCode: 400, statusMessage: 'El RUT no es válido' })
  }
  if (nombre.length > 50 || telefono.length > 20) {
    throw createError({ statusCode: 400, statusMessage: 'Nombre o teléfono demasiado largo' })
  }

  // ---- Guardar todo junto: si algo falla, no se guarda nada ----
  return await prisma.$transaction(async (tx) => {
    let rut_cliente: string | null = null

    if (rut) {
      const existente = await tx.clientes_fiados.findUnique({ where: { rut_cliente: rut } })
      if (existente) {
        if (existente.activo) {
          rut_cliente = rut
        }
        else if (esFiado) {
          await tx.clientes_fiados.update({ where: { rut_cliente: rut }, data: { activo: true } })
          rut_cliente = rut
        }
      } else if (esFiado) {
        if (!nombre) {
          throw createError({ statusCode: 400, statusMessage: 'Cliente nuevo: ingresa su nombre' })
        }
        await tx.clientes_fiados.create({
          data: { rut_cliente: rut, nombre, telefono: telefono || null, total_deuda: 0 },
        })
        rut_cliente = rut
      }
    }

    const venta = await tx.ventas.create({
      data: {
        cod_usuario: user.cod_usuario,
        tipo_pago,
        rut_cliente,
        monto_total,
        fiado: esFiado,
        detalles: { create: detalles },
      },
    })

    if (esFiado) {
      await tx.clientes_fiados.update({
        where: { rut_cliente: rut },
        data: { total_deuda: { increment: monto_total } },
      })
    }

    return venta
  })
})