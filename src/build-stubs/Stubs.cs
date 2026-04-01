using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Microsoft.Build.AppxPackage
{
    public class ExpandPayloadDirectories : Task
    {
        public ITaskItem[]? Inputs { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public ITaskItem[] Expanded { get; set; } = [];
        public override bool Execute() { Expanded = Inputs ?? []; return true; }
    }

    public class GetDefaultResourceLanguage : Task
    {
        public string? AppxManifest { get; set; }
        public string? SourceAppxManifest { get; set; }
        public string? DefaultLanguage { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public string DefaultResourceLanguage { get; set; } = "en-US";
        public override bool Execute() { DefaultResourceLanguage = DefaultLanguage ?? "en-US"; return true; }
    }

    public class GetPackageArchitecture : Task
    {
        public string? PlatformTarget { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public string Architecture { get; set; } = "x64";
        public override bool Execute() { Architecture = PlatformTarget ?? "x64"; return true; }
    }

    public class GetSdkFileFullPath : Task
    {
        public string? FileName { get; set; }
        [Output] public string? FullFilePath { get; set; }
        public string? FileArchitecture { get; set; }
        public bool RequireExeExtension { get; set; }
        public string? TargetPlatformSdkRootOverride { get; set; }
        public string? SDKIdentifier { get; set; }
        public string? SDKVersion { get; set; }
        public string? TargetPlatformIdentifier { get; set; }
        public string? TargetPlatformVersion { get; set; }
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class GetSdkPropertyValue : Task
    {
        public string? PropertyName { get; set; }
        public string? TargetPlatformSdkRootOverride { get; set; }
        public string? SDKIdentifier { get; set; }
        public string? SDKVersion { get; set; }
        public string? TargetPlatformIdentifier { get; set; }
        public string? TargetPlatformVersion { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public string PropertyValue { get; set; } = "";
        public override bool Execute() => true;
    }

    public class RemovePayloadDuplicates : Task
    {
        public ITaskItem[]? Inputs { get; set; }
        public string? ProjectName { get; set; }
        public string? Platform { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public ITaskItem[] Filtered { get; set; } = [];
        public override bool Execute() { Filtered = Inputs ?? []; return true; }
    }

    public class RemoveRedundantXamlFilesFromSdkPayload : Task
    {
        public ITaskItem[]? Inputs { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public ITaskItem[] Filtered { get; set; } = [];
        public override bool Execute() { Filtered = Inputs ?? []; return true; }
    }

    public class ValidateConfiguration : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }
}

namespace Microsoft.Build.Packaging.Pri.Tasks
{
    public class ExpandPriContent : Task
    {
        public ITaskItem[]? Inputs { get; set; }
        public string? MakePriExeFullPath { get; set; }
        public string? MakePriExtensionPath { get; set; }
        public string? IntermediateDirectory { get; set; }
        public string? AdditionalMakepriExeParameters { get; set; }
        public string? ExcludeXamlFromLibraryLayoutsWhenXbfIsPresent { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public ITaskItem[] Expanded { get; set; } = [];
        [Output] public ITaskItem[] IntermediateFileWrites { get; set; } = [];
        public override bool Execute() => true;
    }

    public class CreatePriConfigXmlForSplitting : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class CreatePriConfigXmlForMainPackageFileMap : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class CreatePriConfigXmlForFullIndex : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class CreatePriFilesForPortableLibraries : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class GenerateMainPriConfigurationFile : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class GeneratePriConfigurationFiles : Task
    {
        public string? UnfilteredLayoutResfilesPath { get; set; }
        public string? FilteredLayoutResfilesPath { get; set; }
        public string? VsTelemetrySession { get; set; }
        [Output] public ITaskItem[] AdditionalResourceResFiles { get; set; } = [];
        public override bool Execute() => true;
    }

    public class GenerateProjectPriFile : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class RemoveDuplicatePriFiles : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }

    public class UpdateMainPackageFileMap : Task
    {
        public string? VsTelemetrySession { get; set; }
        public override bool Execute() => true;
    }
}
