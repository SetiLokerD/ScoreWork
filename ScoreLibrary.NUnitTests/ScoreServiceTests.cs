using System;
using NUnit.Framework;
using ScoreLibrary;

namespace ScoreLibrary.NUnitTests
{
    [TestFixture]
    public class ScoreServiceTests
    {
        private ScoreService _svc = null!;
        private ScoreRecord[] _freshData = null!;

        [SetUp]
        public void SetUp()
        {
            _svc = new ScoreService();
            _freshData = new[]
            {
                new ScoreRecord("Math", 80),
                new ScoreRecord("Physics", 40),
                new ScoreRecord("Math", 30),
                new ScoreRecord("Chemistry", 90),
            };
        }

        [Test]
        public void Validate_ValidRecord_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _svc.ValidateRecord(new ScoreRecord("Math", 50)));
        }

        [TestCase(null, 50)]
        [TestCase("", 50)]
        [TestCase("   ", 50)]
        [TestCase("Math", -1)]
        [TestCase("Math", 101)]
        public void Validate_InvalidRecord_Throws(string? key, int value)
        {
            var rec = new ScoreRecord(key!, value);
            Assert.That(() => _svc.ValidateRecord(rec), Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void Validate_NullRecord_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _svc.ValidateRecord(null!));
        }

        [TestCase(0, "Failed")]
        [TestCase(59, "Failed")]
        [TestCase(60, "Passed")]
        [TestCase(61, "Passed")]
        [TestCase(100, "Passed")]
        public void Evaluate_Boundaries(int value, string expected)
        {
            Assert.That(_svc.EvaluateRecord(new ScoreRecord("Math", value)), Is.EqualTo(expected));
        }

        [Test]
        public void Evaluate_InvalidValue_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _svc.EvaluateRecord(new ScoreRecord("Math", 150)));
        }

        [Test]
        public void Summarize_EmptyArray_ReturnsZero()
        {
            var (count, sum) = _svc.Summarize(Array.Empty<ScoreRecord>());
            Assert.That(count, Is.EqualTo(0));
            Assert.That(sum, Is.EqualTo(0));
        }

        [Test]
        public void Summarize_FreshData_CountsPassedOnly()
        {
            var (count, sum) = _svc.Summarize(_freshData);
            Assert.That(count, Is.EqualTo(2));
            Assert.That(sum, Is.EqualTo(170));
        }

        [Test]
        public void Summarize_NullArray_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _svc.Summarize(null!));
        }

        [Test]
        public void GroupSums_EmptyArray_ReturnsEmpty()
        {
            Assert.That(_svc.GroupSums(Array.Empty<ScoreRecord>()), Is.Empty);
        }

        [Test]
        public void GroupSums_FreshData_OrderOfFirstAppearance()
        {
            var result = _svc.GroupSums(_freshData);
            Assert.That(result, Is.EqualTo(new[] { ("Math", 110), ("Physics", 40), ("Chemistry", 90) }));
            Assert.That(_freshData.Length, Is.EqualTo(4));
            Assert.That(_freshData[0].Key, Is.EqualTo("Math"));
        }

        [Test]
        public void GroupSums_SingleElement_ReturnsOneGroup()
        {
            var result = _svc.GroupSums(new[] { new ScoreRecord("A", 10) });
            Assert.That(result, Has.Length.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(("A", 10)));
        }

        [Test]
        public void BestCategory_FreshData_ReturnsMath()
        {
            Assert.That(_svc.BestCategory(_freshData), Is.EqualTo("Math"));
        }

        [Test]
        public void BestCategory_Tie_ReturnsSmallerOrdinalKey()
        {
            var data = new[]
            {
                new ScoreRecord("Beta", 50),
                new ScoreRecord("Alpha", 50),
            };
            Assert.That(_svc.BestCategory(data), Is.EqualTo("Alpha"));
        }

        [Test]
        public void BestCategory_EmptyArray_ReturnsNull()
        {
            Assert.That(_svc.BestCategory(Array.Empty<ScoreRecord>()), Is.Null);
        }
    }
}