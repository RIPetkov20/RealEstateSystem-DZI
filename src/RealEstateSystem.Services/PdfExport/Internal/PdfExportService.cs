using System;
using System.IO;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RealEstateSystem.Services.Contract.Contract;
using RealEstateSystem.Services.PdfExport.Contract;

namespace RealEstateSystem.Services.PdfExport.Internal;

internal class PdfExportService : IPdfExportService
{
    private readonly IContractService contractService;

    public PdfExportService(IContractService contractService)
    {
        this.contractService = contractService;
    }

    public async Task<byte[]> GenerateContractPdfAsync(int contractId)
    {
        var contractDetails = await this.contractService.GetByIdAsync(contractId);
        if (contractDetails == null)
        {
            throw new InvalidOperationException($"Contract with ID {contractId} not found.");
        }

        using (var stream = new MemoryStream())
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Element(this.ComposeHeader);
                    page.Content().Element(container => this.ComposeContent(container, contractDetails));
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            })
            .GeneratePdf(stream);

            return stream.ToArray();
        }
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().AlignCenter().Text("Договор за недвижим имот")
                    .FontSize(20).Bold().FontColor(Colors.Blue.Medium);
                column.Item().AlignCenter().Text($"Генериран на {DateTime.Now:dd/MM/yyyy}").FontSize(9);
            });
        });
    }

    private void ComposeContent(IContainer container, Services.Contract.Models.ContractDetailsModel model)
    {
        container.PaddingVertical(10).Column(column =>
        {
            // Contract details section
            column.Item().Element(e => this.ComposeContractDetails(e, model));

            // Client details section
            column.Item().PaddingTop(10).Element(e => this.ComposeClientDetails(e, model));

            // Landlord/Seller details section
            column.Item().PaddingTop(10).Element(e => this.ComposeLandlordDetails(e, model));

            // Payment details section
            column.Item().PaddingTop(10).Element(e => this.ComposePaymentDetails(e, model));

            // Terms section
            column.Item().PaddingTop(10).Element(e => this.ComposeTerms(e, model));
        });
    }

    private void ComposeContractDetails(IContainer container, Services.Contract.Models.ContractDetailsModel model)
    {
        container.Column(column =>
        {
            column.Item().BorderBottom(1).PaddingBottom(5).Text("Детайли за договор").Bold().FontSize(14);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(150);
                    columns.RelativeColumn();
                });

                table.Cell().Text("Име на имот").Bold();
                table.Cell().Text(model.PropertyName);

                table.Cell().Text("Вид договор").Bold();
                table.Cell().Text(model.ContractTypeName);

                table.Cell().Text("Дата на сключване").Bold();
                table.Cell().Text(model.ContractDate.ToString("dd/MM/yyyy"));

                table.Cell().Text("Начална дата").Bold();
                table.Cell().Text(model.StartDate?.ToString("dd/MM/yyyy") ?? "N/A");

                table.Cell().Text("Изтича на").Bold();
                table.Cell().Text(model.ExpiryDate?.ToString("dd/MM/yyyy") ?? "N/A");

                table.Cell().Text("Крайна цена (Наем/Продажба)").Bold();
                table.Cell().Text($"{model.FinalPriceOrRent:C}");
            });
        });
    }

    private void ComposeClientDetails(IContainer container, Services.Contract.Models.ContractDetailsModel model)
    {
        container.Column(column =>
        {
            column.Item().BorderBottom(1).PaddingBottom(5).Text("Детайли за клиента").Bold().FontSize(14);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(150);
                    columns.RelativeColumn();
                });

                table.Cell().Text("Клиент").Bold();
                table.Cell().Text(model.Client!.Name);

                table.Cell().Text("Вид").Bold();
                table.Cell().Text(model.Client.IsLegalEntity ? "Юридическо лице" : " Физическо лице");

                table.Cell().Text("Адрес").Bold();
                table.Cell().Text(model.Client.Address);

                table.Cell().Text("Телефонен номер").Bold();
                table.Cell().Text(model.Client.PhoneNumber.HasValue ? model.Client.PhoneNumber.ToString() : "N/A");

                if (model.Client.IsLegalEntity)
                {
                    table.Cell().Text("ЕИК").Bold();
                    table.Cell().Text(model.Client.UIC ?? "N/A");

                    table.Cell().Text("Име на представителство").Bold();
                    table.Cell().Text(model.Client.RepresentativeOfficeName ?? "N/A");
                }
                else
                {
                    table.Cell().Text("ЕГН").Bold();
                    table.Cell().Text(model.Client.IdentificationNumber.HasValue ? model.Client.IdentificationNumber.ToString() : "N/A");

                    table.Cell().Text("Номер на лична карта").Bold();
                    table.Cell().Text(model.Client.IdCardNumber ?? "N/A");

                    table.Cell().Text("Издадена на").Bold();
                    table.Cell().Text(model.Client.IssuedOn?.ToString("dd/MM/yyyy") ?? "N/A");

                    table.Cell().Text("Издадена от").Bold();
                    table.Cell().Text(model.Client.IssuedBy ?? "N/A");
                }
            });
        });
    }

    private void ComposeLandlordDetails(IContainer container, Services.Contract.Models.ContractDetailsModel model)
    {
        container.Column(column =>
        {
            column.Item().BorderBottom(1).PaddingBottom(5).Text("Детайли за наемодател/продавач").Bold().FontSize(14);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(150);
                    columns.RelativeColumn();
                });

                table.Cell().Text("Име").Bold();
                table.Cell().Text(model.LandlordOrSeller!.Name);

                table.Cell().Text("Вид").Bold();
                table.Cell().Text(model.LandlordOrSeller.IsLegalEntity ? "Юридическо лице" : "Физическо лице");

                table.Cell().Text("Адрес").Bold();
                table.Cell().Text(model.LandlordOrSeller.Address);

                table.Cell().Text("Телефонен номер").Bold();
                table.Cell().Text(model.LandlordOrSeller.PhoneNumber.HasValue ? model.LandlordOrSeller.PhoneNumber.ToString() : "N/A");

                if (model.LandlordOrSeller.IsLegalEntity)
                {
                    table.Cell().Text("ЕИК").Bold();
                    table.Cell().Text(model.LandlordOrSeller.UIC ?? "N/A");

                    table.Cell().Text("Име на представителство").Bold();
                    table.Cell().Text(model.LandlordOrSeller.RepresentativeOfficeName ?? "N/A");
                }
                else
                {
                    table.Cell().Text("Егн").Bold();
                    table.Cell().Text(model.LandlordOrSeller.IdentificationNumber.HasValue ? model.LandlordOrSeller.IdentificationNumber.ToString() : "N/A");

                    table.Cell().Text("Номер на лична карта").Bold();
                    table.Cell().Text(model.LandlordOrSeller.IdCardNumber ?? "N/A");

                    table.Cell().Text("Издадена на").Bold();
                    table.Cell().Text(model.LandlordOrSeller.IssuedOn?.ToString("dd/MM/yyyy") ?? "N/A");

                    table.Cell().Text("Издадена от").Bold();
                    table.Cell().Text(model.LandlordOrSeller.IssuedBy ?? "N/A");
                }
            });
        });
    }

    private void ComposePaymentDetails(IContainer container, Services.Contract.Models.ContractDetailsModel model)
    {
        container.Column(column =>
        {
            column.Item().BorderBottom(1).PaddingBottom(5).Text("Детайли за плащане").Bold().FontSize(14);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(150);
                    columns.RelativeColumn();
                });

                if (model.ContractTypeName!.Contains("За наемане"))
                {
                    table.Cell().Text("Месечен наем").Bold();
                    table.Cell().Text(model.MonthlyRent.HasValue ? $"{model.MonthlyRent:C}" : "N/A");

                    table.Cell().Text("Депозит").Bold();
                    table.Cell().Text(model.SecurityDeposit.HasValue ? $"{model.SecurityDeposit:C}" : "N/A");
                }

                table.Cell().Text("Крайна цена(наем/продажба").Bold();
                table.Cell().Text($"{model.FinalPriceOrRent:C}");

                table.Cell().Text("Метод на плащане").Bold();
                table.Cell().Text(model.PaymentMethodName ?? "N/A");
            });
        });
    }

    private void ComposeTerms(IContainer container, Services.Contract.Models.ContractDetailsModel model)
    {
        container.Column(column =>
        {
            column.Item().BorderBottom(1).PaddingBottom(5).Text("Правила и условия").Bold().FontSize(14);

            if (!string.IsNullOrEmpty(model.PaymentTerms))
            {
                column.Item().PaddingTop(5).Element(e =>
                {
                    e.Column(c =>
                    {
                        c.Item().Text("Условия за плащане").Bold();
                        c.Item().Text(model.PaymentTerms);
                    });
                });
            }

            if (!string.IsNullOrEmpty(model.AdditionalConditions))
            {
                column.Item().PaddingTop(5).Element(e =>
                {
                    e.Column(c =>
                    {
                        c.Item().Text("Допълнителни условия").Bold();
                        c.Item().Text(model.AdditionalConditions);
                    });
                });
            }
        });
    }
}