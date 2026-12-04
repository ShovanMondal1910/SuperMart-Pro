using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SuperMart_Pro.Controllers
{
    public static class InventoryController
    {
        private static bool _tablesEnsured;

        public static readonly IReadOnlyList<string> AllowedMovementTypes = new[]
        {
            "PurchaseReceive", "POSSale", "CustomerReturn",
            "TransferOut", "TransferIn", "StockAdjustment",
            "DamagedWriteOff", "ExpiredWriteOff", "CycleCount"
        };

        public static void EnsureTablesCreated()
        {
            if (_tablesEnsured) return;

            ProductController.EnsureTablesCreated();
            BranchController.EnsureTableCreated();
            UserController.EnsureTableCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""BranchProductInventory"" (
                        ""BranchInventoryID""          VARCHAR(50)   PRIMARY KEY,
                        ""BranchID""                   VARCHAR(50)   NOT NULL REFERENCES ""Branches"" (""BranchID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""ProductID""                  VARCHAR(50)   NOT NULL REFERENCES ""Products"" (""ProductID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""StockQuantity""              NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""ReservedQuantity""           NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""DamagedQuantity""            NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""BranchReorderLevel""         NUMERIC(14,3) NULL,
                        ""BranchMaxStockLevel""        NUMERIC(14,3) NULL,
                        ""BranchSellingPriceOverride"" NUMERIC(14,2) NULL,
                        ""AisleLocation""              VARCHAR(60)   NULL,
                        ""BinCode""                    VARCHAR(60)   NULL,
                        ""IsAvailableInBranch""        BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""LastRestockedAt""            TIMESTAMP     NULL,
                        ""LastCountedAt""              TIMESTAMP     NULL,
                        ""LastSoldAt""                 TIMESTAMP     NULL,
                        ""CreatedBy""                  VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""CreatedAt""                  TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""                  VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedAt""                  TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        CONSTRAINT ""UQ_BranchProductInventory_Branch_Product"" UNIQUE (""BranchID"", ""ProductID"")
                    );

                    CREATE TABLE IF NOT EXISTS ""ProductBatches"" (
                        ""BatchID""                VARCHAR(50)   PRIMARY KEY,
                        ""ProductID""              VARCHAR(50)   NOT NULL REFERENCES ""Products"" (""ProductID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""BranchID""               VARCHAR(50)   NOT NULL REFERENCES ""Branches"" (""BranchID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""AssignedWarehouseCode""  VARCHAR(50)   NULL,
                        ""BatchNumber""            VARCHAR(80)   NOT NULL,
                        ""SupplierID""             VARCHAR(50)   NULL,
                        ""PurchaseOrderReference"" VARCHAR(80)   NULL,
                        ""ManufactureDate""        DATE          NULL,
                        ""ExpiryDate""             DATE          NULL,
                        ""InitialQuantity""        NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""QuantityRemaining""      NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""UnitCostPrice""          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""BatchStatus""            VARCHAR(30)   NOT NULL DEFAULT 'Active',
                        ""Notes""                  TEXT          NULL,
                        ""ReceivedByUserID""       VARCHAR(50)   NULL REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""ReceivedAt""             TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""              VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedAt""              TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS ""StockMovements"" (
                        ""MovementID""        VARCHAR(50)   PRIMARY KEY,
                        ""ProductID""         VARCHAR(50)   NOT NULL REFERENCES ""Products"" (""ProductID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""BranchID""          VARCHAR(50)   NOT NULL REFERENCES ""Branches"" (""BranchID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""BatchID""           VARCHAR(50)   NULL REFERENCES ""ProductBatches"" (""BatchID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""MovementType""      VARCHAR(40)   NOT NULL,
                        ""QuantityDelta""     NUMERIC(14,3) NOT NULL,
                        ""BalanceBefore""     NUMERIC(14,3) NOT NULL,
                        ""BalanceAfter""      NUMERIC(14,3) NOT NULL,
                        ""UnitCostPrice""     NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""TotalValueDelta""   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""ReferenceNumber""   VARCHAR(80)   NULL,
                        ""Reason""            VARCHAR(200)  NULL,
                        ""PerformedByUserID"" VARCHAR(50)   NULL REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""ApprovedByUserID""  VARCHAR(50)   NULL REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""MovementAt""        TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""Notes""             TEXT          NULL
                    );";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                _tablesEnsured = true;
            }
            catch
            {
            }
        }

        public static List<BranchProductInventory> GetBranchInventory(string? branchID = null, string? productID = null)
        {
            var list = new List<BranchProductInventory>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var filters = new List<string>();
                if (!string.IsNullOrWhiteSpace(branchID)) filters.Add(@"LOWER(""BranchID"") = LOWER(@bid)");
                if (!string.IsNullOrWhiteSpace(productID)) filters.Add(@"LOWER(""ProductID"") = LOWER(@pid)");
                string where = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : string.Empty;

                string query = $@"
                    SELECT ""BranchInventoryID"", ""BranchID"", ""ProductID"",
                           ""StockQuantity"", ""ReservedQuantity"", ""DamagedQuantity"",
                           ""BranchReorderLevel"", ""BranchMaxStockLevel"", ""BranchSellingPriceOverride"",
                           COALESCE(""AisleLocation"", ''), COALESCE(""BinCode"", ''), ""IsAvailableInBranch"",
                           ""LastRestockedAt"", ""LastCountedAt"", ""LastSoldAt"",
                           ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""
                    FROM ""BranchProductInventory""
                    {where}
                    ORDER BY ""BranchID"" ASC, ""ProductID"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(branchID)) cmd.Parameters.AddWithValue("@bid", branchID.Trim());
                if (!string.IsNullOrWhiteSpace(productID)) cmd.Parameters.AddWithValue("@pid", productID.Trim());

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new BranchProductInventory(
                        branchInventoryID: r.GetString(0),
                        branchID: r.GetString(1),
                        productID: r.GetString(2),
                        stockQuantity: r.GetDecimal(3),
                        reservedQuantity: r.GetDecimal(4),
                        damagedQuantity: r.GetDecimal(5),
                        branchReorderLevel: r.IsDBNull(6) ? null : r.GetDecimal(6),
                        branchMaxStockLevel: r.IsDBNull(7) ? null : r.GetDecimal(7),
                        branchSellingPriceOverride: r.IsDBNull(8) ? null : r.GetDecimal(8),
                        aisleLocation: r.GetString(9),
                        binCode: r.GetString(10),
                        isAvailableInBranch: r.GetBoolean(11),
                        lastRestockedAt: r.IsDBNull(12) ? null : r.GetDateTime(12),
                        lastCountedAt: r.IsDBNull(13) ? null : r.GetDateTime(13),
                        lastSoldAt: r.IsDBNull(14) ? null : r.GetDateTime(14),
                        createdBy: r.GetString(15),
                        createdAt: r.GetDateTime(16),
                        updatedBy: r.GetString(17),
                        updatedAt: r.GetDateTime(18)));
                }
            }
            catch
            {
            }

            return list;
        }

        public static bool UpsertBranchInventorySettings(BranchProductInventory inv, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (inv == null || string.IsNullOrWhiteSpace(inv.BranchID) || string.IsNullOrWhiteSpace(inv.ProductID))
            {
                errorMessage = "Branch ID and Product ID are required.";
                return false;
            }

            if (inv.BranchSellingPriceOverride.HasValue && inv.BranchSellingPriceOverride.Value < 0m)
            {
                errorMessage = "Branch selling price override cannot be negative.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string id = string.IsNullOrWhiteSpace(inv.BranchInventoryID)
                    ? BranchProductInventoryIDGenarator.GenerateBranchInventoryID()
                    : inv.BranchInventoryID.Trim().ToUpperInvariant();
                string actor = string.IsNullOrWhiteSpace(inv.UpdatedBy) ? "System" : inv.UpdatedBy.Trim();

                const string query = @"
                    INSERT INTO ""BranchProductInventory"" (
                        ""BranchInventoryID"", ""BranchID"", ""ProductID"",
                        ""StockQuantity"", ""ReservedQuantity"", ""DamagedQuantity"",
                        ""BranchReorderLevel"", ""BranchMaxStockLevel"", ""BranchSellingPriceOverride"",
                        ""AisleLocation"", ""BinCode"", ""IsAvailableInBranch"", ""CreatedBy"", ""UpdatedBy""
                    ) VALUES (
                        @BranchInventoryID, @BranchID, @ProductID,
                        @StockQuantity, @ReservedQuantity, @DamagedQuantity,
                        @BranchReorderLevel, @BranchMaxStockLevel, @BranchSellingPriceOverride,
                        @AisleLocation, @BinCode, @IsAvailableInBranch, @Actor, @Actor
                    )
                    ON CONFLICT (""BranchID"", ""ProductID"") DO UPDATE SET
                        ""BranchReorderLevel"" = EXCLUDED.""BranchReorderLevel"",
                        ""BranchMaxStockLevel"" = EXCLUDED.""BranchMaxStockLevel"",
                        ""BranchSellingPriceOverride"" = EXCLUDED.""BranchSellingPriceOverride"",
                        ""AisleLocation"" = EXCLUDED.""AisleLocation"",
                        ""BinCode"" = EXCLUDED.""BinCode"",
                        ""IsAvailableInBranch"" = EXCLUDED.""IsAvailableInBranch"",
                        ""UpdatedBy"" = EXCLUDED.""UpdatedBy"",
                        ""UpdatedAt"" = CURRENT_TIMESTAMP;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BranchInventoryID", id);
                cmd.Parameters.AddWithValue("@BranchID", inv.BranchID.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@ProductID", inv.ProductID.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@StockQuantity", inv.StockQuantity);
                cmd.Parameters.AddWithValue("@ReservedQuantity", inv.ReservedQuantity);
                cmd.Parameters.AddWithValue("@DamagedQuantity", inv.DamagedQuantity);
                cmd.Parameters.AddWithValue("@BranchReorderLevel", inv.BranchReorderLevel.HasValue ? inv.BranchReorderLevel.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchMaxStockLevel", inv.BranchMaxStockLevel.HasValue ? inv.BranchMaxStockLevel.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchSellingPriceOverride", inv.BranchSellingPriceOverride.HasValue ? inv.BranchSellingPriceOverride.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@AisleLocation", UserController.DbNullIfWhiteSpace(inv.AisleLocation));
                cmd.Parameters.AddWithValue("@BinCode", UserController.DbNullIfWhiteSpace(inv.BinCode));
                cmd.Parameters.AddWithValue("@IsAvailableInBranch", inv.IsAvailableInBranch);
                cmd.Parameters.AddWithValue("@Actor", actor);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool ReceiveStockBatch(ProductBatch batch, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (batch == null || string.IsNullOrWhiteSpace(batch.ProductID) || string.IsNullOrWhiteSpace(batch.BranchID))
            {
                errorMessage = "Product ID and Branch ID are required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(batch.BatchNumber))
            {
                errorMessage = "Batch Number is required.";
                return false;
            }

            if (batch.InitialQuantity <= 0m)
            {
                errorMessage = "Received quantity must be greater than zero.";
                return false;
            }

            if (batch.ManufactureDate.HasValue && batch.ExpiryDate.HasValue && batch.ExpiryDate.Value.Date < batch.ManufactureDate.Value.Date)
            {
                errorMessage = "Expiry date cannot be earlier than manufacture date.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string productId = batch.ProductID.Trim().ToUpperInvariant();
                string branchId = batch.BranchID.Trim().ToUpperInvariant();
                string batchId = string.IsNullOrWhiteSpace(batch.BatchID)
                    ? ProductBatchIDGenarator.GenerateBatchID()
                    : batch.BatchID.Trim().ToUpperInvariant();
                string actor = string.IsNullOrWhiteSpace(batch.ReceivedByUserID) ? "System" : batch.ReceivedByUserID.Trim().ToUpperInvariant();

                decimal currentTotalStock = 0m;
                decimal currentAvgCost = 0m;
                const string prodCostQuery = @"
                    SELECT
                        COALESCE((SELECT SUM(""StockQuantity"") FROM ""BranchProductInventory"" WHERE LOWER(""ProductID"") = LOWER(@pid)), 0),
                        ""AverageCostPrice""
                    FROM ""Products""
                    WHERE LOWER(""ProductID"") = LOWER(@pid)
                    FOR UPDATE;";
                using (var pcCmd = new NpgsqlCommand(prodCostQuery, conn, tx))
                {
                    pcCmd.Parameters.AddWithValue("@pid", productId);
                    using var r = pcCmd.ExecuteReader();
                    if (!r.Read())
                    {
                        tx.Rollback();
                        errorMessage = "Product not found.";
                        return false;
                    }
                    currentTotalStock = r.GetDecimal(0);
                    currentAvgCost = r.GetDecimal(1);
                }

                decimal branchBefore = EnsureAndLockBranchRow(conn, tx, branchId, productId, actor);
                decimal branchAfter = branchBefore + batch.InitialQuantity;

                const string insBatchQuery = @"
                    INSERT INTO ""ProductBatches"" (
                        ""BatchID"", ""ProductID"", ""BranchID"", ""AssignedWarehouseCode"",
                        ""BatchNumber"", ""SupplierID"", ""PurchaseOrderReference"",
                        ""ManufactureDate"", ""ExpiryDate"", ""InitialQuantity"", ""QuantityRemaining"",
                        ""UnitCostPrice"", ""BatchStatus"", ""Notes"", ""ReceivedByUserID"", ""UpdatedBy""
                    ) VALUES (
                        @BatchID, @ProductID, @BranchID, @AssignedWarehouseCode,
                        @BatchNumber, @SupplierID, @PurchaseOrderReference,
                        @ManufactureDate, @ExpiryDate, @InitialQuantity, @QuantityRemaining,
                        @UnitCostPrice, 'Active', @Notes, @ReceivedByUserID, @UpdatedBy
                    );";

                using (var bCmd = new NpgsqlCommand(insBatchQuery, conn, tx))
                {
                    bCmd.Parameters.AddWithValue("@BatchID", batchId);
                    bCmd.Parameters.AddWithValue("@ProductID", productId);
                    bCmd.Parameters.AddWithValue("@BranchID", branchId);
                    bCmd.Parameters.AddWithValue("@AssignedWarehouseCode", UserController.DbNullIfWhiteSpace(batch.AssignedWarehouseCode));
                    bCmd.Parameters.AddWithValue("@BatchNumber", batch.BatchNumber.Trim());
                    bCmd.Parameters.AddWithValue("@SupplierID", UserController.DbNullIfWhiteSpace(batch.SupplierID));
                    bCmd.Parameters.AddWithValue("@PurchaseOrderReference", UserController.DbNullIfWhiteSpace(batch.PurchaseOrderReference));
                    bCmd.Parameters.AddWithValue("@ManufactureDate", batch.ManufactureDate.HasValue ? batch.ManufactureDate.Value.Date : DBNull.Value);
                    bCmd.Parameters.AddWithValue("@ExpiryDate", batch.ExpiryDate.HasValue ? batch.ExpiryDate.Value.Date : DBNull.Value);
                    bCmd.Parameters.AddWithValue("@InitialQuantity", batch.InitialQuantity);
                    bCmd.Parameters.AddWithValue("@QuantityRemaining", batch.InitialQuantity);
                    bCmd.Parameters.AddWithValue("@UnitCostPrice", batch.UnitCostPrice);
                    bCmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(batch.Notes));
                    bCmd.Parameters.AddWithValue("@ReceivedByUserID", string.IsNullOrWhiteSpace(batch.ReceivedByUserID) ? DBNull.Value : actor);
                    bCmd.Parameters.AddWithValue("@UpdatedBy", actor);
                    bCmd.ExecuteNonQuery();
                }

                const string updInvQuery = @"
                    UPDATE ""BranchProductInventory""
                    SET ""StockQuantity"" = @after,
                        ""LastRestockedAt"" = CURRENT_TIMESTAMP,
                        ""UpdatedBy"" = @actor,
                        ""UpdatedAt"" = CURRENT_TIMESTAMP
                    WHERE LOWER(""BranchID"") = LOWER(@bid) AND LOWER(""ProductID"") = LOWER(@pid);";
                using (var iCmd = new NpgsqlCommand(updInvQuery, conn, tx))
                {
                    iCmd.Parameters.AddWithValue("@after", branchAfter);
                    iCmd.Parameters.AddWithValue("@actor", actor);
                    iCmd.Parameters.AddWithValue("@bid", branchId);
                    iCmd.Parameters.AddWithValue("@pid", productId);
                    iCmd.ExecuteNonQuery();
                }

                if (batch.UnitCostPrice > 0m)
                {
                    decimal newTotalQty = currentTotalStock + batch.InitialQuantity;
                    decimal newAvgCost = newTotalQty > 0m
                        ? Math.Round(((currentTotalStock * currentAvgCost) + (batch.InitialQuantity * batch.UnitCostPrice)) / newTotalQty, 2, MidpointRounding.AwayFromZero)
                        : batch.UnitCostPrice;

                    const string updProdCostQuery = @"
                        UPDATE ""Products""
                        SET ""LastPurchaseCostPrice"" = @lastCost,
                            ""AverageCostPrice"" = @avgCost,
                            ""UpdatedBy"" = @actor,
                            ""UpdatedAt"" = CURRENT_TIMESTAMP
                        WHERE LOWER(""ProductID"") = LOWER(@pid);";
                    using var pCmd = new NpgsqlCommand(updProdCostQuery, conn, tx);
                    pCmd.Parameters.AddWithValue("@lastCost", batch.UnitCostPrice);
                    pCmd.Parameters.AddWithValue("@avgCost", newAvgCost);
                    pCmd.Parameters.AddWithValue("@actor", actor);
                    pCmd.Parameters.AddWithValue("@pid", productId);
                    pCmd.ExecuteNonQuery();
                }

                InsertMovementRow(conn, tx, new StockMovement(
                    movementID: StockMovementIDGenarator.GenerateMovementID(),
                    productID: productId,
                    branchID: branchId,
                    movementType: "PurchaseReceive",
                    quantityDelta: batch.InitialQuantity,
                    balanceBefore: branchBefore,
                    balanceAfter: branchAfter,
                    unitCostPrice: batch.UnitCostPrice,
                    batchID: batchId,
                    referenceNumber: batch.PurchaseOrderReference,
                    reason: $"Batch {batch.BatchNumber} received",
                    performedByUserID: string.IsNullOrWhiteSpace(batch.ReceivedByUserID) ? string.Empty : actor,
                    notes: batch.Notes));

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool RecordStockAdjustment(
            string productID,
            string branchID,
            decimal quantityDelta,
            string movementType,
            string reason,
            string performedByUserID,
            string approvedByUserID,
            string referenceNumber,
            out string errorMessage,
            string notes = "")
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(productID) || string.IsNullOrWhiteSpace(branchID))
            {
                errorMessage = "Product ID and Branch ID are required.";
                return false;
            }

            if (quantityDelta == 0m)
            {
                errorMessage = "Quantity adjustment cannot be zero.";
                return false;
            }

            if (!AllowedMovementTypes.Any(t => string.Equals(t, movementType, StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Stock Movement Type.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string pid = productID.Trim().ToUpperInvariant();
                string bid = branchID.Trim().ToUpperInvariant();
                string actor = string.IsNullOrWhiteSpace(performedByUserID) ? "System" : performedByUserID.Trim().ToUpperInvariant();

                decimal unitCost = 0m;
                const string costSql = @"SELECT ""AverageCostPrice"" FROM ""Products"" WHERE LOWER(""ProductID"") = LOWER(@pid);";
                using (var cCmd = new NpgsqlCommand(costSql, conn, tx))
                {
                    cCmd.Parameters.AddWithValue("@pid", pid);
                    object? val = cCmd.ExecuteScalar();
                    if (val == null || val == DBNull.Value)
                    {
                        tx.Rollback();
                        errorMessage = "Product not found.";
                        return false;
                    }
                    unitCost = Convert.ToDecimal(val);
                }

                decimal before = EnsureAndLockBranchRow(conn, tx, bid, pid, actor);
                decimal after = before + quantityDelta;
                if (after < 0m)
                {
                    tx.Rollback();
                    errorMessage = $"Insufficient branch stock. Available: {before:0.###}, Requested delta: {quantityDelta:0.###}.";
                    return false;
                }

                bool isDamaged = string.Equals(movementType, "DamagedWriteOff", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(movementType, "ExpiredWriteOff", StringComparison.OrdinalIgnoreCase);

                string updInvQuery = isDamaged
                    ? @"UPDATE ""BranchProductInventory""
                        SET ""StockQuantity"" = @after,
                            ""DamagedQuantity"" = ""DamagedQuantity"" + @damagedAdd,
                            ""UpdatedBy"" = @actor,
                            ""UpdatedAt"" = CURRENT_TIMESTAMP
                        WHERE LOWER(""BranchID"") = LOWER(@bid) AND LOWER(""ProductID"") = LOWER(@pid);"
                    : @"UPDATE ""BranchProductInventory""
                        SET ""StockQuantity"" = @after,
                            ""LastCountedAt"" = CURRENT_TIMESTAMP,
                            ""UpdatedBy"" = @actor,
                            ""UpdatedAt"" = CURRENT_TIMESTAMP
                        WHERE LOWER(""BranchID"") = LOWER(@bid) AND LOWER(""ProductID"") = LOWER(@pid);";

                using (var uCmd = new NpgsqlCommand(updInvQuery, conn, tx))
                {
                    uCmd.Parameters.AddWithValue("@after", after);
                    if (isDamaged) uCmd.Parameters.AddWithValue("@damagedAdd", Math.Abs(quantityDelta));
                    uCmd.Parameters.AddWithValue("@actor", actor);
                    uCmd.Parameters.AddWithValue("@bid", bid);
                    uCmd.Parameters.AddWithValue("@pid", pid);
                    uCmd.ExecuteNonQuery();
                }

                InsertMovementRow(conn, tx, new StockMovement(
                    movementID: StockMovementIDGenarator.GenerateMovementID(),
                    productID: pid,
                    branchID: bid,
                    movementType: movementType,
                    quantityDelta: quantityDelta,
                    balanceBefore: before,
                    balanceAfter: after,
                    unitCostPrice: unitCost,
                    referenceNumber: referenceNumber,
                    reason: reason,
                    performedByUserID: string.IsNullOrWhiteSpace(performedByUserID) ? string.Empty : actor,
                    approvedByUserID: string.IsNullOrWhiteSpace(approvedByUserID) ? string.Empty : approvedByUserID.Trim().ToUpperInvariant(),
                    notes: notes));

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static List<ProductBatch> GetBatches(string? productID = null, string? branchID = null, bool activeOnly = false)
        {
            var list = new List<ProductBatch>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var filters = new List<string>();
                if (!string.IsNullOrWhiteSpace(productID)) filters.Add(@"LOWER(""ProductID"") = LOWER(@pid)");
                if (!string.IsNullOrWhiteSpace(branchID)) filters.Add(@"LOWER(""BranchID"") = LOWER(@bid)");
                if (activeOnly) filters.Add(@"""BatchStatus"" = 'Active' AND ""QuantityRemaining"" > 0");
                string where = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : string.Empty;

                string query = $@"
                    SELECT ""BatchID"", ""ProductID"", ""BranchID"", COALESCE(""AssignedWarehouseCode"", ''),
                           ""BatchNumber"", COALESCE(""SupplierID"", ''), COALESCE(""PurchaseOrderReference"", ''),
                           ""ManufactureDate"", ""ExpiryDate"", ""InitialQuantity"", ""QuantityRemaining"",
                           ""UnitCostPrice"", ""BatchStatus"", COALESCE(""Notes"", ''),
                           COALESCE(""ReceivedByUserID"", ''), ""ReceivedAt"", ""UpdatedBy"", ""UpdatedAt""
                    FROM ""ProductBatches""
                    {where}
                    ORDER BY ""ExpiryDate"" ASC NULLS LAST, ""ReceivedAt"" DESC;";

                using var cmd = new NpgsqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(productID)) cmd.Parameters.AddWithValue("@pid", productID.Trim());
                if (!string.IsNullOrWhiteSpace(branchID)) cmd.Parameters.AddWithValue("@bid", branchID.Trim());

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new ProductBatch(
                        batchID: r.GetString(0),
                        productID: r.GetString(1),
                        branchID: r.GetString(2),
                        assignedWarehouseCode: r.GetString(3),
                        batchNumber: r.GetString(4),
                        supplierID: r.GetString(5),
                        purchaseOrderReference: r.GetString(6),
                        manufactureDate: r.IsDBNull(7) ? null : r.GetDateTime(7),
                        expiryDate: r.IsDBNull(8) ? null : r.GetDateTime(8),
                        initialQuantity: r.GetDecimal(9),
                        quantityRemaining: r.GetDecimal(10),
                        unitCostPrice: r.GetDecimal(11),
                        batchStatus: r.GetString(12),
                        notes: r.GetString(13),
                        receivedByUserID: r.GetString(14),
                        receivedAt: r.GetDateTime(15),
                        updatedBy: r.GetString(16),
                        updatedAt: r.GetDateTime(17)));
                }
            }
            catch
            {
            }

            return list;
        }

        public static List<StockMovement> GetStockMovements(string? productID = null, string? branchID = null, int limit = 200)
        {
            var list = new List<StockMovement>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var filters = new List<string>();
                if (!string.IsNullOrWhiteSpace(productID)) filters.Add(@"LOWER(""ProductID"") = LOWER(@pid)");
                if (!string.IsNullOrWhiteSpace(branchID)) filters.Add(@"LOWER(""BranchID"") = LOWER(@bid)");
                string where = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : string.Empty;

                string query = $@"
                    SELECT ""MovementID"", ""ProductID"", ""BranchID"", COALESCE(""BatchID"", ''),
                           ""MovementType"", ""QuantityDelta"", ""BalanceBefore"", ""BalanceAfter"",
                           ""UnitCostPrice"", COALESCE(""ReferenceNumber"", ''), COALESCE(""Reason"", ''),
                           COALESCE(""PerformedByUserID"", ''), COALESCE(""ApprovedByUserID"", ''),
                           ""MovementAt"", COALESCE(""Notes"", '')
                    FROM ""StockMovements""
                    {where}
                    ORDER BY ""MovementAt"" DESC
                    LIMIT @lim;";

                using var cmd = new NpgsqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(productID)) cmd.Parameters.AddWithValue("@pid", productID.Trim());
                if (!string.IsNullOrWhiteSpace(branchID)) cmd.Parameters.AddWithValue("@bid", branchID.Trim());
                cmd.Parameters.AddWithValue("@lim", Math.Clamp(limit, 1, 1000));

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new StockMovement(
                        movementID: r.GetString(0),
                        productID: r.GetString(1),
                        branchID: r.GetString(2),
                        batchID: r.GetString(3),
                        movementType: r.GetString(4),
                        quantityDelta: r.GetDecimal(5),
                        balanceBefore: r.GetDecimal(6),
                        balanceAfter: r.GetDecimal(7),
                        unitCostPrice: r.GetDecimal(8),
                        referenceNumber: r.GetString(9),
                        reason: r.GetString(10),
                        performedByUserID: r.GetString(11),
                        approvedByUserID: r.GetString(12),
                        movementAt: r.GetDateTime(13),
                        notes: r.GetString(14)));
                }
            }
            catch
            {
            }

            return list;
        }

        private static decimal EnsureAndLockBranchRow(NpgsqlConnection conn, NpgsqlTransaction tx, string branchId, string productId, string actor)
        {
            const string selectSql = @"
                SELECT ""StockQuantity""
                FROM ""BranchProductInventory""
                WHERE LOWER(""BranchID"") = LOWER(@bid) AND LOWER(""ProductID"") = LOWER(@pid)
                FOR UPDATE;";

            using (var sCmd = new NpgsqlCommand(selectSql, conn, tx))
            {
                sCmd.Parameters.AddWithValue("@bid", branchId);
                sCmd.Parameters.AddWithValue("@pid", productId);
                object? val = sCmd.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                    return Convert.ToDecimal(val);
            }

            const string insertSql = @"
                INSERT INTO ""BranchProductInventory"" (
                    ""BranchInventoryID"", ""BranchID"", ""ProductID"",
                    ""StockQuantity"", ""ReservedQuantity"", ""DamagedQuantity"",
                    ""IsAvailableInBranch"", ""CreatedBy"", ""UpdatedBy""
                ) VALUES (
                    @id, @bid, @pid, 0.000, 0.000, 0.000, TRUE, @actor, @actor
                );";

            using (var iCmd = new NpgsqlCommand(insertSql, conn, tx))
            {
                iCmd.Parameters.AddWithValue("@id", BranchProductInventoryIDGenarator.GenerateBranchInventoryID());
                iCmd.Parameters.AddWithValue("@bid", branchId);
                iCmd.Parameters.AddWithValue("@pid", productId);
                iCmd.Parameters.AddWithValue("@actor", actor);
                iCmd.ExecuteNonQuery();
            }

            return 0m;
        }

        private static void InsertMovementRow(NpgsqlConnection conn, NpgsqlTransaction tx, StockMovement m)
        {
            const string query = @"
                INSERT INTO ""StockMovements"" (
                    ""MovementID"", ""ProductID"", ""BranchID"", ""BatchID"",
                    ""MovementType"", ""QuantityDelta"", ""BalanceBefore"", ""BalanceAfter"",
                    ""UnitCostPrice"", ""TotalValueDelta"", ""ReferenceNumber"", ""Reason"",
                    ""PerformedByUserID"", ""ApprovedByUserID"", ""MovementAt"", ""Notes""
                ) VALUES (
                    @MovementID, @ProductID, @BranchID, @BatchID,
                    @MovementType, @QuantityDelta, @BalanceBefore, @BalanceAfter,
                    @UnitCostPrice, @TotalValueDelta, @ReferenceNumber, @Reason,
                    @PerformedByUserID, @ApprovedByUserID, @MovementAt, @Notes
                );";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            cmd.Parameters.AddWithValue("@MovementID", m.MovementID);
            cmd.Parameters.AddWithValue("@ProductID", m.ProductID);
            cmd.Parameters.AddWithValue("@BranchID", m.BranchID);
            cmd.Parameters.AddWithValue("@BatchID", UserController.DbNullIfWhiteSpace(m.BatchID));
            cmd.Parameters.AddWithValue("@MovementType", m.MovementType);
            cmd.Parameters.AddWithValue("@QuantityDelta", m.QuantityDelta);
            cmd.Parameters.AddWithValue("@BalanceBefore", m.BalanceBefore);
            cmd.Parameters.AddWithValue("@BalanceAfter", m.BalanceAfter);
            cmd.Parameters.AddWithValue("@UnitCostPrice", m.UnitCostPrice);
            cmd.Parameters.AddWithValue("@TotalValueDelta", m.TotalValueDelta);
            cmd.Parameters.AddWithValue("@ReferenceNumber", UserController.DbNullIfWhiteSpace(m.ReferenceNumber));
            cmd.Parameters.AddWithValue("@Reason", UserController.DbNullIfWhiteSpace(m.Reason));
            cmd.Parameters.AddWithValue("@PerformedByUserID", UserController.DbNullIfWhiteSpace(m.PerformedByUserID));
            cmd.Parameters.AddWithValue("@ApprovedByUserID", UserController.DbNullIfWhiteSpace(m.ApprovedByUserID));
            cmd.Parameters.AddWithValue("@MovementAt", m.MovementAt);
            cmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(m.Notes));
            cmd.ExecuteNonQuery();
        }

        public static List<BranchStockViewRow> GetBranchStockReport(string? branchID = null, string? keyword = null, bool lowStockOnly = false)
        {
            var list = new List<BranchStockViewRow>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var filters = new List<string>();
                if (!string.IsNullOrWhiteSpace(branchID))
                    filters.Add(@"LOWER(bi.""BranchID"") = LOWER(@bid)");
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    filters.Add(@"(p.""ProductID"" ILIKE @kw OR p.""SKU"" ILIKE @kw OR COALESCE(p.""Barcode"", '') ILIKE @kw OR p.""ProductName"" ILIKE @kw OR COALESCE(c.""CategoryName"", '') ILIKE @kw OR COALESCE(bi.""AisleLocation"", '') ILIKE @kw OR COALESCE(bi.""BinCode"", '') ILIKE @kw)");
                }
                if (lowStockOnly)
                {
                    filters.Add(@"COALESCE(bi.""BranchReorderLevel"", p.""ReorderLevel"") > 0 AND GREATEST(0.000, bi.""StockQuantity"" - bi.""ReservedQuantity"") <= COALESCE(bi.""BranchReorderLevel"", p.""ReorderLevel"")");
                }

                string where = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : string.Empty;
                string query = $@"
                    SELECT bi.""BranchInventoryID"", bi.""BranchID"", COALESCE(br.""BranchName"", bi.""BranchID""),
                           p.""ProductID"", p.""SKU"", COALESCE(p.""Barcode"", ''), p.""ProductName"",
                           COALESCE(c.""CategoryName"", ''), p.""BaseUnit"", p.""StorageType"",
                           bi.""StockQuantity"", bi.""ReservedQuantity"",
                           GREATEST(0.000, bi.""StockQuantity"" - bi.""ReservedQuantity"") AS ""AvailableForSaleQuantity"",
                           bi.""DamagedQuantity"",
                           COALESCE(bi.""BranchReorderLevel"", p.""ReorderLevel"") AS ""EffectiveReorderLevel"",
                           COALESCE(bi.""BranchSellingPriceOverride"", p.""SellingPrice"") AS ""EffectiveSellingPrice"",
                           p.""AverageCostPrice"",
                           ROUND(bi.""StockQuantity"" * p.""AverageCostPrice"", 2) AS ""StockCostValue"",
                           COALESCE(bi.""AisleLocation"", ''), COALESCE(bi.""BinCode"", ''), bi.""IsAvailableInBranch""
                    FROM ""BranchProductInventory"" bi
                    INNER JOIN ""Products"" p ON p.""ProductID"" = bi.""ProductID""
                    LEFT JOIN ""Branches"" br ON br.""BranchID"" = bi.""BranchID""
                    LEFT JOIN ""Categories"" c ON c.""CategoryID"" = p.""CategoryID""
                    {where}
                    ORDER BY
                        (CASE WHEN COALESCE(bi.""BranchReorderLevel"", p.""ReorderLevel"") > 0 AND GREATEST(0.000, bi.""StockQuantity"" - bi.""ReservedQuantity"") <= COALESCE(bi.""BranchReorderLevel"", p.""ReorderLevel"") THEN 0 ELSE 1 END) ASC,
                        br.""BranchName"" ASC,
                        p.""ProductName"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(branchID)) cmd.Parameters.AddWithValue("@bid", branchID.Trim());
                if (!string.IsNullOrWhiteSpace(keyword)) cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    decimal avail = r.GetDecimal(12);
                    decimal reorder = r.GetDecimal(14);
                    list.Add(new BranchStockViewRow
                    {
                        BranchInventoryID = r.GetString(0),
                        BranchID = r.GetString(1),
                        BranchName = r.GetString(2),
                        ProductID = r.GetString(3),
                        SKU = r.GetString(4),
                        Barcode = r.GetString(5),
                        ProductName = r.GetString(6),
                        CategoryName = r.GetString(7),
                        BaseUnit = r.GetString(8),
                        StorageType = r.GetString(9),
                        StockQuantity = r.GetDecimal(10),
                        ReservedQuantity = r.GetDecimal(11),
                        AvailableForSaleQuantity = avail,
                        DamagedQuantity = r.GetDecimal(13),
                        EffectiveReorderLevel = reorder,
                        EffectiveSellingPrice = r.GetDecimal(15),
                        AverageCostPrice = r.GetDecimal(16),
                        StockCostValue = r.GetDecimal(17),
                        AisleLocation = r.GetString(18),
                        BinCode = r.GetString(19),
                        IsAvailableInBranch = r.GetBoolean(20),
                        IsLowStock = reorder > 0m && avail <= reorder
                    });
                }
            }
            catch
            {
            }

            return list;
        }

        public static List<BatchAlertViewRow> GetBatchAlerts(string? branchID = null, int? expiringWithinDays = null, string? keyword = null, bool activeOnly = false)
        {
            var list = new List<BatchAlertViewRow>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var filters = new List<string>();
                if (!string.IsNullOrWhiteSpace(branchID))
                    filters.Add(@"LOWER(pb.""BranchID"") = LOWER(@bid)");
                if (activeOnly)
                    filters.Add(@"pb.""BatchStatus"" = 'Active' AND pb.""QuantityRemaining"" > 0");
                if (expiringWithinDays.HasValue)
                    filters.Add(@"pb.""ExpiryDate"" IS NOT NULL AND pb.""ExpiryDate"" <= (CURRENT_DATE + @days * INTERVAL '1 day')");
                if (!string.IsNullOrWhiteSpace(keyword))
                    filters.Add(@"(pb.""BatchID"" ILIKE @kw OR pb.""BatchNumber"" ILIKE @kw OR p.""ProductID"" ILIKE @kw OR p.""SKU"" ILIKE @kw OR p.""ProductName"" ILIKE @kw OR COALESCE(pb.""AssignedWarehouseCode"", '') ILIKE @kw)");

                string where = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : string.Empty;
                string query = $@"
                    SELECT pb.""BatchID"", pb.""BranchID"", COALESCE(br.""BranchName"", pb.""BranchID""),
                           pb.""ProductID"", p.""SKU"", p.""ProductName"",
                           COALESCE(pb.""AssignedWarehouseCode"", ''), pb.""BatchNumber"",
                           COALESCE(pb.""PurchaseOrderReference"", ''), pb.""ManufactureDate"", pb.""ExpiryDate"",
                           pb.""InitialQuantity"", pb.""QuantityRemaining"", pb.""UnitCostPrice"", pb.""BatchStatus""
                    FROM ""ProductBatches"" pb
                    INNER JOIN ""Products"" p ON p.""ProductID"" = pb.""ProductID""
                    LEFT JOIN ""Branches"" br ON br.""BranchID"" = pb.""BranchID""
                    {where}
                    ORDER BY pb.""ExpiryDate"" ASC NULLS LAST, pb.""ReceivedAt"" DESC;";

                using var cmd = new NpgsqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(branchID)) cmd.Parameters.AddWithValue("@bid", branchID.Trim());
                if (expiringWithinDays.HasValue) cmd.Parameters.AddWithValue("@days", expiringWithinDays.Value);
                if (!string.IsNullOrWhiteSpace(keyword)) cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    DateTime? exp = r.IsDBNull(10) ? null : r.GetDateTime(10);
                    int? daysLeft = exp.HasValue ? (exp.Value.Date - DateTime.Today).Days : null;
                    list.Add(new BatchAlertViewRow
                    {
                        BatchID = r.GetString(0),
                        BranchID = r.GetString(1),
                        BranchName = r.GetString(2),
                        ProductID = r.GetString(3),
                        SKU = r.GetString(4),
                        ProductName = r.GetString(5),
                        AssignedWarehouseCode = r.GetString(6),
                        BatchNumber = r.GetString(7),
                        PurchaseOrderReference = r.GetString(8),
                        ManufactureDate = r.IsDBNull(9) ? null : r.GetDateTime(9),
                        ExpiryDate = exp,
                        DaysUntilExpiry = daysLeft,
                        InitialQuantity = r.GetDecimal(11),
                        QuantityRemaining = r.GetDecimal(12),
                        UnitCostPrice = r.GetDecimal(13),
                        BatchStatus = r.GetString(14)
                    });
                }
            }
            catch
            {
            }

            return list;
        }

        public static bool UpdateBatchStatus(string batchID, string newStatus, string updatedBy, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(batchID))
            {
                errorMessage = "Batch ID is required.";
                return false;
            }

            string[] allowed = { "Active", "Quarantined", "Expired", "Depleted", "Recalled" };
            string? canonical = allowed.FirstOrDefault(s => string.Equals(s, newStatus?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (canonical == null)
            {
                errorMessage = "Invalid Batch Status.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string sql = @"
                    UPDATE ""ProductBatches""
                    SET ""BatchStatus"" = @status,
                        ""UpdatedBy"" = @actor,
                        ""UpdatedAt"" = CURRENT_TIMESTAMP
                    WHERE LOWER(""BatchID"") = LOWER(@id);";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@status", canonical);
                cmd.Parameters.AddWithValue("@actor", string.IsNullOrWhiteSpace(updatedBy) ? "System" : updatedBy.Trim());
                cmd.Parameters.AddWithValue("@id", batchID.Trim());
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Batch not found.";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static List<StockAuditLedgerRow> GetAuditLedger(
            string? branchID = null,
            string? movementType = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? keyword = null,
            int limit = 500)
        {
            var list = new List<StockAuditLedgerRow>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var filters = new List<string>();
                if (!string.IsNullOrWhiteSpace(branchID))
                    filters.Add(@"LOWER(m.""BranchID"") = LOWER(@bid)");
                if (!string.IsNullOrWhiteSpace(movementType))
                    filters.Add(@"LOWER(m.""MovementType"") = LOWER(@mtype)");
                if (fromDate.HasValue)
                    filters.Add(@"m.""MovementAt"" >= @fromDt");
                if (toDate.HasValue)
                    filters.Add(@"m.""MovementAt"" < @toDt");
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    filters.Add(@"(m.""MovementID"" ILIKE @kw OR p.""ProductID"" ILIKE @kw OR p.""SKU"" ILIKE @kw OR p.""ProductName"" ILIKE @kw OR COALESCE(m.""ReferenceNumber"", '') ILIKE @kw OR COALESCE(m.""Reason"", '') ILIKE @kw OR COALESCE(m.""PerformedByUserID"", '') ILIKE @kw OR COALESCE(u.""FullName"", '') ILIKE @kw)");
                }

                string where = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : string.Empty;
                string query = $@"
                    SELECT m.""MovementID"", m.""MovementAt"", m.""BranchID"", COALESCE(br.""BranchName"", m.""BranchID""),
                           m.""ProductID"", p.""SKU"", p.""ProductName"", COALESCE(m.""BatchID"", ''),
                           m.""MovementType"", m.""QuantityDelta"", m.""BalanceBefore"", m.""BalanceAfter"",
                           m.""UnitCostPrice"", m.""TotalValueDelta"", COALESCE(m.""ReferenceNumber"", ''),
                           COALESCE(m.""Reason"", ''), COALESCE(m.""PerformedByUserID"", ''),
                           COALESCE(u.""FullName"", ''), COALESCE(m.""ApprovedByUserID"", ''), COALESCE(m.""Notes"", '')
                    FROM ""StockMovements"" m
                    INNER JOIN ""Products"" p ON p.""ProductID"" = m.""ProductID""
                    LEFT JOIN ""Branches"" br ON br.""BranchID"" = m.""BranchID""
                    LEFT JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(m.""PerformedByUserID"")
                    {where}
                    ORDER BY m.""MovementAt"" DESC, m.""MovementID"" DESC
                    LIMIT @lim;";

                using var cmd = new NpgsqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(branchID)) cmd.Parameters.AddWithValue("@bid", branchID.Trim());
                if (!string.IsNullOrWhiteSpace(movementType)) cmd.Parameters.AddWithValue("@mtype", movementType.Trim());
                if (fromDate.HasValue) cmd.Parameters.AddWithValue("@fromDt", fromDate.Value.Date);
                if (toDate.HasValue) cmd.Parameters.AddWithValue("@toDt", toDate.Value.Date.AddDays(1));
                if (!string.IsNullOrWhiteSpace(keyword)) cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                cmd.Parameters.AddWithValue("@lim", Math.Clamp(limit, 1, 2000));

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new StockAuditLedgerRow
                    {
                        MovementID = r.GetString(0),
                        MovementAt = r.GetDateTime(1),
                        BranchID = r.GetString(2),
                        BranchName = r.GetString(3),
                        ProductID = r.GetString(4),
                        SKU = r.GetString(5),
                        ProductName = r.GetString(6),
                        BatchID = r.GetString(7),
                        MovementType = r.GetString(8),
                        QuantityDelta = r.GetDecimal(9),
                        BalanceBefore = r.GetDecimal(10),
                        BalanceAfter = r.GetDecimal(11),
                        UnitCostPrice = r.GetDecimal(12),
                        TotalValueDelta = r.GetDecimal(13),
                        ReferenceNumber = r.GetString(14),
                        Reason = r.GetString(15),
                        PerformedByUserID = r.GetString(16),
                        PerformedByName = r.GetString(17),
                        ApprovedByUserID = r.GetString(18),
                        Notes = r.GetString(19)
                    });
                }
            }
            catch
            {
            }

            return list;
        }
    }

    public sealed class BranchStockViewRow
    {
        public string BranchInventoryID { get; init; } = string.Empty;
        public string BranchID { get; init; } = string.Empty;
        public string BranchName { get; init; } = string.Empty;
        public string ProductID { get; init; } = string.Empty;
        public string SKU { get; init; } = string.Empty;
        public string Barcode { get; init; } = string.Empty;
        public string ProductName { get; init; } = string.Empty;
        public string CategoryName { get; init; } = string.Empty;
        public string BaseUnit { get; init; } = string.Empty;
        public string StorageType { get; init; } = string.Empty;
        public decimal StockQuantity { get; init; }
        public decimal ReservedQuantity { get; init; }
        public decimal AvailableForSaleQuantity { get; init; }
        public decimal DamagedQuantity { get; init; }
        public decimal EffectiveReorderLevel { get; init; }
        public decimal EffectiveSellingPrice { get; init; }
        public decimal AverageCostPrice { get; init; }
        public decimal StockCostValue { get; init; }
        public string AisleLocation { get; init; } = string.Empty;
        public string BinCode { get; init; } = string.Empty;
        public bool IsAvailableInBranch { get; init; }
        public bool IsLowStock { get; init; }
    }

    public sealed class BatchAlertViewRow
    {
        public string BatchID { get; init; } = string.Empty;
        public string BranchID { get; init; } = string.Empty;
        public string BranchName { get; init; } = string.Empty;
        public string ProductID { get; init; } = string.Empty;
        public string SKU { get; init; } = string.Empty;
        public string ProductName { get; init; } = string.Empty;
        public string AssignedWarehouseCode { get; init; } = string.Empty;
        public string BatchNumber { get; init; } = string.Empty;
        public string PurchaseOrderReference { get; init; } = string.Empty;
        public DateTime? ManufactureDate { get; init; }
        public DateTime? ExpiryDate { get; init; }
        public int? DaysUntilExpiry { get; init; }
        public decimal InitialQuantity { get; init; }
        public decimal QuantityRemaining { get; init; }
        public decimal UnitCostPrice { get; init; }
        public string BatchStatus { get; init; } = string.Empty;
    }

    public sealed class StockAuditLedgerRow
    {
        public string MovementID { get; init; } = string.Empty;
        public DateTime MovementAt { get; init; }
        public string BranchID { get; init; } = string.Empty;
        public string BranchName { get; init; } = string.Empty;
        public string ProductID { get; init; } = string.Empty;
        public string SKU { get; init; } = string.Empty;
        public string ProductName { get; init; } = string.Empty;
        public string BatchID { get; init; } = string.Empty;
        public string MovementType { get; init; } = string.Empty;
        public decimal QuantityDelta { get; init; }
        public decimal BalanceBefore { get; init; }
        public decimal BalanceAfter { get; init; }
        public decimal UnitCostPrice { get; init; }
        public decimal TotalValueDelta { get; init; }
        public string ReferenceNumber { get; init; } = string.Empty;
        public string Reason { get; init; } = string.Empty;
        public string PerformedByUserID { get; init; } = string.Empty;
        public string PerformedByName { get; init; } = string.Empty;
        public string ApprovedByUserID { get; init; } = string.Empty;
        public string Notes { get; init; } = string.Empty;
    }
}
