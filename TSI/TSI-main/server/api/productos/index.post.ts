import { mkdir, writeFile } from 'fs/promises'
import { prisma } from '~~/server/utils/prisma'

export default defineEventHandler(async (event) => {

    if (event.path.startsWith('/api/administrador')) {
        await requireUserSession(event)
    }

    const form = await readMultipartFormData(event)

    const CODIGO_MIN = 1
    const CODIGO_MAX = 3000

    if (!form) {
        throw createError({ statusCode: 400, statusMessage: 'No se recibieron datos' })
    }

    const codigo = form.find(f => f.name == 'cod_producto')?.data.toString()
    const nom_producto = form.find(f => f.name === 'nom_producto')?.data.toString().trim()
    const categoria = form.find(f => f.name === 'categoria')?.data.toString()
    const descripcion = form.find(f => f.name === 'descripcion')?.data.toString()
    const precio = form.find(f => f.name === 'precio')?.data.toString()

    if (!nom_producto || !categoria || !descripcion || !precio) {
        throw createError({ statusCode: 400, statusMessage: 'Todos los campos son obligatorios' })
    }
    if (nom_producto.length > 50 || categoria.length > 20 || (descripcion && descripcion.length > 155)) {
        throw createError({ statusCode: 400, statusMessage: 'Algún campo supera el largo permitido' })
    }
    if (!codigo || !nom_producto || !categoria || !precio) {
        throw createError({ statusCode: 400, statusMessage: 'Código, nombre, categoría y precio son obligatorios' })
    }
    const cod_producto = Number(codigo)
    if (!Number.isInteger(cod_producto) || cod_producto < CODIGO_MIN || cod_producto > CODIGO_MAX) {
        throw createError({ statusCode: 400, statusMessage: `El código debe ser un número entero entre ${CODIGO_MIN} y ${CODIGO_MAX}` })
    }

    // Validar que no se repitan (antes de guardar la imagen)
    const porCodigo = await prisma.productos.findUnique({ where: { cod_producto } })
    if (porCodigo?.activo) {
        throw createError({ statusCode: 409, statusMessage: 'Ya existe un producto con ese código' })
    }
    const porNombre = await prisma.productos.findUnique({ where: { nom_producto } })
    if (porNombre && porNombre.cod_producto !== cod_producto) {
        throw createError({
            statusCode: 409,
            statusMessage: porNombre.activo
                ? 'Ya existe un producto con ese nombre'
                : `Existe un producto eliminado con ese nombre (código ${porNombre.cod_producto}). Usa ese código para reactivarlo`,
        })
    }

    const precioNumero = Number(precio)
    if (!Number.isInteger(precioNumero) || precioNumero <= 0) {
        throw createError({ statusCode: 400, statusMessage: 'El precio debe ser un número entero mayor que o igual a 1' })
    }

    const archivo = form.find(f => f.name === 'imagen' && f.filename)

    let rutaImagen: string = '/uploads/default.png'

    if (archivo && archivo.filename) {
        const extension = archivo.filename.split('.').pop()
        const nombreArchivo = `producto_${Date.now()}.${extension}`
        const carpeta = `${process.cwd()}/public/uploads`

        // Crea la carpeta si no existe, para evitar errores al escribir
        await mkdir(carpeta, { recursive: true })
        await writeFile(`${carpeta}/${nombreArchivo}`, archivo.data)

        rutaImagen = `/uploads/${nombreArchivo}`
    }

    // Si el codigo pertenecía a un producto inactivo, se reactiva con los datos nuevos
    if (porCodigo) {
        return await prisma.productos.update({
            where: { cod_producto },
            data: {
                nom_producto,
                categoria,
                descripcion,
                precio: precioNumero,
                imagen_url: archivo?.filename ? rutaImagen : (porCodigo.imagen_url ?? rutaImagen),
                activo: true,
            },
        })
    }

    const nuevoProducto = await prisma.productos.create({
        data: {
            cod_producto,
            nom_producto,
            categoria,
            descripcion,
            precio: precioNumero,
            imagen_url: rutaImagen,
            activo: true,
        },
    })

    return nuevoProducto
})

