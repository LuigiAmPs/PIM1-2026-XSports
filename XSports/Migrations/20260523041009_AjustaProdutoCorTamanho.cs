using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace XSports.Migrations
{
    /// <inheritdoc />
    public partial class AjustaProdutoCorTamanho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Estoques`;");

            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Produtos' AND COLUMN_NAME = 'Cor') = 0,
    'ALTER TABLE `Produtos` ADD COLUMN `Cor` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL',
    'SELECT 1');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
");

            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Produtos' AND COLUMN_NAME = 'Quantidade') = 0,
    'ALTER TABLE `Produtos` ADD COLUMN `Quantidade` int NOT NULL DEFAULT 0',
    'SELECT 1');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
");

            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Produtos' AND COLUMN_NAME = 'Tamanho') = 0,
    'ALTER TABLE `Produtos` ADD COLUMN `Tamanho` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL',
    'SELECT 1');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
");

            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Movimentacoes' AND COLUMN_NAME = 'IdProduto') = 0,
    'ALTER TABLE `Movimentacoes` ADD COLUMN `IdProduto` int NOT NULL DEFAULT 0',
    'SELECT 1');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
");

            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Movimentacoes' AND INDEX_NAME = 'IX_Movimentacoes_IdProduto') = 0,
    'CREATE INDEX `IX_Movimentacoes_IdProduto` ON `Movimentacoes` (`IdProduto`)',
    'SELECT 1');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Estoques`;");
        }
    }
}
