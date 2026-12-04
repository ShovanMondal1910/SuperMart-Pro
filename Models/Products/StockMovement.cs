using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents an immutable inventory ledger entry for every stock change
    /// (receiving, POS sale, return, transfer, cycle count, adjustment, or write-off).
    /// Links operational actions from InventoryStaff/Cashiers to Accountant COGS auditing.
    /// </summary>
    public class StockMovement
    {
        private string _movementID = string.Empty;
        private string _productID = string.Empty;
        private string _branchID = string.Empty;
        private string _batchID = string.Empty;
        private string _movementType = "StockAdjustment";
        private decimal _quantityDelta;
        private decimal _balanceBefore;
        private decimal _balanceAfter;
        private decimal _unitCostPrice;
        private decimal _totalValueDelta;
        private string _referenceNumber = string.Empty;
        private string _reason = string.Empty;
        private string _performedByUserID = string.Empty;
        private string _approvedByUserID = string.Empty;
        private DateTime _movementAt;
        private string _notes = string.Empty;

        public StockMovement()
        {
            _movementAt = DateTime.Now;
        }

        public StockMovement(
            string movementID,
            string productID,
            string branchID,
            string movementType,
            decimal quantityDelta,
            decimal balanceBefore,
            decimal balanceAfter,
            decimal unitCostPrice = 0m,
            string batchID = "",
            string referenceNumber = "",
            string reason = "",
            string performedByUserID = "",
            string approvedByUserID = "",
            DateTime? movementAt = null,
            string notes = "")
        {
            _movementID = movementID ?? string.Empty;
            _productID = productID ?? string.Empty;
            _branchID = branchID ?? string.Empty;
            _batchID = batchID ?? string.Empty;
            MovementType = movementType;
            _quantityDelta = quantityDelta;
            BalanceBefore = balanceBefore;
            BalanceAfter = balanceAfter;
            UnitCostPrice = unitCostPrice;
            _totalValueDelta = Math.Round(quantityDelta * _unitCostPrice, 2, MidpointRounding.AwayFromZero);
            _referenceNumber = referenceNumber ?? string.Empty;
            _reason = reason ?? string.Empty;
            _performedByUserID = performedByUserID ?? string.Empty;
            _approvedByUserID = approvedByUserID ?? string.Empty;
            _movementAt = movementAt ?? DateTime.Now;
            _notes = notes ?? string.Empty;
        }

        public string MovementID
        {
            get => _movementID;
            set => _movementID = value ?? string.Empty;
        }

        public string ProductID
        {
            get => _productID;
            set => _productID = value ?? string.Empty;
        }

        public string BranchID
        {
            get => _branchID;
            set => _branchID = value ?? string.Empty;
        }

        public string BatchID
        {
            get => _batchID;
            set => _batchID = value ?? string.Empty;
        }

        public string MovementType
        {
            get => _movementType;
            set => _movementType = string.IsNullOrWhiteSpace(value) ? "StockAdjustment" : value.Trim();
        }

        public decimal QuantityDelta
        {
            get => _quantityDelta;
            set
            {
                _quantityDelta = value;
                _totalValueDelta = Math.Round(_quantityDelta * _unitCostPrice, 2, MidpointRounding.AwayFromZero);
            }
        }

        public decimal BalanceBefore
        {
            get => _balanceBefore;
            set => _balanceBefore = value < 0m ? 0m : value;
        }

        public decimal BalanceAfter
        {
            get => _balanceAfter;
            set => _balanceAfter = value < 0m ? 0m : value;
        }

        public decimal UnitCostPrice
        {
            get => _unitCostPrice;
            set
            {
                _unitCostPrice = value < 0m ? 0m : value;
                _totalValueDelta = Math.Round(_quantityDelta * _unitCostPrice, 2, MidpointRounding.AwayFromZero);
            }
        }

        public decimal TotalValueDelta
        {
            get => _totalValueDelta;
            set => _totalValueDelta = value;
        }

        public string ReferenceNumber
        {
            get => _referenceNumber;
            set => _referenceNumber = value ?? string.Empty;
        }

        public string Reason
        {
            get => _reason;
            set => _reason = value ?? string.Empty;
        }

        public string PerformedByUserID
        {
            get => _performedByUserID;
            set => _performedByUserID = value ?? string.Empty;
        }

        public string ApprovedByUserID
        {
            get => _approvedByUserID;
            set => _approvedByUserID = value ?? string.Empty;
        }

        public DateTime MovementAt
        {
            get => _movementAt;
            set => _movementAt = value;
        }

        public string Notes
        {
            get => _notes;
            set => _notes = value ?? string.Empty;
        }
    }
}
