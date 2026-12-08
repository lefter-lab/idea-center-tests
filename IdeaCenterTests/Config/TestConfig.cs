namespace IdeaCenterTests.Config
{
    public static class TestConfig
    {
        public static string BaseUrl =>
            Environment.GetEnvironmentVariable("IDEA_BASE_URL") ?? "http://144.91.123.158:82";

        public static string Email =>
            Environment.GetEnvironmentVariable("IDEA_EMAIL") ?? "ideatest1vv8wb@example.com";

        public static string Password =>
            Environment.GetEnvironmentVariable("IDEA_PASSWORD") ?? "ExSFkWmGZTmsvhzy1!";
    }
}
