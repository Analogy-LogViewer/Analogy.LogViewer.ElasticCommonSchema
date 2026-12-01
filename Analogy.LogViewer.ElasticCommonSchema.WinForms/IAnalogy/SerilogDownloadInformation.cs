using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Versioning;

namespace Analogy.LogViewer.ElasticCommonSchema.IAnalogy
{
    public class SerilogDownloadInformation : Analogy.LogViewer.Template.AnalogyDownloadInformation
    {
        private string? installedVersionNumber;

        protected override string RepositoryURL { get; set; } = "https://api.github.com/repos/Analogy-LogViewer/Analogy.LogViewer.ElasticCommonSchema";
        public override TargetFrameworkAttribute CurrentFrameworkAttribute { get; set; } = Assembly.GetExecutingAssembly().GetCustomAttribute<TargetFrameworkAttribute>()!;
        public override Guid FactoryId { get; set; } = PrimaryFactory.Id;
        public override string Name { get; set; } = "Elastic Common Schema Data Provider";

        public override string InstalledVersionNumber
        {
            get
            {
                if (installedVersionNumber != null)
                {
                    return installedVersionNumber;
                }

                string versionTarget = Path.Combine(AppContext.BaseDirectory, "Analogy.LogViewer.ElasticCommonSchema.WinForms.dll");
                FileVersionInfo fileVersionInfo = FileVersionInfo.GetVersionInfo(versionTarget);
                installedVersionNumber = fileVersionInfo.FileVersion ?? string.Empty;
                return installedVersionNumber;
            }
        }
    }
}