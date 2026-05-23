using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace XSports.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaDeleteCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_Movimentacoes_Produtos') > 0,
    'ALTER TABLE `Movimentacoes` DROP FOREIGN KEY `FK_Movimentacoes_Produtos`',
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

            migrationBuilder.Sql(@"
ALTER TABLE `Movimentacoes`
ADD CONSTRAINT `FK_Movimentacoes_Produtos`
FOREIGN KEY (`IdProduto`) REFERENCES `Produtos` (`IdProduto`) ON DELETE CASCADE;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET @sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_Movimentacoes_Produtos') > 0,
    'ALTER TABLE `Movimentacoes` DROP FOREIGN KEY `FK_Movimentacoes_Produtos`',
    'SELECT 1');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
");

            migrationBuilder.Sql(@"
ALTER TABLE `Movimentacoes`
ADD CONSTRAINT `FK_Movimentacoes_Produtos`
FOREIGN KEY (`IdProduto`) REFERENCES `Produtos` (`IdProduto`);
");
        }
    }
}
