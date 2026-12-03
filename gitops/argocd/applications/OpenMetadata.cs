namespace argocd.applications;

internal static class OpenMetadataChart
{
    // Both charts ship in lockstep; the dependency chart pins the matching
    // ingestion image, so keep them on the same release.
    public const string Version = "2.0.10";
}

public class OpenMetadataDependencies
{
    public OpenMetadataDependencies(Kubernetes.Provider provider, ArgoApplicationSettings settings)
    {
        new ArgoApplicationBuilder("openmetadata-dependencies", provider, settings)
            .AddSource(ApplicationType.Helm)
            .RepoUrl("https://helm.open-metadata.org/")
            .Chart("openmetadata-dependencies")
            .Branch(OpenMetadataChart.Version)
            .AddValueFile($"$values/{settings.ManifestRoot}/openmetadata-dependencies/values.yaml")
            .AddSource(ApplicationType.Yaml)
            .AsValueSource("values")
            .SyncWave(1)
            .InNamespace(settings.WorkloadNamespace("openmetadata", "lakehouse-openmetadata"))
            .CreateNamespace()
            .ServerSide()
            .Build();
    }
}

public class OpenMetadata
{
    public OpenMetadata(Kubernetes.Provider provider, ArgoApplicationSettings settings)
    {
        new ArgoApplicationBuilder("openmetadata", provider, settings)
            .AddSource(ApplicationType.Helm)
            .RepoUrl("https://helm.open-metadata.org/")
            .Chart("openmetadata")
            .Branch(OpenMetadataChart.Version)
            .AddValueFile($"$values/{settings.ManifestRoot}/openmetadata/values.yaml")
            .AddSource(ApplicationType.Yaml)
            .AsValueSource("values")
            .SyncWave(2) // After dependencies are ready
            .InNamespace(settings.WorkloadNamespace("openmetadata", "lakehouse-openmetadata"))
            .CreateNamespace()
            .Build();
    }
}
