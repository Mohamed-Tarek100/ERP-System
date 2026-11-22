using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Jobs
{
    public class PurchaseOrderJobs(
        IAppDbContext context,
        IPurchaseOrderPdfGenerator orderPdfGenerator,
        IEmailNotification emailNotification,
        IEmailBodyBuilder emailBodyBuilder,
        ILogger<PurchaseOrderJobs>logger)
    {
        private readonly IAppDbContext _context = context;
        private readonly IPurchaseOrderPdfGenerator _orderPdfGenerator = orderPdfGenerator;
        private readonly IEmailNotification _emailNotification = emailNotification;
        private readonly IEmailBodyBuilder _emailBodyBuilder = emailBodyBuilder;
        private readonly ILogger<PurchaseOrderJobs> _logger = logger;

        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-US");

        public async Task ExecuteAsync(Guid PurchaseOrderId ,CancellationToken cancellationToken)
        {
            var order = await _context.PurchaseOrder.AsNoTracking()
                .Include(x=>x.Supplier)
                .Include(x=>x.Lines)
                .ThenInclude(x=>x.Product)
                .FirstOrDefaultAsync(x => x.Id == PurchaseOrderId, cancellationToken);

            if(order is null)
            {
                _logger.LogWarning("PurchaseOrder_{Id} not found, email skipped", PurchaseOrderId);
                return;
            }

            if (order.Supplier is null || string.IsNullOrWhiteSpace(order.Supplier.Email))
            {
                _logger.LogWarning("Supplier of PurchaseOrder_{Id} has no email, email skipped", PurchaseOrderId);
                return;
            }

            var pdfBytes = _orderPdfGenerator.Generate(order);

            var shortId = order.Id.ToString("N")[..8].ToUpperInvariant();

            var toName = string.IsNullOrWhiteSpace(order.Supplier.ContactName)
               ? order.Supplier.CompanyName
               : order.Supplier.ContactName;

            var templateModel = new Dictionary<string, string>
            {
                ["{{ToName}}"] = WebUtility.HtmlEncode(toName),

                ["{{OrderId}}"] = shortId,

                ["{{OrderDate}}"] = order.OrderDate
        .ToString("dd MMM yyyy", Culture),

                ["{{ExpectedDelivery}}"] = order.ExpectedDelivery
        .ToString("dd MMM yyyy", Culture),

                ["{{Total}}"] = order.Total.ToString("N2", Culture)
            };

            var body = _emailBodyBuilder.GenerateEmailBody("PurchaseOrderEmail", templateModel);

            await _emailNotification
                .SendEmailWithAttachmentsAsync(order.Supplier.Email, $"New Purchase Order PO #{shortId}"
                , body, [new Common.Models.EmailAttachment($"PO-{shortId}.pdf", pdfBytes, "application/pdf")], cancellationToken);

            _logger.LogInformation("Purchase order email sent for PurchaseOrder_{Id}", PurchaseOrderId);
        }

    }


}