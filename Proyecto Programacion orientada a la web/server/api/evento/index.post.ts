import { writeFile } from 'fs/promises'
import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {
  const form = await readMultipartFormData(event)

  if (!form) {
    throw createError({ statusCode: 400, statusMessage: 'No se recibieron datos' })
  }

  const titulo = form.find(f => f.name === 'titulo')?.data.toString()
  const fecha = form.find(f => f.name === 'fecha')?.data.toString()
  const lugar = form.find(f => f.name === 'lugar')?.data.toString()
  const valor = form.find(f => f.name === 'valor')?.data.toString()

  if (!titulo || !fecha || !lugar || !valor) {
    throw createError({ statusCode: 400, statusMessage: 'Todos los campos son obligatorios' })
  }

  const archivo = form.find(f => f.name === 'imagen' && f.filename)

  let rutaImagen = '/images/default.jpg' // imagen por defecto

  if (archivo && archivo.filename) {
    const extension = archivo.filename.split('.').pop()
    const nombreArchivo = `evento_${Date.now()}.${extension}`

    // Escribe el archivo físicamente en public/uploads/
    await writeFile(`${process.cwd()}/public/uploads/${nombreArchivo}`, archivo.data)

    // Guarda la ruta que usará el <img :src="">
    rutaImagen = `/uploads/${nombreArchivo}`
  }

  const nuevoEvento = await prisma.evento.create({
    data: {
      titulo,
      fecha: new Date(fecha),
      lugar,
      valor: parseFloat(valor),
      imagen: rutaImagen,
    },
  })

  return nuevoEvento
})