using System;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Shift.Core.Models;

namespace Shift.Printing;

public class ReceiptDocument : IDocument
{
    private readonly string _title;
    private readonly string _number;
    private readonly DateTimeOffset _date;
    private readonly decimal _totalAmount;
    private readonly System.Collections.Generic.IEnumerable<TransactionLineModel> _lines;
    private readonly BusinessModel _business;
    private readonly PartyModel _party;

    public ReceiptDocument(
        string title,
        string number,
        DateTimeOffset date,
        decimal totalAmount,
        System.Collections.Generic.IEnumerable<TransactionLineModel> lines,
        BusinessModel business, 
        PartyModel party)
    {
        _title = title;
        _number = number;
        _date = date;
        _totalAmount = totalAmount;
        _lines = lines;
        _business = business;
        _party = party;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container
            .Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(_business.Name).FontSize(16).SemiBold();
                if (!string.IsNullOrWhiteSpace(_business.GSTIN))
                {
                    column.Item().Text($"GSTIN: {_business.GSTIN}");
                }
                column.Item().Text(_business.Address);
            });

            row.RelativeItem().AlignRight().Column(column =>
            {
                column.Item().Text($"{_title} #{_number}").FontSize(14).SemiBold();
                column.Item().Text($"Date: {_date:dd MMM yyyy}");
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.PaddingVertical(1, Unit.Centimetre).Column(column =>
        {
            column.Spacing(10);

            column.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Bill To:").SemiBold();
                    c.Item().Text(_party.Name);
                    if (!string.IsNullOrWhiteSpace(_party.Address))
                        c.Item().Text(_party.Address);
                });
            });

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell().Text("Item").SemiBold();
                    header.Cell().AlignRight().Text("Qty").SemiBold();
                    header.Cell().AlignRight().Text("Unit").SemiBold();
                    header.Cell().AlignRight().Text("Rate").SemiBold();
                    header.Cell().AlignRight().Text("Total").SemiBold();
                    
                    header.Cell().ColumnSpan(5).PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });

                foreach (var line in _lines)
                {
                    table.Cell().Text(line.ItemName);
                    table.Cell().AlignRight().Text(line.Quantity.ToString("0.##"));
                    table.Cell().AlignRight().Text(line.UnitName);
                    table.Cell().AlignRight().Text(line.Rate.ToString("0.00"));
                    table.Cell().AlignRight().Text(line.Amount.ToString("0.00"));
                }
                
                table.Cell().ColumnSpan(5).PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                table.Cell().ColumnSpan(4).AlignRight().PaddingRight(10).Text("Grand Total:").SemiBold();
                table.Cell().AlignRight().Text(_totalAmount.ToString("0.00")).SemiBold();
            });
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text(x =>
        {
            x.Span("Page ");
            x.CurrentPageNumber();
            x.Span(" of ");
            x.TotalPages();
        });
    }
}
