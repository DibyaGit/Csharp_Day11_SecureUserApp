using Xunit;
using SecureUserApp;

namespace SecureUserApp.Tests
{
    public class SecurityTests
    {
        [Fact]
        public void CheckHashing()
        {
            string p = "Hello123";
            string h = SecurityHelper.HashPassword(p);
            Assert.NotEqual(p, h);
        }

        [Fact]
        public void CheckEncryption()
        {
            string data = "Secret";
            string enc = SecurityHelper.Encrypt(data);
            string dec = SecurityHelper.Decrypt(enc);
            Assert.Equal(data, dec);
        }

        [Fact]
        public void CheckLogger()
        {
            Logger.Log("Test Log");
            Assert.True(System.IO.File.Exists("application_log.txt"));
        }
    }
}