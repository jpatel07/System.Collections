extern alias study;
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Xunit;

namespace System.Collections.Tests
{
    public static class BitArray_CtorTests
    {
        private const int BitsPerByte = 8;
        private const int BitsPerInt32 = 32;

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(BitsPerByte)]
        [InlineData(BitsPerByte * 2)]
        [InlineData(BitsPerInt32)]
        [InlineData(BitsPerInt32 * 2)]
        [InlineData(200)]
        [InlineData(65551)]
        public static void Ctor_Int(int length)
        {
            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(length);
            Assert.Equal(length, bitArray.Length);
            for (int i = 0; i < bitArray.Length; i++)
            {
                Assert.False(bitArray[i]);
                Assert.False(bitArray.Get(i));
            }
            ICollection collection = bitArray;
            Assert.Equal(length, collection.Count);
            Assert.False(collection.IsSynchronized);
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(1, false)]
        [InlineData(BitsPerByte, true)]
        [InlineData(BitsPerByte, false)]
        [InlineData(BitsPerByte * 2, true)]
        [InlineData(BitsPerByte * 2, false)]
        [InlineData(BitsPerInt32, true)]
        [InlineData(BitsPerInt32, false)]
        [InlineData(BitsPerInt32 * 2, true)]
        [InlineData(BitsPerInt32 * 2, false)]
        [InlineData(200, true)]
        [InlineData(200, false)]
        [InlineData(65551, true)]
        [InlineData(65551, false)]
        public static void Ctor_Int_Bool(int length, bool defaultValue)
        {
            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(length, defaultValue);
            Assert.Equal(length, bitArray.Length);
            for (int i = 0; i < bitArray.Length; i++)
            {
                Assert.Equal(defaultValue, bitArray[i]);
                Assert.Equal(defaultValue, bitArray.Get(i));
            }
            ICollection collection = bitArray;
            Assert.Equal(length, collection.Count);
            Assert.False(collection.IsSynchronized);
        }

        [Fact]
        public static void Ctor_Int_Bool_ShouldNotLeaveDirtyBits()
        {
            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(33, true);
            bitArray.RightShift(31);

            Assert.True(bitArray[0]);
            Assert.True(bitArray[1]);
            Assert.False(bitArray[2]);
        }

        [Fact]
        public static void Ctor_Int_NegativeLength_ThrowsArgumentOutOfRangeException()
        {
            AssertExtensions.Throws<ArgumentOutOfRangeException>("length", () => new study::System.Collections.BitArray(-1));
            AssertExtensions.Throws<ArgumentOutOfRangeException>("length", () => new study::System.Collections.BitArray(-1, false));
        }

        public static IEnumerable<object[]> Ctor_BoolArray_TestData()
        {
            Random rnd = new Random(0);

            yield return new object[] { new bool[0] };
            foreach (int size in new[] { 1, BitsPerByte, BitsPerByte * 2, BitsPerInt32, BitsPerInt32 * 2, BitsPerInt32 * 4, BitsPerInt32 * 8, BitsPerInt32 * 16})
            {
                yield return new object[] { Enumerable.Repeat(true, size).ToArray() };
                yield return new object[] { Enumerable.Repeat(false, size).ToArray() };
                yield return new object[] { Enumerable.Range(0, size).Select(x => x % 2 == 0).ToArray() };

                bool[] random = new bool[size];
                for (int i = 0; i < random.Length; i++)
                {
                    random[i] = rnd.Next(0, 2) == 0;
                }

                yield return new object[] { random };
            }
        }

        [Theory]
        [MemberData(nameof(Ctor_BoolArray_TestData))]
        public static void Ctor_BoolArray(bool[] values)
        {
            AssertBitArray(new study::System.Collections.BitArray(values), values);
        }

        [Theory]
        [MemberData(nameof(Ctor_BoolArray_TestData))]
        public static void Ctor_BoolSpan(bool[] values)
        {
            AssertBitArray(new study::System.Collections.BitArray(values.AsSpan()), values);
        }

        [Fact]
        public static void Ctor_NullBoolArray_ThrowsArgumentNullException()
        {
            AssertExtensions.Throws<ArgumentNullException>("values", () => new study::System.Collections.BitArray((bool[])null));
        }

