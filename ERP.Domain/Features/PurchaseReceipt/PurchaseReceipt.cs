using ERP.Domain.Common;
using ERP.Domain.Features.PurchaseReceipt.Enums;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseReceipt
{
    public class PurchaseReceipt :AuditableEntity
    {
        public string ReceiptNumber { get; private set; } = null!;
        public Guid PurchaseOrderId { get; private set; }

        public DateTimeOffset ReceiptDate { get; private set; }

        public PurchaseReceiptStatus Status { get; private set; }

        public string? Notes { get; private set; }

        public decimal TotalAmount { get; private set; }

        private readonly List<PurchaseReceiptLine> _lines = [];

        public IReadOnlyCollection<PurchaseReceiptLine> Lines
            => _lines.AsReadOnly();

        private PurchaseReceipt()
        {
            
        }

        private PurchaseReceipt(Guid id,string receiptNumber,Guid purchaseOrderId,DateTimeOffset receiptDate,string? notes):base(id)
        {
            ReceiptNumber = receiptNumber;
            PurchaseOrderId = purchaseOrderId;
            ReceiptDate = receiptDate;
            Notes = notes;
            Status = PurchaseReceiptStatus.Draft;

        }


        public static Result<PurchaseReceipt> Create(
       Guid id,
       string receiptNumber,
       Guid purchaseOrderId,
       DateTimeOffset receiptDate,
       string? notes = null)
        {
            if (id == Guid.Empty)
                return PurchaseReceiptError.IdRequired;

            if (string.IsNullOrWhiteSpace(receiptNumber))
                return PurchaseReceiptError.ReceiptNumberRequired;

            if (purchaseOrderId == Guid.Empty)
                return PurchaseReceiptError.PurchaseOrderIdRequired;

            if (receiptDate == default)
                return PurchaseReceiptError.ReceiptDateRequired;

            return new PurchaseReceipt(
                id,
                receiptNumber.Trim(),
                purchaseOrderId,
                receiptDate,
                notes);
        }

        public Result<Updated> AddLine(PurchaseReceiptLine line)
        {
            if (Status != PurchaseReceiptStatus.Draft)
                return PurchaseReceiptError.CannotModifyConfirmedReceipt;

            if (line is null)
                return PurchaseReceiptError.InvalidLine;

            if (_lines.Any(x => x.PurchaseOrderLineNumber == line.PurchaseOrderLineNumber))
            {
                return PurchaseReceiptError.DuplicatePurchaseOrderLine;
            }

            _lines.Add(line);

            RecalculateTotal();

            return Result.Result.Updated;
        }

        public Result<Updated> Confirm()
        {
            if (Status != PurchaseReceiptStatus.Draft)
                return PurchaseReceiptError.ReceiptAlreadyConfirmed;

            if (_lines.Count == 0)
                return PurchaseReceiptError.ReceiptMustHaveLines;

            Status = PurchaseReceiptStatus.Confirmed;

            return Result.Result.Updated;
        }

        private void RecalculateTotal()
        {
            TotalAmount = _lines.Sum(x => x.LineTotal);
        }

    }
}
