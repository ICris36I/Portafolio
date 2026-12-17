-- CreateTable
CREATE TABLE `usuarios` (
    `cod_usuario` INTEGER NOT NULL AUTO_INCREMENT,
    `nombre` VARCHAR(100) NOT NULL,
    `correo` VARCHAR(150) NOT NULL,
    `password` VARCHAR(60) NOT NULL,
    `rol` VARCHAR(15) NOT NULL,

    UNIQUE INDEX `usuarios_correo_key`(`correo`),
    PRIMARY KEY (`cod_usuario`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `clientes_fiados` (
    `rut_cliente` VARCHAR(12) NOT NULL,
    `nombre` VARCHAR(50) NOT NULL,
    `telefono` VARCHAR(20) NULL,
    `total_deuda` INTEGER NOT NULL,
    `fecha_registro` DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),

    PRIMARY KEY (`rut_cliente`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `productos` (
    `cod_producto` INTEGER NOT NULL AUTO_INCREMENT,
    `nom_producto` VARCHAR(50) NOT NULL,
    `categoria` VARCHAR(20) NOT NULL,
    `descripcion` VARCHAR(155) NULL,
    `precio` INTEGER NOT NULL,
    `imagen_url` VARCHAR(255) NULL,
    `activo` BOOLEAN NOT NULL DEFAULT true,

    PRIMARY KEY (`cod_producto`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `ventas` (
    `cod_venta` INTEGER NOT NULL AUTO_INCREMENT,
    `cod_usuario` INTEGER NOT NULL,
    `fecha` DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
    `tipo_pago` VARCHAR(20) NOT NULL,
    `rut_cliente` VARCHAR(12) NOT NULL,
    `monto_total` INTEGER NOT NULL,
    `fiado` BOOLEAN NOT NULL DEFAULT false,

    PRIMARY KEY (`cod_venta`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `detalle_venta` (
    `cod_producto` INTEGER NOT NULL,
    `cod_venta` INTEGER NOT NULL,
    `cantidad` INTEGER NOT NULL,
    `precio_unitario` INTEGER NOT NULL,

    PRIMARY KEY (`cod_producto`, `cod_venta`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `abono` (
    `cod_abono` INTEGER NOT NULL AUTO_INCREMENT,
    `fecha` DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
    `rut_cliente` VARCHAR(12) NOT NULL,
    `monto` INTEGER NOT NULL,

    PRIMARY KEY (`cod_abono`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- AddForeignKey
ALTER TABLE `ventas` ADD CONSTRAINT `ventas_cod_usuario_fkey` FOREIGN KEY (`cod_usuario`) REFERENCES `usuarios`(`cod_usuario`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `ventas` ADD CONSTRAINT `ventas_rut_cliente_fkey` FOREIGN KEY (`rut_cliente`) REFERENCES `clientes_fiados`(`rut_cliente`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `detalle_venta` ADD CONSTRAINT `detalle_venta_cod_producto_fkey` FOREIGN KEY (`cod_producto`) REFERENCES `productos`(`cod_producto`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `detalle_venta` ADD CONSTRAINT `detalle_venta_cod_venta_fkey` FOREIGN KEY (`cod_venta`) REFERENCES `ventas`(`cod_venta`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `abono` ADD CONSTRAINT `abono_rut_cliente_fkey` FOREIGN KEY (`rut_cliente`) REFERENCES `clientes_fiados`(`rut_cliente`) ON DELETE RESTRICT ON UPDATE CASCADE;