        public static IEnumerable<object[]> Ctor_BitArray_TestData()
        {
            yield return new object[] { "bool[](empty)", new study::System.Collections.BitArray(new bool[0]) };
            yield return new object[] { "byte[](empty)", new study::System.Collections.BitArray(new byte[0]) };
            yield return new object[] { "int[](empty)", new study::System.Collections.BitArray(new int[0]) };

            foreach (int size in new[] { 1, BitsPerByte, BitsPerByte * 2, BitsPerInt32, BitsPerInt32 * 2 })
            {
                yield return new object[] { "length", new study::System.Collections.BitArray(size) };
                yield return new object[] { "length|default(true)", new study::System.Collections.BitArray(size, true) };
                yield return new object[] { "length|default(false)", new study::System.Collections.BitArray(size, false) };
                yield return new object[] { "bool[](all)", new study::System.Collections.BitArray(Enumerable.Repeat(true, size).ToArray()) };
                yield return new object[] { "bool[](none)", new study::System.Collections.BitArray(Enumerable.Repeat(false, size).ToArray()) };
                yield return new object[] { "bool[](alternating)", new study::System.Collections.BitArray(Enumerable.Range(0, size).Select(x => x % 2 == 0).ToArray()) };
                if (size >= BitsPerByte)
                {
                    yield return new object[] { "byte[](all)", new study::System.Collections.BitArray(Enumerable.Repeat((byte)0xff, size / BitsPerByte).ToArray()) };
                    yield return new object[] { "byte[](none)", new study::System.Collections.BitArray(Enumerable.Repeat((byte)0x00, size / BitsPerByte).ToArray()) };
                    yield return new object[] { "byte[](alternating)", new study::System.Collections.BitArray(Enumerable.Repeat((byte)0xaa, size / BitsPerByte).ToArray()) };
                }
                if (size >= BitsPerInt32)
                {
                    yield return new object[] { "int[](all)", new study::System.Collections.BitArray(Enumerable.Repeat(unchecked((int)0xffffffff), size / BitsPerInt32).ToArray()) };
                    yield return new object[] { "int[](none)", new study::System.Collections.BitArray(Enumerable.Repeat(0x00000000, size / BitsPerInt32).ToArray()) };
                    yield return new object[] { "int[](alternating)", new study::System.Collections.BitArray(Enumerable.Repeat(unchecked((int)0xaaaaaaaa), size / BitsPerInt32).ToArray()) };
                }
            }
        }

        [Theory]
        [MemberData(nameof(Ctor_BitArray_TestData))]
        public static void Ctor_BitArray(string label, study::System.Collections.BitArray bits)
        {
            _ = label;

            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(bits);
            Assert.Equal(bits.Length, bitArray.Length);
            for (int i = 0; i < bitArray.Length; i++)
            {
                Assert.Equal(bits[i], bitArray[i]);
                Assert.Equal(bits[i], bitArray.Get(i));
            }
            ICollection collection = bitArray;
            Assert.Equal(bits.Length, collection.Count);
            Assert.False(collection.IsSynchronized);
        }

        [Fact]
        public static void Ctor_NullBitArray_ThrowsArgumentNullException()
        {
            AssertExtensions.Throws<ArgumentNullException>("bits", () => new study::System.Collections.BitArray((study::System.Collections.BitArray)null));
        }

        public static IEnumerable<object[]> Ctor_IntArray_TestData()
        {
            yield return new object[] { new int[0], new bool[0] };
            foreach (int size in new[] { 1, 10 })
            {
                yield return new object[] { Enumerable.Repeat(unchecked((int)0xffffffff), size).ToArray(), Enumerable.Repeat(true, size * BitsPerInt32).ToArray() };
                yield return new object[] { Enumerable.Repeat(0x00000000, size).ToArray(), Enumerable.Repeat(false, size * BitsPerInt32).ToArray() };
                yield return new object[] { Enumerable.Repeat(unchecked((int)0xaaaaaaaa), size).ToArray(), Enumerable.Range(0, size * BitsPerInt32).Select(i => i % 2 == 1).ToArray() };
            }
        }

