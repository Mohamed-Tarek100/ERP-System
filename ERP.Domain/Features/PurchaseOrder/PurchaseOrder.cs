using ERP.Domain.Common;
using ERP.Domain.Features.Result;
using ERP.Domain.Features.Supplier;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseOrder
{
    public class PurchaseOrder:AuditableEntity
    {
        public DateTimeOffset OrderDate { get; private set; }

        public DateOnly ExpectedDelivery { get; private set; }

        public PurchaseOrderStatus Status { get; private set; }

       
        public decimal Total { get; private set; }


        // navigation
        public Guid SupplierId { get; private set; }

        public ERP.Domain.Features.Supplier.Supplier Supplier { get; private set; }



        private readonly List<PurchaseOrderLine> _lines = [];

        public IReadOnlyCollection<PurchaseOrderLine> Lines=> _lines.AsReadOnly();

        private PurchaseOrder()
        {
            
        }


        private PurchaseOrder(Guid id,DateTimeOffset orderdate,DateOnly expecteddelivery,PurchaseOrderStatus status,Guid supplierid):base(id)
        {
            OrderDate = orderdate;
            ExpectedDelivery = expecteddelivery;
            Status = status;
            
            SupplierId=supplierid;

        }

        public static Result<PurchaseOrder> Create(Guid id, DateTimeOffset orderdate, DateOnly expecteddelivery, PurchaseOrderStatus status, Guid supplierid)
        {
            if(id==Guid.Empty)
            {
                return PurchaseOrderError.IdRequired;
            }

            if (orderdate == default)
                return PurchaseOrderError.OrderDateRequired;

            
            if (expecteddelivery == default)
                return PurchaseOrderError.ExpectedDeliveryRequired;

            var orderDateOnly = DateOnly.FromDateTime(orderdate.UtcDateTime);
            if (expecteddelivery < orderDateOnly)
                return PurchaseOrderError.ExpectedDeliveryBeforeOrderDate;

            
            if (!Enum.IsDefined(typeof(PurchaseOrderStatus), status)||(status!=PurchaseOrderStatus.Pending))
                return PurchaseOrderError.InvalidStatus;

            
            
            
            if (supplierid == Guid.Empty)
                return PurchaseOrderError.SupplierIdRequired;

            
            return new PurchaseOrder(id, orderdate, expecteddelivery, status, supplierid);

        }
        public void AddLine(PurchaseOrderLine line)
        {
            _lines.Add(line);

            Total = _lines.Sum(x => x.LineTotal);
        }

        public void UpdateDetails(Guid supplierId,DateOnly expectedDelivery)
        {
            SupplierId = supplierId;
            ExpectedDelivery = expectedDelivery;
        }

        public void ReplaceLines(IEnumerable<PurchaseOrderLine> lines)
        {
            _lines.Clear();
            _lines.AddRange(lines);

            Total = _lines.Sum(x => x.LineTotal);
        }

        public bool TryChangeStatus(PurchaseOrderStatus newStatus)
        {
            bool canTransition = (Status, newStatus) switch
            {
                (PurchaseOrderStatus.Pending, PurchaseOrderStatus .Recieved) => true,
                (PurchaseOrderStatus.Pending, PurchaseOrderStatus.Cancelled) => true,
                _ => false
            };

            if (!canTransition)
                return false;

            Status = newStatus;
            return true;
        }


        public Result<Updated> UpdateReceivingStatus(
    int totalReceivedQuantity,
    int totalOrderedQuantity)
        {
            if (Status == PurchaseOrderStatus.Cancelled)
                return PurchaseOrderError.PurchaseOrderCancelled;

            if (totalReceivedQuantity <= 0)
            {
                Status = PurchaseOrderStatus.Pending;
            }
            else if (totalReceivedQuantity < totalOrderedQuantity)
            {
                Status = PurchaseOrderStatus.PartiallyReceived;
            }
            else if (totalReceivedQuantity == totalOrderedQuantity)
            {
                Status = PurchaseOrderStatus.Recieved;
            }
            else
            {
                return PurchaseOrderError.OverReceiving;
            }

            return Result.Result.Updated;
        }


        public Result<Updated> UpdateReceivingStatus(
    IReadOnlyDictionary<int, int> receivedQuantities)
        {
            if (Status == PurchaseOrderStatus.Cancelled)
                return PurchaseOrderError.PurchaseOrderCancelled;

            var hasReceivedAnyQuantity = false;
            var allLinesFullyReceived = true;

            foreach (var line in Lines)
            {
                var receivedQuantity = receivedQuantities.GetValueOrDefault(
                    line.LineNumber, 0);

                if (receivedQuantity > line.Quantity)
                    return PurchaseOrderError.OverReceiving;

                if (receivedQuantity > 0)
                    hasReceivedAnyQuantity = true;

                if (receivedQuantity < line.Quantity)
                    allLinesFullyReceived = false;
            }

            if (!hasReceivedAnyQuantity)
                Status = PurchaseOrderStatus.Pending;

            else if (allLinesFullyReceived)
                Status = PurchaseOrderStatus.Recieved;

            else
                Status = PurchaseOrderStatus.PartiallyReceived;

            return Result.Result.Updated;
        }

    }
}
