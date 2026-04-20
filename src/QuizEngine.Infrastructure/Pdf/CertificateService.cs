using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuizEngine.Infrastructure.Persistence;

namespace QuizEngine.Infrastructure.Pdf;

public interface ICertificateService
{
    Task<byte[]> GeneratePdfAsync(Guid certificateId);
}

public class CertificateService(QuizEngineDbContext db) : ICertificateService
{
    public async Task<byte[]> GeneratePdfAsync(Guid certificateId)
    {
        var cert = await db.Certificates
            .Include(c => c.Attempt).ThenInclude(a => a.Quiz)
            .FirstOrDefaultAsync(c => c.Id == certificateId)
            ?? throw new KeyNotFoundException("Certificate not found");

        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(40);
                page.Background().Background("#FAFAFA");

                page.Content().Column(col =>
                {
                    col.Item().PaddingTop(20).AlignCenter().Text("CERTYFIKAT UKOŃCZENIA")
                        .FontSize(28).Bold().FontColor("#1E3A5F");

                    col.Item().PaddingTop(6).AlignCenter().Text("Platforma QuizEngine")
                        .FontSize(13).FontColor("#888888");

                    col.Item().PaddingVertical(20).LineHorizontal(2).LineColor("#1E3A5F");

                    col.Item().PaddingTop(10).AlignCenter()
                        .Text("Niniejszym zaświadcza się, że").FontSize(14).FontColor("#555555");

                    col.Item().PaddingTop(12).AlignCenter().Text(cert.RecipientName)
                        .FontSize(32).Bold().FontColor("#1E3A5F");

                    col.Item().PaddingTop(14).AlignCenter()
                        .Text("pomyślnie ukończył(a) quiz").FontSize(14).FontColor("#555555");

                    col.Item().PaddingTop(10).AlignCenter().Text($"\"{cert.Attempt.Quiz.Title}\"")
                        .FontSize(22).Bold().FontColor("#2C5F8A");

                    col.Item().PaddingTop(16).AlignCenter()
                        .Text($"z wynikiem {cert.ScorePercent}%")
                        .FontSize(16).FontColor("#333333");

                    col.Item().PaddingVertical(20).LineHorizontal(1).LineColor("#CCCCCC");

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text($"Nr certyfikatu: {cert.CertificateNumber}")
                                .FontSize(10).FontColor("#888888");
                            left.Item().Text($"Data wydania: {cert.IssuedAt:dd MMMM yyyy}")
                                .FontSize(10).FontColor("#888888");
                        });

                        row.RelativeItem().AlignRight().Column(right =>
                        {
                            right.Item().Text("Próg zaliczenia")
                                .FontSize(10).FontColor("#888888");
                            right.Item().Text($"{cert.Attempt.Quiz.PassingScorePercent}%")
                                .FontSize(10).FontColor("#888888");
                        });
                    });
                });
            });
        }).GeneratePdf();
    }
}
