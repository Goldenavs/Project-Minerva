using System;
using System.Linq;
using ASI.Basecode.Services.ServiceModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ASI.Basecode.Services.Utilities.PdfDocuments
{
    public class InventoryReportDocument : IDocument
    {
        private InventoryReportViewModel Model { get; }
        private byte[] CopyStatusChart { get; }
        private byte[] GenreDistributionChart { get; }

        public InventoryReportDocument(InventoryReportViewModel model, byte[] copyStatusChart, byte[] genreDistributionChart)
        {
            Model = model;
            CopyStatusChart = copyStatusChart;
            GenreDistributionChart = genreDistributionChart;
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
                        col.Item().Text("Inventory Snapshot Report")
                            .FontSize(20).ExtraBold().FontColor("#0f172a");
                    });
                    row.ConstantItem(150).AlignRight().Column(col =>
                    {
                        col.Item().Text("REPORT DATE")
                            .FontSize(8).Bold().LetterSpacing(0.1f).FontColor("#94a3b8").AlignRight();
                        col.Item().Text($"{Model?.GeneratedAt:MMMM dd, yyyy}")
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
                        col.Item().Text("Unique Titles").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.UniqueTitles ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#475569");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Total Copies").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.PhysicalCopies ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#2563eb");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Available").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.StatusDistribution?.Available ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#16a34a");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Avg Price").FontSize(10).FontColor("#64748b");
                        col.Item().Text("Php " + (Model?.AverageReplacementPrice ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#d97706");
                    });
                });

                // Data Visualizations
                column.Item().Text("DATA VISUALIZATIONS").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                column.Item().Row(row =>
                {
                    row.Spacing(10);
                    
                    row.ConstantItem(150).Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                        if (CopyStatusChart != null)
                            col.Item().Image(CopyStatusChart);
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                        if (GenreDistributionChart != null)
                            col.Item().Image(GenreDistributionChart);
                    });
                });

                // Tables
                column.Item().Row(row =>
                {
                    row.Spacing(15);
                    
                    // Table 1
                    row.RelativeItem(6).Column(col => {
                        col.Item().LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("INVENTORY HEALTH ACTIONS REQUIRED").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.RelativeColumn(); columns.RelativeColumn(); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("ISSUE").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("ITEMS AFFECTED").FontSize(8).Bold().FontColor("#94a3b8");
                            });
                            if (Model?.DiscontinuedCopies != null && Model.DiscontinuedCopies.Any()) {
                                foreach (var c in Model.DiscontinuedCopies.Take(4)) {
                                    table.Cell().PaddingBottom(2).Text("Discontinued: " + c.Title).FontSize(9).FontColor("#334155");
                                    table.Cell().PaddingBottom(2).Text("Barcode " + c.AccessionNumber).FontSize(9).Bold().FontColor("#ea580c");
                                }
                            } else {
                                table.Cell().ColumnSpan(2).Text("No health issues reported.").FontSize(8).FontColor("#94a3b8");
                            }
                        });
                    });
                    
                    // Table 2
                    row.RelativeItem(4).Column(col => {
                        col.Item().LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("NEWLY CATALOGED BOOKS").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.RelativeColumn(); columns.ConstantColumn(50); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("TITLE").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("DATE ADDED").FontSize(8).Bold().FontColor("#94a3b8");
                            });
                            if (Model?.RecentAdditions != null && Model.RecentAdditions.Any()) {
                                foreach (var a in Model.RecentAdditions.Take(4)) {
                                    table.Cell().PaddingBottom(2).Text(a.Title).FontSize(9).FontColor("#334155");
                                    table.Cell().PaddingBottom(2).Text(a.DateAdded.ToString("MMM dd")).FontSize(9).FontColor("#16a34a");
                                }
                            } else {
                                table.Cell().ColumnSpan(2).Text("No recent additions.").FontSize(8).FontColor("#94a3b8");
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
