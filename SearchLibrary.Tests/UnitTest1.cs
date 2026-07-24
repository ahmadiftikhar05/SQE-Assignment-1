using NUnit.Framework;
using SearchLibrary;

namespace SearchLibrary.Tests
{
    // ==============================
    // 🔵 LINEAR SEARCH – MC/DC
    // ==============================
    [TestFixture]
    public class LinearSearchTests
    {
        private ISearchAlgorithm _search = null!;

        [SetUp]
        public void Setup()
        {
            _search = new LinearSearch();
        }

        [Test]
        public void LinearSearch_ElementFound_FirstPosition()
        {
            int[] arr = { 5, 10, 15 };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(0));
        }

        [Test]
        public void LinearSearch_ElementFound_LastPosition()
        {
            int[] arr = { 5, 10, 15 };
            Assert.That(_search.Search(arr, 15), Is.EqualTo(2));
        }

        [Test]
        public void LinearSearch_ElementNotFound()
        {
            int[] arr = { 5, 10, 15 };
            Assert.That(_search.Search(arr, 100), Is.EqualTo(-1));
        }

        [Test]
        public void LinearSearch_EmptyArray()
        {
            int[] arr = { };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(-1));
        }

        [Test]
        public void LinearSearch_SingleElement_Found()
        {
            int[] arr = { 7 };
            Assert.That(_search.Search(arr, 7), Is.EqualTo(0));
        }

        [Test]
        public void LinearSearch_SingleElement_NotFound()
        {
            int[] arr = { 7 };
            Assert.That(_search.Search(arr, 3), Is.EqualTo(-1));
        }

        // ==============================
        // ❌ FAILING TEST CASES
        // ==============================

        [Test, Category("FailingTests")]
        public void LinearSearch_Fail_WrongExpectedIndex()
        {
            // FAILS: element 10 is at index 1, but expects 5
            int[] arr = { 5, 10, 15 };
            Assert.That(_search.Search(arr, 10), Is.EqualTo(5));
        }

        [Test, Category("FailingTests")]
        public void LinearSearch_Fail_ExpectsFoundWhenNotPresent()
        {
            // FAILS: 99 is not in array, but expects index 0
            int[] arr = { 1, 2, 3, 4, 5 };
            Assert.That(_search.Search(arr, 99), Is.EqualTo(0));
        }
    }

    // ==============================
    // 🔵 BINARY SEARCH – MC/DC + ORDER TESTS
    // ==============================
    [TestFixture]
    public class BinarySearchTests
    {
        private ISearchAlgorithm _search = null!;

        [SetUp]
        public void Setup()
        {
            _search = new BinarySearch();
        }

        [Test]
        public void BinarySearch_Found_Middle()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(2));
        }

        [Test]
        public void BinarySearch_Found_Left()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 1), Is.EqualTo(0));
        }

        [Test]
        public void BinarySearch_Found_Right()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 9), Is.EqualTo(4));
        }

        [Test]
        public void BinarySearch_NotFound_LessThanAll()
        {
            int[] arr = { 10, 20, 30 };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_NotFound_GreaterThanAll()
        {
            int[] arr = { 10, 20, 30 };
            Assert.That(_search.Search(arr, 40), Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_EmptyArray()
        {
            int[] arr = { };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_SingleElement_Found()
        {
            int[] arr = { 8 };
            Assert.That(_search.Search(arr, 8), Is.EqualTo(0));
        }

        [Test]
        public void BinarySearch_SingleElement_NotFound()
        {
            int[] arr = { 8 };
            Assert.That(_search.Search(arr, 2), Is.EqualTo(-1));
        }

        // ORDER-DEPENDENT tests (array must be sorted ascending)
        [Test]
        public void BinarySearch_LargeArray_Found()
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Assert.That(_search.Search(arr, 7), Is.EqualTo(6));
        }

        [Test]
        public void BinarySearch_TwoElements_Found_First()
        {
            int[] arr = { 3, 9 };
            Assert.That(_search.Search(arr, 3), Is.EqualTo(0));
        }

        [Test]
        public void BinarySearch_TwoElements_Found_Second()
        {
            int[] arr = { 3, 9 };
            Assert.That(_search.Search(arr, 9), Is.EqualTo(1));
        }

        [Test]
        public void BinarySearch_TwoElements_NotFound()
        {
            int[] arr = { 3, 9 };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_AllSameElements_Found()
        {
            int[] arr = { 4, 4, 4, 4, 4 };
            Assert.That(_search.Search(arr, 4), Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void BinarySearch_AllSameElements_NotFound()
        {
            int[] arr = { 4, 4, 4, 4, 4 };
            Assert.That(_search.Search(arr, 7), Is.EqualTo(-1));
        }

        // ==============================
        // ❌ FAILING TEST CASES
        // ==============================

        [Test, Category("FailingTests")]
        public void BinarySearch_Fail_WrongIndexForMiddleElement()
        {
            // FAILS: element 5 is at index 2, but expects 0
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(0));
        }

        [Test, Category("FailingTests")]
        public void BinarySearch_Fail_ExpectsFoundForMissingElement()
        {
            // FAILS: 6 is not in array, expects 3 instead of -1
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 6), Is.EqualTo(3));
        }
    }

    // ==============================
    // 🔵 JUMP SEARCH – MC/DC
    // ==============================
    [TestFixture]
    public class JumpSearchTests
    {
        private ISearchAlgorithm _search = null!;

        [SetUp]
        public void Setup()
        {
            _search = new JumpSearch();
        }

        [Test]
        public void JumpSearch_Found_FirstBlock()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 3), Is.EqualTo(1));
        }

        [Test]
        public void JumpSearch_Found_LastBlock()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 9), Is.EqualTo(4));
        }

        [Test]
        public void JumpSearch_NotFound()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 100), Is.EqualTo(-1));
        }

        [Test]
        public void JumpSearch_EmptyArray()
        {
            int[] arr = { };
            Assert.That(_search.Search(arr, 5), Is.EqualTo(-1));
        }

        [Test]
        public void JumpSearch_SingleElement_Found()
        {
            int[] arr = { 10 };
            Assert.That(_search.Search(arr, 10), Is.EqualTo(0));
        }

        [Test]
        public void JumpSearch_SingleElement_NotFound()
        {
            int[] arr = { 10 };
            Assert.That(_search.Search(arr, 2), Is.EqualTo(-1));
        }

        // ── Branch: arr == null ──
        [Test]
        public void JumpSearch_NullArray_ReturnsMinusOne()
        {
            int[] arr = null!;
            Assert.That(_search.Search(arr, 5), Is.EqualTo(-1));
        }

        // ── Branch: outer while NOT entered (target in first block) ──
        [Test]
        public void JumpSearch_TargetInFirstBlock_NoJump()
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Assert.That(_search.Search(arr, 2), Is.EqualTo(1));
        }

        // ── Branch: target found after multiple block jumps ──
        [Test]
        public void JumpSearch_LargeArray_Found_SecondBlock()
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Assert.That(_search.Search(arr, 7), Is.EqualTo(6));
        }

        // ── Branch: linear scan skipped (target equals block-start element) ──
        [Test]
        public void JumpSearch_TargetAtBlockStart_LinearScanSkipped()
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Assert.That(_search.Search(arr, 4), Is.EqualTo(3));
        }

        // ── Branch: element not found after linear scan exhausts block ──
        [Test]
        public void JumpSearch_NotFound_BetweenElements()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            Assert.That(_search.Search(arr, 6), Is.EqualTo(-1));
        }

        // ── Branch: target greater than all elements → inner if(prev >= n) fires ──
        [Test]
        public void JumpSearch_NotFound_GreaterThanAll()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            Assert.That(_search.Search(arr, 100), Is.EqualTo(-1));
        }

        // ==============================
        // ❌ FAILING TEST CASES
        // ==============================

        [Test, Category("FailingTests")]
        public void JumpSearch_Fail_WrongIndexForFirstBlock()
        {
            // FAILS: element 3 is at index 1, but expects 99
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 3), Is.EqualTo(99));
        }

        [Test, Category("FailingTests")]
        public void JumpSearch_Fail_ExpectsNotFoundWhenPresent()
        {
            // FAILS: element 9 exists at index 4, but expects -1
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.That(_search.Search(arr, 9), Is.EqualTo(-1));
        }
    }
}