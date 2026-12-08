namespace exam_system.Persistence.Context
{
    public  class SeedAdminSettings
    {
        public const string SectionName = "SeedAdmin";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public string FullName { get; set; } = "System Administrator";
    }
}
