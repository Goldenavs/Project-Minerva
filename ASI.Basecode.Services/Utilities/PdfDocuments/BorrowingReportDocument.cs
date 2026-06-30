using System;
using System.Linq;
using ASI.Basecode.Services.ServiceModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ASI.Basecode.Services.Utilities.PdfDocuments
{
    public class BorrowingReportDocument : IDocument
    {
        private BorrowingReportViewModel Model { get; }
        private byte[] LoanStatusChart { get; }
        private byte[] TopBorrowedChart { get; }
        private byte[] BorrowingTrendChart { get; }

        public BorrowingReportDocument(BorrowingReportViewModel model, byte[] loanStatusChart, byte[] topBorrowedChart, byte[] borrowingTrendChart)
        {
            Model = model;
            LoanStatusChart = loanStatusChart;
            TopBorrowedChart = topBorrowedChart;
            BorrowingTrendChart = borrowingTrendChart;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Inch);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        void ComposeHeader(IContainer container)
        {
            container.PaddingBottom(10).Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("PROJECT MINERVA LIBRARY SYSTEM")
                            .FontSize(8).Bold().LetterSpacing(0.2f).FontColor("#94a3b8");
                        col.Item().Text("Borrowing Activity Report")
                            .FontSize(20).ExtraBold().FontColor("#0f172a");
                    });
                    row.ConstantItem(150).AlignRight().Column(col =>
                    {
                        col.Item().Text("REPORT PERIOD")
                            .FontSize(8).Bold().LetterSpacing(0.1f).FontColor("#94a3b8").AlignRight();
                        col.Item().Text($"{Model?.StartDate:MMM dd, yyyy} – {Model?.EndDate:MMM dd, yyyy}")
                            .FontSize(12).Bold().FontColor("#334155").AlignRight();
                        col.Item().Text($"Generated: {DateTime.Now:MMMM dd, yyyy}")
                            .FontSize(10).FontColor("#94a3b8").AlignRight();
                    });
                });
                column.Item().PaddingTop(10).LineHorizontal(2).LineColor("#e2e8f0");
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                column.Spacing(15);

                // Executive Summary
                column.Item().Text("EXECUTIVE SUMMARY").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                column.Item().Row(row =>
                {
                    row.Spacing(10);
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Total Loans").FontSize(10).FontColor("#64748b");
                        col.Item().Text(Model?.TotalLoans.ToString() ?? "0").FontSize(16).Bold().FontColor("#E8611A");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Return Rate").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.OnTimeReturnRate ?? 0).ToString("0.0") + "%").FontSize(16).Bold().FontColor("#16a34a");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Overdue Rate").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.OverdueRate ?? 0).ToString("0.0") + "%").FontSize(16).Bold().FontColor("#dc2626");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Fines Collected").FontSize(10).FontColor("#64748b");
                        col.Item().Text("Php " + (Model?.FinesCollected ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#ea580c");
                    });
                });

                // Data Visualizations
                column.Item().Text("DATA VISUALIZATIONS").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                column.Item().Row(row =>
                {
                    row.Spacing(10);
                    
                    row.ConstantItem(150).Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                        if (LoanStatusChart != null)
                            col.Item().Image(LoanStatusChart);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Row(r => { r.RelativeItem().Text("Returned").FontSize(8); r.RelativeItem().Text((Model?.LoanStatusDistribution?.Returned ?? 0).ToString()).FontSize(8).AlignRight().Bold(); });
                        col.Item().Row(r => { r.RelativeItem().Text("Active").FontSize(8); r.RelativeItem().Text((Model?.LoanStatusDistribution?.Active ?? 0).ToString()).FontSize(8).AlignRight().Bold(); });
                        col.Item().Row(r => { r.RelativeItem().Text("Overdue").FontSize(8); r.RelativeItem().Text((Model?.LoanStatusDistribution?.Overdue ?? 0).ToString()).FontSize(8).AlignRight().Bold(); });
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                        if (TopBorrowedChart != null)
                            col.Item().Image(TopBorrowedChart);
                    });
                });
                
                column.Item().Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                    if (BorrowingTrendChart != null)
                        col.Item().Image(BorrowingTrendChart);
                });

                // Tables
                column.Item().Row(row =>
                {
                    row.Spacing(15);
                    
                    // Table 1
                    row.RelativeItem(6).Column(col => {
                        col.Item().LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("TOP BORROWED — DETAIL").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.ConstantColumn(20); columns.RelativeColumn(); columns.ConstantColumn(40); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("#").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("TITLE").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("LOANS").FontSize(8).Bold().FontColor("#94a3b8").AlignRight();
                            });
                            if (Model?.TopBorrowedBooks != null && Model.TopBorrowedBooks.Any()) {
                                int rank = 1;
                                foreach (var b in Model.TopBorrowedBooks.Take(5)) {
                                    table.Cell().PaddingBottom(2).Text(rank.ToString("D2")).FontSize(9).FontColor("#94a3b8");
                                    table.Cell().PaddingBottom(2).Text(b.Title).FontSize(9).FontColor("#334155");
                                    table.Cell().PaddingBottom(2).Text(b.BorrowCount.ToString()).FontSize(9).Bold().FontColor("#e8611a").AlignRight();
                                    rank++;
                                }
                            } else {
                                table.Cell().ColumnSpan(3).Text("No borrowing data.").FontSize(8).FontColor("#94a3b8");
                            }
                        });
                    });
                    
                    // Table 2
                    row.RelativeItem(4).Column(col => {
                        col.Item().LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("RECENT OVERDUE LOANS").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.RelativeColumn(); columns.ConstantColumn(30); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("BORROWER").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("DAYS").FontSize(8).Bold().FontColor("#94a3b8").AlignRight();
                            });
                            if (Model?.RecentOverdueLoans != null && Model.RecentOverdueLoans.Any()) {
                                foreach (var l in Model.RecentOverdueLoans.Take(4)) {
                                    table.Cell().PaddingBottom(2).Text(l.BorrowerName).FontSize(9).FontColor("#475569");
                                    table.Cell().PaddingBottom(2).Text(l.DaysOverdue.ToString()).FontSize(9).Bold().FontColor("#dc2626").AlignRight();
                                }
                            } else {
                                table.Cell().ColumnSpan(2).Text("No overdue loans.").FontSize(8).FontColor("#94a3b8");
                            }
                        });
                    });
                });
            });
        }

        void ComposeFooter(IContainer container)
        {
            container.PaddingTop(10).BorderTop(1).BorderColor("#f1f5f9").PaddingTop(5).Row(row =>
            {
                row.RelativeItem().Text("Project Minerva Library System — Confidential").FontSize(8).FontColor("#cbd5e1");
                row.RelativeItem().AlignRight().Text(x => {
                    x.Span("Page ").FontSize(8).FontColor("#cbd5e1");
                    x.CurrentPageNumber().FontSize(8).FontColor("#cbd5e1");
                    x.Span(" of ").FontSize(8).FontColor("#cbd5e1");
                    x.TotalPages().FontSize(8).FontColor("#cbd5e1");
                });
            });
        }
    }
}
