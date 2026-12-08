# Food, variant and addon contracts

A food without non-deleted variants uses Food.Price and Food.Addons. A food with variants uses the selected available variant and its addons. An unavailable variant never falls back to the food price. Each addon has exactly one owner, enforced by CK_FoodAddon_Owner.

Admin multipart requests preserve IDs on update. `Addons[i].Id/Name/ExtraPrice` describes food-level addons; `Variants[i].Addons[j]` retains its existing meaning. `ReplaceAddons=true` explicitly replaces food-level addons, including clearing the list. Old clients omitting both preserve existing food addons. Mode changes retire the previous mode's children through soft deletion. A variant food must contain exactly one default and cannot submit food-level addons.

Cart response VariantId/VariantName are nullable. Addon quantities are totals for the cart line. The line total is the food unit price times the food quantity plus the sum of each addon unit price times its own quantity. Existing active carts use the quantities already stored and shown in the addon picker. Quantity zero removes the specified line even if its catalog entry is unavailable. Invalid cart lines remain visible with IsAvailable=false and ValidationMessage; checkout rejects them. Pricing is recomputed on the server. Existing PUT semantics remain one row per food/variant; customization changes replace that row's addon selections.

Guest merge sums quantities only when addon configurations match. When configurations match, each selected addon quantity is summed independently of the food quantity. On a same-product customization conflict, the signed-in selection wins. The existing different-restaurant behavior still retains the signed-in cart.

Both order creation paths resolve the same product and addon ownership. The legacy direct-create endpoint retains its per-food ExtraIds contract. Cart checkout stores an independent addon quantity and a line total snapshot. Historical orders and legacy direct-create orders use their original unit price times food quantity. Checkout snapshots names, prices and quantities and commits order creation and cart deletion in a single SaveChanges transaction. Repeated checkout after consumption returns an empty-cart error, not a second order. Concurrent restaurant-number allocation can still return a unique-key conflict; no automatic numbering retry is introduced.

## Database upgrade

With the local EF migration history for the target SQL Server database in place, generate the incremental schema update from the repository root:

    dotnet tool restore
    dotnet ef migrations add AddOrderLineTotalSnapshot --project Menro.Infrastructure --startup-project Menro.Web --output-dir Data/Migrations

On a database already matching the rest of the model, the migration adds only the nullable `OrderItems.LineTotalSnapshot` column. Review the migration before applying it. Existing rows keep a null snapshot and their original prices.

    dotnet ef database update --project Menro.Infrastructure --startup-project Menro.Web --connection "<target SQL Server connection string>"

Apply the schema change before deploying the API and deploy the matching frontend with it. The EF migration files are developer-local and ignored by Git.

## Verification

    dotnet build Menro.Web/Menro.Web.csproj -m:1
    dotnet test tests/Menro.Food.Tests -m:1

Tests cover three product modes through CartService and OrderCreationService with substituted repositories, snapshots, invalid ownership, unavailable variants, overflow, quantities and EF model nullability. These are not SQL Server integration tests. Execute the upgrade against a database copy and smoke-test admin create/edit, menu selection, cart updates, guest merge and checkout before production rollout.
