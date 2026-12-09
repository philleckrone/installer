using System.Reflection;
using System.Runtime.InteropServices;

#if !STYLEGUIDE
[assembly: AssemblyTitle("Install Phil's tools")]
[assembly: AssemblyDescription("Installs Phil's Paratext plugins")]
[assembly: AssemblyCompany("SIL Global")]
[assembly: AssemblyProduct("Phil's tools for Paratext")]
[assembly: AssemblyCopyright("Copyright (c) 2026 SIL Global")]
[assembly: ComVisible(false)]
// Keep in step with Strings.ToolVersion (3.1 -> 3.1.0.0) and app.manifest's assemblyIdentity.
[assembly: AssemblyVersion("3.27.0.0")]
[assembly: AssemblyFileVersion("3.27.0.0")]
[assembly: AssemblyInformationalVersion("3.25")]
#else
// Install_Style_Guides.exe (/p:Product=StyleGuide). Keep in step with Strings.StyleGuideToolVersion
// (1.0 -> 1.0.0.0) and app.styleguide.manifest's assemblyIdentity.
[assembly: AssemblyTitle("Install Style Guide")]
[assembly: AssemblyDescription("Installs the Style Guide plugin for Paratext")]
[assembly: AssemblyCompany("SIL Global")]
[assembly: AssemblyProduct("Style Guide for Paratext")]
[assembly: AssemblyCopyright("Copyright (c) 2026 SIL Global")]
[assembly: ComVisible(false)]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0")]
#endif
