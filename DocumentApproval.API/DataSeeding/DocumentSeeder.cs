using DocumentApproval.BLL.DTOs.Documents;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Data.Entities.Enums;

namespace DocumentApproval.API.DataSeeding
{
    public static class DocumentSeeder
    {
        private const string AhmedId = "USR-001";
        private const string SaraId = "USR-002";
        private const string MonaId = "USR-003";

        private sealed record SeedDocument(
            string Title,
            string Description,
            string AuthorId,
            Department Department,
            DocumentType Type,
            string FileName,
            DocumentStatus Status,
            string? Feedback = null);

        private static readonly SeedDocument[] Documents =
        [
            new(
                Title: "Seismic Horizon Interpretation",
                Description:
                    "Interpretation of seismic horizons and subsurface formations.",
                AuthorId: AhmedId,
                Department: Department.Exploration,
                Type: DocumentType.SeismicInterpretation,
                FileName: "seismic_report.pdf",
                Status: DocumentStatus.Approved,
                Feedback:
                    "Seismic interpretation reviewed and verified."),

            new(
                Title: "Subsurface Structural Mapping",
                Description:
                    "Structural mapping of subsurface geological formations.",
                AuthorId: AhmedId,
                Department: Department.Exploration,
                Type: DocumentType.SeismicInterpretation,
                FileName: "structural_mapping.png",
                Status: DocumentStatus.PendingApproval),

            new(
                Title: "Petrophysical Evaluation",
                Description:
                    "Evaluation of reservoir porosity and petrophysical properties.",
                AuthorId: AhmedId,
                Department: Department.Exploration,
                Type: DocumentType.WellLog,
                FileName: "petrophysical_report.pdf",
                Status: DocumentStatus.Approved,
                Feedback:
                    "Petrophysical measurements verified successfully."),

            new(
                Title: "Western Desert Well-04 Core Analysis",
                Description:
                    "Geological core analysis and permeability measurements.",
                AuthorId: AhmedId,
                Department: Department.Exploration,
                Type: DocumentType.GeologicalReport,
                FileName: "core_analysis.pdf",
                Status: DocumentStatus.Rejected,
                Feedback:
                    "Core B permeability measurement is missing. "
                    + "Please complete the measurement and resubmit."),

            new(
                Title: "Reservoir Characterization Study",
                Description:
                    "Assessment of reservoir zones and net pay thickness.",
                AuthorId: AhmedId,
                Department: Department.Exploration,
                Type: DocumentType.GeologicalReport,
                FileName: "reservoir_study.pdf",
                Status: DocumentStatus.PendingApproval),

            new(
                Title: "Formation Pressure Analysis",
                Description:
                    "Analysis of formation pressure measurements.",
                AuthorId: AhmedId,
                Department: Department.Exploration,
                Type: DocumentType.WellLog,
                FileName: "pressure_analysis.pdf",
                Status: DocumentStatus.Approved,
                Feedback:
                    "Formation pressure measurements are acceptable."),

            new(
                Title: "Monthly Production Well Logging",
                Description:
                    "Monthly monitoring of production well performance.",
                AuthorId: SaraId,
                Department: Department.Production,
                Type: DocumentType.WellLog,
                FileName: "monthly_well_log.pdf",
                Status: DocumentStatus.PendingApproval),

            new(
                Title: "Production Flow Rate Analysis",
                Description:
                    "Evaluation of production flow rates across active wells.",
                AuthorId: SaraId,
                Department: Department.Production,
                Type: DocumentType.MonthlyProductionReport,
                FileName: "production_flow.pdf",
                Status: DocumentStatus.Approved,
                Feedback:
                    "Production flow rate analysis approved.")
        ];

        public static async Task SeedAsync(
            IDocumentService documentService,
            string seedDirectory,
            ILogger logger,
            CancellationToken cancellationToken = default)
        {
            var existingResult = await documentService.GetAllAsync(
                MonaId,
                AppRoles.Manager,
                new DocumentFilterRequest(),
                cancellationToken);

            if (existingResult.IsFailure)
            {
                throw new InvalidOperationException(
                    $"Unable to retrieve documents: "
                    + existingResult.Error.Message);
            }

            // Do not reset documents that have already been seeded
            // or modified during testing.

            var existingDocuments = existingResult.Value;

            var existingKeys = existingDocuments
                .Select(x => (x.AuthorId, x.Title))
                .ToHashSet();

            // Verify that all required seed files exist
            // before inserting any new documents.

            foreach (var document in Documents)
            {
                if (existingKeys.Contains(
                    (document.AuthorId, document.Title)))
                {
                    continue;
                }

                var path = Path.Combine(
                    seedDirectory,
                    document.FileName);

                if (!File.Exists(path))
                {
                    throw new FileNotFoundException(
                        $"Seed document is missing: {path}",
                        path);
                }
            }

            foreach (var document in Documents)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var key = (document.AuthorId, document.Title);

                if (existingKeys.Contains(key))
                {
                    logger.LogInformation(
                        "Skipping existing seed document: {Title}",
                        document.Title);

                    continue;
                }

                var filePath = Path.Combine(
                    seedDirectory,
                    document.FileName);

                var fileInfo = new FileInfo(filePath);

                await using var stream =
                    File.OpenRead(filePath);

                var request = new SubmitDocumentRequest
                {
                    Title = document.Title,
                    Description = document.Description,
                    Department = document.Department,
                    Type = document.Type
                };

                var upload = new DocumentUpload
                {
                    Content = stream,
                    FileName = document.FileName,
                    Length = fileInfo.Length
                };

                var submitResult =
                    await documentService.SubmitAsync(
                        request,
                        upload,
                        document.AuthorId,
                        AppRoles.Engineer,
                        cancellationToken);

                if (submitResult.IsFailure)
                {
                    throw new InvalidOperationException(
                        $"Failed to seed '{document.Title}': "
                        + submitResult.Error.Message);
                }

                var documentId = submitResult.Value.Id;

                if (document.Status !=
                    DocumentStatus.PendingApproval)
                {
                    var reviewRequest =
                        new ReviewDocumentRequest
                        {
                            Decision = document.Status,
                            Remarks = document.Feedback
                        };

                    var reviewResult =
                        await documentService.ReviewAsync(
                            documentId,
                            reviewRequest,
                            MonaId,
                            AppRoles.Manager,
                            cancellationToken);

                    if (reviewResult.IsFailure)
                    {
                        throw new InvalidOperationException(
                            $"Failed to review '{document.Title}': "
                            + reviewResult.Error.Message);
                    }
                }

                existingKeys.Add(key);

                logger.LogInformation(
                    "Seeded document {Title} with status {Status}",
                    document.Title,
                    document.Status);
            }

            logger.LogInformation(
                "Document seeding completed.");
        }
    }
}