        [Theory]
        [MemberData(nameof(Ctor_IntArray_TestData))]
        public static void Ctor_IntArray(int[] array, bool[] expected)
        {
            AssertBitArray(new study::System.Collections.BitArray(array), expected);
        }

        [Theory]
        [MemberData(nameof(Ctor_IntArray_TestData))]
        public static void Ctor_IntSpan(int[] array, bool[] expected)
        {
            AssertBitArray(new study::System.Collections.BitArray(array.AsSpan()), expected);
        }

        [Fact]
        public static void Ctor_NullIntArray_ThrowsArgumentNullException()
        {
            AssertExtensions.Throws<ArgumentNullException>("values", () => new study::System.Collections.BitArray((int[])null));
        }

        [Fact]
        public static void Ctor_LargeIntArrayOverflowingBitArray_ThrowsArgumentException()
        {
            AssertExtensions.Throws<ArgumentException>("values", () => new study::System.Collections.BitArray(new int[int.MaxValue / BitsPerInt32 + 1 ]));
        }

        public static IEnumerable<object[]> Ctor_ByteArray_TestData()
        {
            yield return new object[] { new byte[0], new bool[0] };
            foreach (int size in new[] { 1, 2, 3, BitsPerInt32 / BitsPerByte, 2 * BitsPerInt32 / BitsPerByte })
            {
                yield return new object[] { Enumerable.Repeat((byte)0xff, size).ToArray(), Enumerable.Repeat(true, size * BitsPerByte).ToArray() };
                yield return new object[] { Enumerable.Repeat((byte)0x00, size).ToArray(), Enumerable.Repeat(false, size * BitsPerByte).ToArray() };
                yield return new object[] { Enumerable.Repeat((byte)0xaa, size).ToArray(), Enumerable.Range(0, size * BitsPerByte).Select(i => i % 2 == 1).ToArray() };
            }
        }

        [Theory]
        [MemberData(nameof(Ctor_ByteArray_TestData))]
        public static void Ctor_ByteArray(byte[] bytes, bool[] expected)
        {
            AssertBitArray(new study::System.Collections.BitArray(bytes), expected);
        }

        [Theory]
        [MemberData(nameof(Ctor_ByteArray_TestData))]
        public static void Ctor_ByteSpan(byte[] bytes, bool[] expected)
        {
            AssertBitArray(new study::System.Collections.BitArray(bytes.AsSpan()), expected);
        }

        [Fact]
        public static void Ctor_NullByteArray_ThrowsArgumentNullException()
        {
            AssertExtensions.Throws<ArgumentNullException>("bytes", () => new study::System.Collections.BitArray((byte[])null));
        }

        [Fact]
        public static void Ctor_LargeByteArrayOverflowingBitArray_ThrowsArgumentException()
        {
            AssertExtensions.Throws<ArgumentException>("bytes", () => new study::System.Collections.BitArray(new byte[int.MaxValue / BitsPerByte + 1 ]));
        }

        [Fact]
        public static void Ctor_EmptySpans()
        {
            Assert.Empty(new study::System.Collections.BitArray(default(ReadOnlySpan<bool>)));
            Assert.Empty(new study::System.Collections.BitArray(default(ReadOnlySpan<byte>)));
            Assert.Empty(new study::System.Collections.BitArray(default(ReadOnlySpan<int>)));
        }

        [Fact]
        public static void Ctor_SpanSlices_IgnoreElementsOutsideSlice()
        {
            bool[] boolValuesWithSentinels = [false, true, false, true, true, false];
            AssertBitArray(new study::System.Collections.BitArray(boolValuesWithSentinels.AsSpan(1, 4)), [true, false, true, true]);

            byte[] byteValuesWithSentinels = [0xFF, 0x01, 0x80, 0xFF];
            AssertBitArray(
                new study::System.Collections.BitArray(byteValuesWithSentinels.AsSpan(1, 2)),
                [true, false, false, false, false, false, false, false,
                 false, false, false, false, false, false, false, true]);

            int[] intValuesWithSentinels = [-1, 1, int.MinValue, -1];
            bool[] expected = new bool[BitsPerInt32 * 2];
            expected[0] = true;
            expected[^1] = true;
            AssertBitArray(new study::System.Collections.BitArray(intValuesWithSentinels.AsSpan(1, 2)), expected);
        }

