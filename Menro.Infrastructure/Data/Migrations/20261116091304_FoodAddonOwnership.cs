using Microsoft.EntityFrameworkCore.Migrations;

namespace Menro.Infrastructure.Data.Migrations;

public partial class FoodAddonOwnership : Migration
{
    // Upgrade an existing database matching the pre-refactor EF model.
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey("FK_FoodAddons_FoodVariants_FoodVariantId", "FoodAddons");
        migrationBuilder.AlterColumn<int>("FoodVariantId", "FoodAddons", nullable: true, oldClrType: typeof(int), oldType: "int");
        migrationBuilder.AddColumn<int>("FoodId", "FoodAddons", nullable: true);
        migrationBuilder.CreateIndex("IX_FoodAddons_FoodId", "FoodAddons", "FoodId");
        migrationBuilder.AddForeignKey("FK_FoodAddons_Foods_FoodId", "FoodAddons", "FoodId", "Foods", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey("FK_FoodAddons_FoodVariants_FoodVariantId", "FoodAddons", "FoodVariantId", "FoodVariants", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddCheckConstraint("CK_FoodAddon_Owner", "FoodAddons", "([FoodId] IS NOT NULL AND [FoodVariantId] IS NULL) OR ([FoodId] IS NULL AND [FoodVariantId] IS NOT NULL)");
        migrationBuilder.AlterColumn<int>("FoodVariantId", "CartItems", nullable: true, oldClrType: typeof(int), oldType: "int");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM FoodAddons WHERE FoodId IS NOT NULL) OR EXISTS (SELECT 1 FROM CartItems WHERE FoodVariantId IS NULL) THROW 50000, 'Cannot downgrade while food-level addons or simple cart items exist.', 1;");
        migrationBuilder.DropCheckConstraint("CK_FoodAddon_Owner", "FoodAddons");
        migrationBuilder.DropForeignKey("FK_FoodAddons_Foods_FoodId", "FoodAddons");
        migrationBuilder.DropForeignKey("FK_FoodAddons_FoodVariants_FoodVariantId", "FoodAddons");
        migrationBuilder.DropIndex("IX_FoodAddons_FoodId", "FoodAddons");
        migrationBuilder.DropColumn("FoodId", "FoodAddons");
        migrationBuilder.AlterColumn<int>("FoodVariantId", "FoodAddons", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
        migrationBuilder.AddForeignKey("FK_FoodAddons_FoodVariants_FoodVariantId", "FoodAddons", "FoodVariantId", "FoodVariants", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
        migrationBuilder.AlterColumn<int>("FoodVariantId", "CartItems", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
    }
}
