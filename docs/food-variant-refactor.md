# Food, variant and addon contracts

A food without non-deleted variants uses Food.Price and Food.Addons. A food with variants uses the selected available variant and its addons. An unavailable variant never falls back to the food price. Each addon has exactly one owner, enforced by CK_FoodAddon_Owner.

Admin multipart requests preserve IDs on update. `Addons[i].Id/Name/ExtraPrice` describes food-level addons; `Variants[i].Addons[j]` retains its existing meaning. `ReplaceAddons=true` explicitly replaces food-level addons, including clearing the list. Old clients omitting both preserve existing food addons. Mode changes retire the previous mode's children through soft deletion. A variant food must contain exactly one default and cannot submit food-level addons.

Cart response VariantId/VariantName are nullable. Addon quantities apply to EACH unit of food. Quantity zero removes the specified line even if its catalog entry is unavailable. Invalid cart lines remain visible with IsAvailable=false and ValidationMessage; checkout rejects them. Pricing is recomputed on the server. Existing PUT semantics remain one row per food/variant; customization changes replace that row's addon selections.

Guest merge sums quantities only when addon configurations match. On a same-product customization conflict, the signed-in selection wins; addon quantities are never combined into an invented selection. The existing different-restaurant behavior still retains the signed-in cart.

Both order creation paths resolve the same product and addon ownership. Legacy ExtraIds means one unit of each addon. Checkout snapshots names, prices and quantities and commits order creation and cart deletion in a single SaveChanges transaction. Repeated checkout after consumption returns an empty-cart error, not a second order. Concurrent restaurant-number allocation can still return a unique-key conflict; no automatic numbering retry is introduced.

## Database upgrade

The committed migration under Menro.Infrastructure/Data/Migrations is an INCREMENTAL upgrade for an existing SQL Server database matching the pre-refactor EF model. It is not an empty-database initializer. The current EF snapshot and target-model designer are included for subsequent migrations.

Generate/review the upgrade SQL with EF Core 8 tooling:

    dotnet ef migrations script --idempotent --project Menro.Infrastructure --output upgrade.sql

Apply through the existing deployment/startup migration process. No database was migrated during development. Existing addon IDs and variant IDs are preserved. Existing default/synthetic variants are not automatically classified or deleted. Both startup registrations that create variants on restaurant-owned foods have been removed.

Downgrade intentionally fails if food-level addons or variantless cart rows exist; migrate those records explicitly before downgrading. Deploy the frontend and backend together because older clients may assume VariantId is always numeric.

## Verification

    dotnet build Menro.Web/Menro.Web.csproj -m:1
    dotnet test tests/Menro.Food.Tests -m:1

Tests cover three product modes through CartService and OrderCreationService with substituted repositories, snapshots, invalid ownership, unavailable variants, overflow, quantities and EF model nullability. These are not SQL Server integration tests. Execute the upgrade against a database copy and smoke-test admin create/edit, menu selection, cart updates, guest merge and checkout before production rollout.