        [Fact]
        public static void Ctor_StackAllocatedSpans_CopyValuesFromStackMemory()
        {
            ReadOnlySpan<bool> boolValues = stackalloc bool[] { true, false, true };
            AssertBitArray(new study::System.Collections.BitArray(boolValues), boolValues);

            ReadOnlySpan<byte> byteValues = stackalloc byte[] { 0x01, 0x80 };
            AssertBitArray(
                new study::System.Collections.BitArray(byteValues),
                [true, false, false, false, false, false, false, false,
                 false, false, false, false, false, false, false, true]);

            ReadOnlySpan<int> intValues = stackalloc int[] { 1, int.MinValue };
            bool[] expected = new bool[BitsPerInt32 * 2];
            expected[0] = true;
            expected[^1] = true;
            AssertBitArray(new study::System.Collections.BitArray(intValues), expected);
        }

        [Fact]
        public static void Ctor_SpansAreCopied()
        {
            bool[] boolValues = [true];
            study::System.Collections.BitArray boolBits = new study::System.Collections.BitArray(boolValues.AsSpan());
            boolValues[0] = false;
            Assert.True(boolBits[0]);

            byte[] byteValues = [0x01];
            study::System.Collections.BitArray byteBits = new study::System.Collections.BitArray(byteValues.AsSpan());
            byteValues[0] = 0;
            Assert.True(byteBits[0]);

            int[] intValues = [1];
            study::System.Collections.BitArray intBits = new study::System.Collections.BitArray(intValues.AsSpan());
            intValues[0] = 0;
            Assert.True(intBits[0]);
        }

        // STUDY-PROJECT NOTE: Ctor_BoolSpan_DoesNotReadPastEnd removed. It used BoundedMemory<T>,
        // a guard-page allocator (Common/tests/TestUtilities/System/Buffers) built on native
        // VirtualAlloc/mmap interop to catch buffer over-reads. That's test infrastructure for
        // CI hardening, not something that helps with reading BitArray's own source, so it
        // wasn't vendored.

        [Theory]
        [InlineData(3)]
        [InlineData(35)]
        [InlineData(64)]
        [InlineData(67)]
        [InlineData(100)]
        public static void Ctor_BoolSpan_NonCanonicalTrueValues(int length)
        {
            byte[] underlyingValues = new byte[length];
            for (int i = 0; i < underlyingValues.Length; i++)
            {
                underlyingValues[i] = (byte)(i % 4);
            }

            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(MemoryMarshal.Cast<byte, bool>(underlyingValues));
            Assert.Equal(underlyingValues.Length, bitArray.Length);
            for (int i = 0; i < underlyingValues.Length; i++)
            {
                Assert.Equal(underlyingValues[i] != 0, bitArray[i]);
            }
        }

        [Fact]
        public static void Ctor_Simple_Method_Tests()
        {
            int length = 0;
            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(length);

            Assert.NotNull(bitArray.SyncRoot);
            Assert.False(bitArray.IsSynchronized);
            Assert.False(bitArray.IsReadOnly);
            Assert.Equal(bitArray, bitArray.Clone());
        }

        [Fact]
        public static void Clone_LongLength_Works()
        {
            study::System.Collections.BitArray bitArray = new study::System.Collections.BitArray(int.MaxValue - 30);
            study::System.Collections.BitArray clone = (study::System.Collections.BitArray)bitArray.Clone();

            Assert.Equal(bitArray.Length, clone.Length);
        }

        private static void AssertBitArray(study::System.Collections.BitArray bitArray, ReadOnlySpan<bool> expected)
        {
            Assert.Equal(expected.Length, bitArray.Length);
            for (int i = 0; i < bitArray.Length; i++)
            {
                Assert.Equal(expected[i], bitArray[i]);
                Assert.Equal(expected[i], bitArray.Get(i));
            }

            ICollection collection = bitArray;
            Assert.Equal(expected.Length, collection.Count);
            Assert.False(collection.IsSynchronized);
        }
    }
}
