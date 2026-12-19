using JBM_Cryptography;
using JBMDatabase.UnitOfWork;
using Test_JBM_Cryptografy.BusinessClass;
using Test_JBM_Cryptografy.Context;

namespace Test_JBM_Cryptografy
{
    public class Test_Cryptography
    {
        #region SETUP/TEARDOWN
        JBM_TestContext Context;
        public HistoryBusinessTest Business;
        public IUoW UoW;

        [SetUp]
        public void Setup()
        {
            GlobalTools.CreateUoW(JBMDatabase.Enum.DatabaseOptions.SqlServer);
            Context = GlobalTools.Context;
            UoW = GlobalTools.GetUoW();
            Business = new(UoW);
        }


        [TearDown]
        public void Teardown()
        {
            Context.Dispose();
        }
        #endregion

        #region Hash Creation  Sucess
        [Test]
        public async Task HashCreate_Success()
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            PasswordVerificationResult passResult = passwordHasher.VerifyHashedPassword(typedPassword, storedHash);
            CryptographyEntity cryptographyEntity = new CryptographyEntity()
            {
                UserId = Guid.NewGuid(),
                PasswordHash = storedHash
            };

            var added = await Business.AddHistoryAsync<CryptographyEntity>(cryptographyEntity);
            var saved = await Business.CommitAsync(added);

            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.Success));
            Assert.That(saved, Is.True);
        }

        [TestCase(700_000)]
        [TestCase(800_000)]
        [TestCase(900_000)]
        public void HashCreateRehashNeeded_Iterations_Success(int iterations)
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            PasswordHasherOptions options = new PasswordHasherOptions{ Iterations = iterations };
            PasswordHasher passwordHasher2 = new PasswordHasher(options);
            PasswordVerificationResult passResult = passwordHasher2.VerifyHashedPassword(typedPassword, storedHash);

            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.SuccessRehashNeeded));
        }

        [TestCase(33)]
        [TestCase(34)]
        [TestCase(35)]
        public void HashCreateRehashNeeded_HashSizeInBytes_Success(int hashSizeInBytes)
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            PasswordHasherOptions options = new PasswordHasherOptions{ HashSizeInBytes = hashSizeInBytes };
            PasswordHasher passwordHasher2 = new PasswordHasher(options);
            PasswordVerificationResult passResult = passwordHasher2.VerifyHashedPassword(typedPassword, storedHash);

            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.SuccessRehashNeeded));
        }

        [TestCase(17)]
        [TestCase(18)]
        [TestCase(19)]
        public void HashCreateRehashNeeded_SaltSizeInBytes_Success(int saltSizeInBytes)
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            PasswordHasherOptions options = new PasswordHasherOptions{ SaltSizeInBytes = saltSizeInBytes };
            PasswordHasher passwordHasher2 = new PasswordHasher(options);
            PasswordVerificationResult passResult = passwordHasher2.VerifyHashedPassword(typedPassword, storedHash);

            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.SuccessRehashNeeded));
        }

        [TestCase(700_000,33,17)]
        [TestCase(800_000,34,18)]
        [TestCase(1_000_000,40,19)]
        public void HashCreateRehashNeeded_AllNewOptions_Success(int iterations, int hashSizeInBytes, int saltSizeInBytes)
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            PasswordHasherOptions options = new PasswordHasherOptions{ Iterations = iterations, HashSizeInBytes = hashSizeInBytes, SaltSizeInBytes = saltSizeInBytes };
            PasswordHasher passwordHasher2 = new PasswordHasher(options);
            PasswordVerificationResult passResult = passwordHasher2.VerifyHashedPassword(typedPassword, storedHash);

            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.SuccessRehashNeeded));
        }
        #endregion

        #region Hash Creation FAIL
        [Test]
        public void HashCreate_TypedPasswordNull_ArgumentNullException()
        {
            PasswordHasher passwordHasher = new PasswordHasher();

            var exception = Assert.Throws<ArgumentNullException>(() => passwordHasher.HashPassword(null!));
            Assert.That(exception!.ParamName, Is.EqualTo("typedPassword"));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void HashCreate_TypedPasswordWhiteSpace_ArgumentNullException(string typedPassword)
        {
            PasswordHasher passwordHasher = new PasswordHasher();

            var exception = Assert.Throws<ArgumentException>(() => passwordHasher.HashPassword(typedPassword));
            Assert.That(exception!.ParamName, Is.EqualTo("typedPassword"));
        }

        [Test]
        public void HashCreate_TypedPasswordEmpty_ArgumentNullException()
        {
            PasswordHasher passwordHasher = new PasswordHasher();

            var exception = Assert.Throws<ArgumentException>(() => passwordHasher.HashPassword(string.Empty));
            Assert.That(exception!.ParamName, Is.EqualTo("typedPassword"));
        }
        #endregion

        #region Verification FAIL
        [Test]
        public void VerifyHashedPassword_WrongPassword_Fail()
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            PasswordVerificationResult passResult = passwordHasher.VerifyHashedPassword("wrongPassword", storedHash);

            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.Failed));
        }
        [Test]
        public void VerifyHashedPassword_WrongHash_Fail()
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);
            string storedHash2 = passwordHasher.HashPassword("newPassword");

            PasswordVerificationResult passResult = passwordHasher.VerifyHashedPassword(typedPassword, storedHash2);

            Assert.That(storedHash, Is.Not.EqualTo(storedHash2));
            Assert.That(passResult, Is.EqualTo(PasswordVerificationResult.Failed));
        }

        [Test]
        public void VerifyHashedPassword_TypedPasswordNull_ArgumentNullException()
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            var exception = Assert.Throws<ArgumentNullException>(() => passwordHasher.VerifyHashedPassword(null!, storedHash));
            Assert.That(exception!.ParamName, Is.EqualTo("typedPassword"));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void VerifyHashedPassword_TypedPasswordWhiteSpace_ArgumentNullException(string typedPasswordTest)
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            var exception = Assert.Throws<ArgumentException>(() => passwordHasher.VerifyHashedPassword(typedPasswordTest, storedHash));
            Assert.That(exception!.ParamName, Is.EqualTo("typedPassword"));
        }

        [Test]
        public void VerifyHashedPassword_TypedPasswordEmpty_ArgumentNullException()
        {
            string typedPassword = "PasSTesT182&@";
            PasswordHasher passwordHasher = new PasswordHasher();
            string storedHash = passwordHasher.HashPassword(typedPassword);

            var exception = Assert.Throws<ArgumentException>(() => passwordHasher.VerifyHashedPassword(string.Empty, storedHash));
            Assert.That(exception!.ParamName, Is.EqualTo("typedPassword"));
        }
        #endregion
    }
}
