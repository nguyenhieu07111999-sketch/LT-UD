using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations;

public partial class Ean13ProductBarcodes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Only replace unchanged sample codes; preserve user-edited product barcodes.
        migrationBuilder.Sql("""
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=1 AND Barcode=N'AL0001') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>1 AND Barcode=N'2000000000015') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000015' WHERE ProductId=1 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0001' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=2 AND Barcode=N'AL0002') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>2 AND Barcode=N'2000000000022') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000022' WHERE ProductId=2 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0002' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=3 AND Barcode=N'AL0003') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>3 AND Barcode=N'2000000000039') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000039' WHERE ProductId=3 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0003' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=4 AND Barcode=N'AL0004') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>4 AND Barcode=N'2000000000046') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000046' WHERE ProductId=4 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0004' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=5 AND Barcode=N'AL0005') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>5 AND Barcode=N'2000000000053') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000053' WHERE ProductId=5 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0005' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=6 AND Barcode=N'AL0006') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>6 AND Barcode=N'2000000000060') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000060' WHERE ProductId=6 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0006' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=7 AND Barcode=N'AL0007') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>7 AND Barcode=N'2000000000077') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000077' WHERE ProductId=7 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0007' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=8 AND Barcode=N'AL0008') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>8 AND Barcode=N'2000000000084') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000084' WHERE ProductId=8 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0008' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=9 AND Barcode=N'AL0009') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>9 AND Barcode=N'2000000000091') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000091' WHERE ProductId=9 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0009' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=10 AND Barcode=N'AL0010') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>10 AND Barcode=N'2000000000107') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000107' WHERE ProductId=10 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0010' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=11 AND Barcode=N'AL0011') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>11 AND Barcode=N'2000000000114') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000114' WHERE ProductId=11 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0011' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=12 AND Barcode=N'AL0012') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>12 AND Barcode=N'2000000000121') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000121' WHERE ProductId=12 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0012' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=13 AND Barcode=N'AL0013') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>13 AND Barcode=N'2000000000138') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000138' WHERE ProductId=13 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0013' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=14 AND Barcode=N'AL0014') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>14 AND Barcode=N'2000000000145') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000145' WHERE ProductId=14 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0014' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=15 AND Barcode=N'AL0015') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>15 AND Barcode=N'2000000000152') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'2000000000152' WHERE ProductId=15 AND Barcode COLLATE Latin1_General_100_BIN2=N'AL0015' COLLATE Latin1_General_100_BIN2;
""");
        migrationBuilder.CreateIndex(name: "IX_Products_Barcode", table: "Products", column: "Barcode", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Products_Barcode", table: "Products");
        migrationBuilder.Sql("""
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=1 AND Barcode=N'2000000000015') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>1 AND Barcode=N'AL0001') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0001' WHERE ProductId=1 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000015' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=2 AND Barcode=N'2000000000022') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>2 AND Barcode=N'AL0002') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0002' WHERE ProductId=2 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000022' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=3 AND Barcode=N'2000000000039') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>3 AND Barcode=N'AL0003') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0003' WHERE ProductId=3 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000039' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=4 AND Barcode=N'2000000000046') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>4 AND Barcode=N'AL0004') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0004' WHERE ProductId=4 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000046' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=5 AND Barcode=N'2000000000053') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>5 AND Barcode=N'AL0005') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0005' WHERE ProductId=5 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000053' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=6 AND Barcode=N'2000000000060') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>6 AND Barcode=N'AL0006') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0006' WHERE ProductId=6 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000060' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=7 AND Barcode=N'2000000000077') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>7 AND Barcode=N'AL0007') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0007' WHERE ProductId=7 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000077' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=8 AND Barcode=N'2000000000084') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>8 AND Barcode=N'AL0008') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0008' WHERE ProductId=8 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000084' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=9 AND Barcode=N'2000000000091') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>9 AND Barcode=N'AL0009') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0009' WHERE ProductId=9 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000091' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=10 AND Barcode=N'2000000000107') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>10 AND Barcode=N'AL0010') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0010' WHERE ProductId=10 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000107' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=11 AND Barcode=N'2000000000114') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>11 AND Barcode=N'AL0011') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0011' WHERE ProductId=11 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000114' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=12 AND Barcode=N'2000000000121') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>12 AND Barcode=N'AL0012') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0012' WHERE ProductId=12 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000121' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=13 AND Barcode=N'2000000000138') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>13 AND Barcode=N'AL0013') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0013' WHERE ProductId=13 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000138' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=14 AND Barcode=N'2000000000145') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>14 AND Barcode=N'AL0014') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0014' WHERE ProductId=14 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000145' COLLATE Latin1_General_100_BIN2;
IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId=15 AND Barcode=N'2000000000152') AND EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId<>15 AND Barcode=N'AL0015') THROW 50001, 'Duplicate product barcode', 1;
UPDATE dbo.Products SET Barcode=N'AL0015' WHERE ProductId=15 AND Barcode COLLATE Latin1_General_100_BIN2=N'2000000000152' COLLATE Latin1_General_100_BIN2;
""");
    }
}
