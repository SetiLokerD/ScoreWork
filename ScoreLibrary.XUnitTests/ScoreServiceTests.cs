using System;
using Xunit;
using ScoreLibrary;

namespace ScoreLibrary.XUnitTests
{
    public class ScoreServiceTests
    {
        private readonly ScoreService _svc = new();
        private readonly ScoreRecord[] _freshData;

        public ScoreServiceTests()
        {
            _freshData = new[]
            {
                new ScoreRecord("Math", 80),
                new ScoreRecord("Physics", 40),
                new ScoreRecord("Math", 30),
                new ScoreRecord("Chemistry", 90),
            };
        }

        [Fact]
        public void Validate_ValidRecord_DoesNotThrow()
        {
            var ex = Record.Exception(() => _svc.ValidateRecord(new ScoreRecord("Math", 50)));
            Assert.Null(ex);
        }

        [Theory]
        [InlineData(null, 50)]
        [InlineData("", 50)]
        [InlineData("   ", 50)]
        [InlineData("Math", -1)]
        [InlineData("Math", 101)]
        public void Validate_InvalidRecord_Throws(string? key, int value)
        {
            var rec = new ScoreRecord(key!, value);
            Assert.ThrowsAny<ArgumentException>(() => _svc.ValidateRecord(rec));
        }

        [Fact]
        public void Validate_NullRecord_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _svc.ValidateRecord(null!));
        }

        [Theory]
        [InlineData(0, "Failed")]
        [InlineData(59, "Failed")]
        [InlineData(60, "Passed")]
        [InlineData(61, "Passed")]
        [InlineData(100, "Passed")]
        public void Evaluate_Boundaries(int value, string expected)
        {
            Assert.Equal(expected, _svc.EvaluateRecord(new ScoreRecord("Math", value)));
        }

        [Fact]
        public void Evaluate_InvalidValue_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _svc.EvaluateRecord(new ScoreRecord("Math", 150)));
        }

        [Fact]
        public void Summarize_EmptyArray_ReturnsZero()
        {
            var (count, sum) = _svc.Summarize(Array.Empty<ScoreRecord>());
            Assert.Equal(0, count);
            Assert.Equal(0, sum);
        }

        [Fact]
        public void Summarize_FreshData_CountsPassedOnly()
        {
            var (count, sum) = _svc.Summarize(_freshData);
            Assert.Equal(2, count);
            Assert.Equal(170, sum);
        }

        [Fact]
        public void Summarize_NullArray_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _svc.Summarize(null!));
        }

        [Fact]
        public void GroupSums_EmptyArray_ReturnsEmpty()
        {
            Assert.Empty(_svc.GroupSums(Array.Empty<ScoreRecord>()));
        }

        [Fact]
        public void GroupSums_FreshData_OrderOfFirstAppearance()
        {
            var result = _svc.GroupSums(_freshData);
            Assert.Equal(new[] { ("Math", 110), ("Physics", 40), ("Chemistry", 90) }, result);
            Assert.Equal(4, _freshData.Length);
            Assert.Equal("Math", _freshData[0].Key);
        }

        [Fact]
        public void GroupSums_SingleElement_ReturnsOneGroup()
        {
            var result = _svc.GroupSums(new[] { new ScoreRecord("A", 10) });
            Assert.Single(result);
            Assert.Equal(("A", 10), result[0]);
        }

        [Fact]
        public void BestCategory_FreshData_ReturnsMath()
        {
            Assert.Equal("Math", _svc.BestCategory(_freshData));
        }

        [Fact]
        public void BestCategory_Tie_ReturnsSmallerOrdinalKey()
        {
            var data = new[]
            {
                new ScoreRecord("Beta", 50),
                new ScoreRecord("Alpha", 50),
            };
            Assert.Equal("Alpha", _svc.BestCategory(data));
        }

        [Fact]
        public void BestCategory_EmptyArray_ReturnsNull()
        {
            Assert.Null(_svc.BestCategory(Array.Empty<ScoreRecord>()));
        }
    }
}