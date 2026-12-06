namespace WindowsFormsApplication1
{
    /// <summary>The four departments of the faculty.</summary>
    internal static class Departments
    {
        public const string ComputerScience = "Computer Science";
        public const string InformationSystems = "Information Systems";
        public const string SoftwareEngineering = "Software Engineering";
        public const string InformationTechnology = "Information Technology";

        public static readonly string[] All =
        {
            ComputerScience,
            InformationSystems,
            SoftwareEngineering,
            InformationTechnology
        };
    }
}
