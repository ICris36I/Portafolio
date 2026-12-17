/*
  Warnings:

  - A unique constraint covering the columns `[nom_producto]` on the table `productos` will be added. If there are existing duplicate values, this will fail.

*/
-- DropForeignKey
ALTER TABLE `ventas` DROP FOREIGN KEY `ventas_rut_cliente_fkey`;

-- DropIndex
DROP INDEX `ventas_rut_cliente_fkey` ON `ventas`;

-- AlterTable
ALTER TABLE `productos` MODIFY `cod_producto` INTEGER NOT NULL;

-- AlterTable
ALTER TABLE `ventas` MODIFY `rut_cliente` VARCHAR(12) NULL;

-- CreateIndex
CREATE UNIQUE INDEX `productos_nom_producto_key` ON `productos`(`nom_producto`);

-- AddForeignKey
ALTER TABLE `ventas` ADD CONSTRAINT `ventas_rut_cliente_fkey` FOREIGN KEY (`rut_cliente`) REFERENCES `clientes_fiados`(`rut_cliente`) ON DELETE SET NULL ON UPDATE CASCADE;
