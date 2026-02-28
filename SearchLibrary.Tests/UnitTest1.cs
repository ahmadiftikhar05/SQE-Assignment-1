using NUnit.Framework;
using SearchLibrary;

namespace SearchLibrary.Tests
{
    [TestFixture]
    public class UnitTest1
    {
        // ==============================
        // 🔵 LINEAR SEARCH – MC/DC
        // ==============================

        [Test]
        public void LinearSearch_ElementFound_FirstPosition()
        {
            int[] arr = { 5, 10, 15 };
            int result = LinearSearch.Search(arr, 5);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void LinearSearch_ElementFound_LastPosition()
        {
            int[] arr = { 5, 10, 15 };
            int result = LinearSearch.Search(arr, 15);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void LinearSearch_ElementNotFound()
        {
            int[] arr = { 5, 10, 15 };
            int result = LinearSearch.Search(arr, 100);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void LinearSearch_EmptyArray()
        {
            int[] arr = { };
            int result = LinearSearch.Search(arr, 5);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void LinearSearch_SingleElement_Found()
        {
            int[] arr = { 7 };
            int result = LinearSearch.Search(arr, 7);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void LinearSearch_SingleElement_NotFound()
        {
            int[] arr = { 7 };
            int result = LinearSearch.Search(arr, 3);
            Assert.That(result, Is.EqualTo(-1));
        }

        // ==============================
        // 🔵 BINARY SEARCH – MC/DC
        // ==============================

        [Test]
        public void BinarySearch_Found_Middle()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = BinarySearch.Search(arr, 5);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void BinarySearch_Found_Left()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = BinarySearch.Search(arr, 1);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void BinarySearch_Found_Right()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = BinarySearch.Search(arr, 9);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void BinarySearch_NotFound_LessThanAll()
        {
            int[] arr = { 10, 20, 30 };
            int result = BinarySearch.Search(arr, 5);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_NotFound_GreaterThanAll()
        {
            int[] arr = { 10, 20, 30 };
            int result = BinarySearch.Search(arr, 40);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_EmptyArray()
        {
            int[] arr = { };
            int result = BinarySearch.Search(arr, 5);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void BinarySearch_SingleElement_Found()
        {
            int[] arr = { 8 };
            int result = BinarySearch.Search(arr, 8);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void BinarySearch_SingleElement_NotFound()
        {
            int[] arr = { 8 };
            int result = BinarySearch.Search(arr, 2);
            Assert.That(result, Is.EqualTo(-1));
        }

        // ==============================
        // 🔵 JUMP SEARCH – MC/DC
        // ==============================

        [Test]
        public void JumpSearch_Found_FirstBlock()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = JumpSearch.Search(arr, 3);
            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void JumpSearch_Found_LastBlock()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = JumpSearch.Search(arr, 9);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void JumpSearch_NotFound()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = JumpSearch.Search(arr, 100);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void JumpSearch_EmptyArray()
        {
            int[] arr = { };
            int result = JumpSearch.Search(arr, 5);
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void JumpSearch_SingleElement_Found()
        {
            int[] arr = { 10 };
            int result = JumpSearch.Search(arr, 10);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void JumpSearch_SingleElement_NotFound()
        {
            int[] arr = { 10 };
            int result = JumpSearch.Search(arr, 2);
            Assert.That(result, Is.EqualTo(-1));
        }
    }
}