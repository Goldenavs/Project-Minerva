using System;
using System.Linq;
using ASI.Basecode.Services.ServiceModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ASI.Basecode.Services.Utilities.PdfDocuments
{
    public class MemberReportDocument : IDocument
    {
        private MemberReportViewModel Model { get; }
        private byte[] MemberStatusChart { get; }
        private byte[] RegistrationTrendChart { get; }

        public MemberReportDocument(MemberReportViewModel model, byte[] memberStatusChart, byte[] registrationTrendChart)
        {
            Model = model;
            MemberStatusChart = memberStatusChart;
            RegistrationTrendChart = registrationTrendChart;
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
                        col.Item().Text("Member Registration & Activity Report")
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

                column.Item().Text("EXECUTIVE SUMMARY").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                column.Item().Row(row =>
                {
                    row.Spacing(10);
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Total Members").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.TotalMembers ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#475569");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Active Period").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.ActiveMembers ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#16a34a");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Suspended").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.SuspendedMembers ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#dc2626");
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("New Registrations").FontSize(10).FontColor("#64748b");
                        col.Item().Text((Model?.NewRegistrations ?? 0).ToString("N0")).FontSize(16).Bold().FontColor("#2563eb");
                    });
                });

                column.Item().Text("DATA VISUALIZATIONS").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                column.Item().Row(row =>
                {
                    row.Spacing(10);
                    
                    row.ConstantItem(150).Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                        if (MemberStatusChart != null)
                            col.Item().Image(MemberStatusChart);
                    });
                    
                    row.RelativeItem().Border(1).BorderColor("#e2e8f0").Padding(10).Column(col => {
                        col.Item().Text("Member Status Breakdown").FontSize(9).Bold().FontColor("#334155");
                        col.Item().PaddingTop(5).Row(r => {
                            r.RelativeItem().Text("Active").FontSize(9).FontColor("#64748b");
                            r.ConstantItem(40).Text((Model?.ActiveMembers ?? 0).ToString("N0")).FontSize(9).Bold().FontColor("#16a34a").AlignRight();
                        });
                        col.Item().Row(r => {
                            r.RelativeItem().Text("Suspended").FontSize(9).FontColor("#64748b");
                            r.ConstantItem(40).Text((Model?.SuspendedMembers ?? 0).ToString("N0")).FontSize(9).Bold().FontColor("#dc2626").AlignRight();
                        });
                        col.Item().Row(r => {
                            r.RelativeItem().Text("Total").FontSize(9).FontColor("#64748b");
                            r.ConstantItem(40).Text((Model?.TotalMembers ?? 0).ToString("N0")).FontSize(9).Bold().FontColor("#334155").AlignRight();
                        });
                    });
                });

                column.Item().Border(1).BorderColor("#e2e8f0").Padding(5).Column(col => {
                    if (RegistrationTrendChart != null)
                        col.Item().Image(RegistrationTrendChart);
                });

                column.Item().Row(row =>
                {
                    row.Spacing(15);
                    
                    row.RelativeItem(6).Column(col => {
                        col.Item().LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("TOP BORROWERS — DETAIL").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.ConstantColumn(20); columns.RelativeColumn(); columns.RelativeColumn(); columns.ConstantColumn(40); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("#").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("NAME").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("ID").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("LOANS").FontSize(8).Bold().FontColor("#94a3b8").AlignRight();
                            });
                            if (Model?.TopBorrowers != null && Model.TopBorrowers.Any()) {
                                int rank = 1;
                                foreach (var m in Model.TopBorrowers.Take(8)) {
                                    table.Cell().PaddingBottom(2).Text(rank.ToString("D2")).FontSize(9).FontColor("#94a3b8");
                                    table.Cell().PaddingBottom(2).Text(m.MemberName).FontSize(9).FontColor("#334155");
                                    table.Cell().PaddingBottom(2).Text("-").FontSize(9).FontColor("#64748b");
                                    table.Cell().PaddingBottom(2).Text(m.TotalLoans.ToString()).FontSize(9).Bold().FontColor("#2563eb").AlignRight();
                                    rank++;
                                }
                            } else {
                                table.Cell().ColumnSpan(4).Text("No borrower data available.").FontSize(8).FontColor("#94a3b8");
                            }
                        });
                    });
                    
                    row.RelativeItem(4).Column(col => {
                        col.Item().LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("HIGHEST UNPAID FINES").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.RelativeColumn(); columns.ConstantColumn(50); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("NAME").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("AMOUNT").FontSize(8).Bold().FontColor("#94a3b8").AlignRight();
                            });
                            if (Model?.TopUnpaidFines != null && Model.TopUnpaidFines.Any()) {
                                foreach (var f in Model.TopUnpaidFines.Take(6)) {
                                    table.Cell().PaddingBottom(2).Text(f.MemberName).FontSize(9).FontColor("#334155");
                                    table.Cell().PaddingBottom(2).Text("Php " + f.UnpaidAmount.ToString("N0")).FontSize(9).Bold().FontColor("#dc2626").AlignRight();
                                }
                            } else {
                                table.Cell().ColumnSpan(2).Text("No unpaid fines.").FontSize(8).FontColor("#94a3b8");
                            }
                        });
                        
                        col.Item().PaddingTop(15).LineHorizontal(1).LineColor("#e2e8f0");
                        col.Item().PaddingTop(5).Text("RECENT SUSPENSIONS").FontSize(8).Bold().LetterSpacing(0.18f).FontColor("#94a3b8");
                        col.Item().Table(table => {
                            table.ColumnsDefinition(columns => { columns.RelativeColumn(); columns.RelativeColumn(); });
                            table.Header(header => {
                                header.Cell().PaddingBottom(2).Text("MEMBER").FontSize(8).Bold().FontColor("#94a3b8");
                                header.Cell().PaddingBottom(2).Text("REASON").FontSize(8).Bold().FontColor("#94a3b8");
                            });
                            if (Model?.RecentSuspensions != null && Model.RecentSuspensions.Any()) {
                                foreach (var s in Model.RecentSuspensions.Take(3)) {
                                    table.Cell().PaddingBottom(2).Text(s.MemberName).FontSize(9).FontColor("#334155");
                                    table.Cell().PaddingBottom(2).Text(s.Reason).FontSize(9).FontColor("#64748b");
                                }
                            } else {
                                table.Cell().ColumnSpan(2).Text("No recent suspensions.").FontSize(8).FontColor("#94a3b8");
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
