using dotenv.net;

namespace Configuration
{
    public static class AppConfiguration
    {
        private static IDictionary<string, string> envVars = null;
        static AppConfiguration()
        {
            DotEnv.Load();
            envVars = DotEnv.Read();
        }

        public static string QueueNameSuffix => 
            envVars["QUEUE_NAME_SUFFIX"] 
            ?? throw new InvalidOperationException("QUEUE_NAME_SUFFIX environment variable is not set");

        public static string StorageAccountName => 
            envVars["STORAGE_ACCOUNT_NAME"] 
            ?? throw new InvalidOperationException("STORAGE_ACCOUNT_NAME environment variable is not set");

        public static void ValidateConfiguration()
        {
            try
            {
                _ = QueueNameSuffix;
                _ = StorageAccountName;
                Console.WriteLine("✓ Configuration validation passed");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"✗ Configuration validation failed: {ex.Message}");
                throw;
            }
        }
    }
}