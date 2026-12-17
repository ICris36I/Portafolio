import { mkdir, writeFile } from 'fs/promises'
import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  const id = Number(getRouterParam(event, 'id'))
  const form = await readMultipartFormData(event)

  if (!form) {
    throw createError({ statusCode: 400, statusMessage: 'No se recibieron datos' })
  }

  const nom_producto = form.find(f => f.name === 'nom_producto')?.data.toString()
  const categoria = form.find(f => f.name === 'categoria')?.data.toString()
  const descripcion = form.find(f => f.name === 'descripcion')?.data.toString()
  const precio = form.find(f => f.name === 'precio')?.data.toString()

  if (!nom_producto || !categoria || !precio) {
    throw createError({ statusCode: 400, statusMessage: 'Nombre, categoría y precio son obligatorios' })
  }

  const precioNumero = Number(precio)
  if (!Number.isInteger(precioNumero) || precioNumero <= 0) {
    throw createError({ statusCode: 400, statusMessage: 'El precio debe ser un número entero mayor o igual a 1' })
  }
  const duplicado = await prisma.productos.findFirst({
  where: { nom_producto, NOT: { cod_producto: id } },
  })
  if (duplicado) {
    throw createError({ statusCode: 409, statusMessage: 'Ya existe otro producto con ese nombre' })
  }

  // Solo se cambia la imagen si suben una nueva
  const archivo = form.find(f => f.name === 'imagen' && f.filename)
  let rutaImagen: string | undefined = undefined // undefined = Prisma no toca el campo

  if (archivo && archivo.filename) {
    const extension = archivo.filename.split('.').pop()
    const nombreArchivo = `producto_${Date.now()}.${extension}`
    const carpeta = `${process.cwd()}/public/uploads`

    await mkdir(carpeta, { recursive: true })
    await writeFile(`${carpeta}/${nombreArchivo}`, archivo.data)

    rutaImagen = `/uploads/${nombreArchivo}`
  }

  const productoActualizado = await prisma.productos.update({
    where: { cod_producto: id },
    data: {
      nom_producto,
      categoria,
      descripcion: descripcion || null,
      precio: precioNumero,
      imagen_url: rutaImagen,
    },
  })

  return productoActualizado
})