using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HotelBooking.API.Application.Queries.CompanyFolios;

public record GetCompanyFolioPdfQuery(int Id) : IRequest<CommandResult<byte[]>>;

public class GetCompanyFolioPdfQueryHandler
    : IRequestHandler<GetCompanyFolioPdfQuery, CommandResult<byte[]>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetCompanyFolioPdfQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<byte[]>> Handle(
        GetCompanyFolioPdfQuery request,
        CancellationToken cancellationToken)
    {
        var folio = await _context.CompanyFolios
            .AsNoTracking()
            .Include(f => f.Items.OrderBy(i => i.SortOrder))
            .Include(f => f.CreatedByUser)
            .FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

        if (folio is null)
        {
            return new CommandResult<byte[]>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Folio not found."]
            };
        }

        var settings = await _context.WebsiteSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        const string hotelName    = "Maxandrea Hotel";
        const string hotelTagline = "Have Comfort. Have Convenience.";
        const string hotelAddress = "J.R. Borja cor. Aguinaldo St., Cagayan de Oro City";
        const string hotelPhone   = "(088) 857-2244";
        const string hotelFax     = "(088) 857-4129";

        // Override with live CMS values if set
        var displayName    = !string.IsNullOrWhiteSpace(settings?.HotelName)    ? settings!.HotelName    : hotelName;
        var displayAddress = !string.IsNullOrWhiteSpace(settings?.Address)      ? settings!.Address      : hotelAddress;
        var displayPhone   = !string.IsNullOrWhiteSpace(settings?.ContactNumber)? settings!.ContactNumber: hotelPhone;

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(45);
                page.MarginVertical(35);
                page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Black));

                /* ── HEADER ── */
                page.Header().Column(col =>
                {
                    // Centered hotel name + contact block
                    col.Item().AlignCenter().Column(center =>
                    {
                        center.Item().Text(displayName)
                            .FontSize(20).Bold().FontColor(Colors.Black);
                        center.Item().Text(hotelTagline)
                            .FontSize(9).Italic().FontColor(Colors.Grey.Darken1);
                        center.Item().Text(displayAddress)
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                        center.Item().Text($"Tel: {displayPhone}  ·  Fax: {hotelFax}")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                    });

                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(4).AlignCenter().Column(title =>
                    {
                        title.Item().Text("Company / Walk-In Guest Folio")
                            .FontSize(13).Bold().LetterSpacing(1);
                        title.Item().Text(folio.FolioNumber)
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    });
                    col.Item().PaddingTop(6).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                });

                /* ── CONTENT ── */
                page.Content().PaddingTop(12).Column(col =>
                {
                    // Info grid — 2-column flat key-value pairs
                    col.Item().PaddingBottom(10).Table(info =>
                    {
                        info.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        // Row 1
                        info.Cell().Padding(2).Text(txt =>
                        {
                            txt.Span("Guest Name: ").Bold();
                            txt.Span(folio.GuestName);
                        });
                        info.Cell().Padding(2).Text(txt =>
                        {
                            txt.Span("No. of Guests: ").Bold();
                            txt.Span(folio.NumberOfGuests.ToString());
                        });

                        // Row 2
                        info.Cell().Padding(2).Text(txt =>
                        {
                            txt.Span("Company / Agency: ").Bold();
                            txt.Span(folio.CompanyName);
                        });
                        info.Cell().Padding(2).Text(txt =>
                        {
                            txt.Span("Contact No.: ").Bold();
                            txt.Span(string.IsNullOrWhiteSpace(folio.ContactNumber) ? "—" : folio.ContactNumber);
                        });

                        // Row 3 — Address (spans 2)
                        info.Cell().ColumnSpan(2).Padding(2).Text(txt =>
                        {
                            txt.Span("Address: ").Bold();
                            txt.Span(string.IsNullOrWhiteSpace(folio.Address) ? "—" : folio.Address);
                        });

                        // Row 4 — Billing Arrangement (spans 2)
                        info.Cell().ColumnSpan(2).Padding(2).Text(txt =>
                        {
                            txt.Span("Billing Arrangement: ").Bold();
                            txt.Span(string.IsNullOrWhiteSpace(folio.BillingArrangement) ? "—" : folio.BillingArrangement);
                        });

                        // Row 5 — Remarks (spans 2, only if present)
                        if (!string.IsNullOrWhiteSpace(folio.Remarks))
                        {
                            info.Cell().ColumnSpan(2).Padding(2).Text(txt =>
                            {
                                txt.Span("Remarks: ").Bold();
                                txt.Span(folio.Remarks);
                            });
                        }
                    });

                    col.Item().PaddingBottom(6).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);

                    // Items table
                    col.Item().PaddingBottom(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);   // Date
                            columns.RelativeColumn();      // Charges / Description
                            columns.ConstantColumn(95);   // Ref. No.
                            columns.ConstantColumn(85);   // Amount
                        });

                        // Header
                        table.Header(header =>
                        {
                            header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2)
                                .PaddingVertical(4).PaddingHorizontal(2)
                                .Text("Date").Bold().FontSize(9);
                            header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2)
                                .PaddingVertical(4).PaddingHorizontal(2)
                                .Text("Charges / Description").Bold().FontSize(9);
                            header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2)
                                .PaddingVertical(4).PaddingHorizontal(2)
                                .Text("Ref. No.").Bold().FontSize(9);
                            header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2)
                                .PaddingVertical(4).PaddingHorizontal(2)
                                .AlignRight().Text("Amount").Bold().FontSize(9);
                        });

                        foreach (var item in folio.Items.OrderBy(i => i.SortOrder))
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(3).PaddingHorizontal(2)
                                .Text(item.ChargeDate.ToString("MM/dd/yyyy")).FontSize(9);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(3).PaddingHorizontal(2)
                                .Text(item.ChargeDescription).FontSize(9);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(3).PaddingHorizontal(2)
                                .Text(item.ReferenceNumber ?? "—").FontSize(9);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(3).PaddingHorizontal(2)
                                .AlignRight().Text(item.Amount.ToString("N2")).FontSize(9);
                        }
                    });

                    // Summary — right-aligned, width ~270
                    col.Item().AlignRight().Width(270).Column(totals =>
                    {
                        void SummaryRow(string label, string value, bool bold = false)
                        {
                            totals.Item().Row(r =>
                            {
                                if (bold)
                                {
                                    r.RelativeItem().Text(label).Bold().FontSize(10);
                                    r.ConstantItem(95).AlignRight().Text(value).Bold().FontSize(10);
                                }
                                else
                                {
                                    r.RelativeItem().Text(label).FontSize(9);
                                    r.ConstantItem(95).AlignRight().Text(value).FontSize(9);
                                }
                            });
                        }

                        SummaryRow("Subtotal", folio.Subtotal.ToString("N2"));
                        SummaryRow("Service Charge (10%)", folio.ServiceCharge.ToString("N2"));
                        SummaryRow("VAT (12%)", folio.VatAmount.ToString("N2"));
                        totals.Item().PaddingVertical(3).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                        SummaryRow("Total", folio.Total.ToString("N2"), bold: true);
                        SummaryRow("Less: Deposit", $"({folio.LessDeposit:N2})");
                        SummaryRow("Add: Incidental Fee", folio.IncidentalFee.ToString("N2"));
                        totals.Item().PaddingVertical(3).LineHorizontal(1).LineColor(Colors.Grey.Darken2);
                        totals.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Amount Payable").Bold().FontSize(12);
                            r.ConstantItem(95).AlignRight().Text($"₱{folio.AmountPayable:N2}").Bold().FontSize(12);
                        });
                    });

                    // Signature block — 2 columns matching frontend
                    col.Item().PaddingTop(50).Row(sig =>
                    {
                        sig.RelativeItem().Column(left =>
                        {
                            left.Item().PaddingBottom(30).Text(string.Empty); // space for signature
                            left.Item().LineHorizontal(0.8f).LineColor(Colors.Grey.Darken1);
                            left.Item().PaddingTop(3).AlignCenter().Text("Guest Signature").Bold().FontSize(9);
                            left.Item().AlignCenter().Text("Printed Name / Date").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });

                        sig.ConstantItem(40); // gap

                        sig.RelativeItem().Column(right =>
                        {
                            right.Item().PaddingBottom(30).Text(string.Empty);
                            right.Item().LineHorizontal(0.8f).LineColor(Colors.Grey.Darken1);
                            right.Item().PaddingTop(3).AlignCenter().Text("Authorized By").Bold().FontSize(9);
                            right.Item().AlignCenter().Text("Front Desk / Date").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                    });
                });

                /* ── PAGE FOOTER ── */
                page.Footer().Column(foot =>
                {
                    foot.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                    foot.Item().PaddingTop(4).AlignCenter().Text(txt =>
                    {
                        txt.Span($"This is a system-generated folio from {displayName}. Date issued: {folio.CreatedAt:MMMM dd, yyyy}.  ")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                        txt.Span("Page ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        txt.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                        txt.Span(" of ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        txt.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        }).GeneratePdf();

        return new CommandResult<byte[]>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pdfBytes
        };
    }
}
