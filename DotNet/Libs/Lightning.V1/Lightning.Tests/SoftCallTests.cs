using System;
using System.Reflection;
using Xunit;
using Lightning;

namespace Lightning.Tests
{
    public enum TestEnum
    {
        Alpha,
        Beta,
        Gamma
    }

    public struct TestStruct
    {
        public int X;
        public int Y;

        public TestStruct(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int Sum() => X + Y;
        public int MultiplyBy(int factor) => (X + Y) * factor;
    }

    public class TestTarget
    {
        public static int StaticAdd(int a, int b) => a + b;
        public int InstanceAdd(int a, int b) => a + b;
        public TestEnum EnumEcho(TestEnum e) => e;
        public int StructParam(TestStruct s) => s.X + s.Y;
        public TestStruct StructReturn(int x, int y) => new TestStruct(x, y);
    }

    public class SoftCallTests
    {
        [Fact]
        public void SoftCall_PrimitiveValues_Works()
        {
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestTarget).GetMethod(nameof(TestTarget.StaticAdd))!;
                call = new SoftCall(method, null, 10, 20);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.Equal(30, (int)result!);
        }

        [Fact]
        public void SoftCall_InstanceMethod_Works()
        {
            TestTarget target = new TestTarget();
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestTarget).GetMethod(nameof(TestTarget.InstanceAdd))!;
                call = new SoftCall(method, target, 5, 7);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.Equal(12, (int)result!);
        }

        [Fact]
        public void SoftCall_EnumParameter_Works()
        {
            TestTarget target = new TestTarget();
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestTarget).GetMethod(nameof(TestTarget.EnumEcho))!;
                call = new SoftCall(method, target, TestEnum.Beta);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.Equal(TestEnum.Beta, (TestEnum)result!);
        }

        [Fact]
        public void SoftCall_StructParameter_Works()
        {
            TestTarget target = new TestTarget();
            TestStruct s = new TestStruct(100, 200);
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestTarget).GetMethod(nameof(TestTarget.StructParam))!;
                call = new SoftCall(method, target, s);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.Equal(300, (int)result!);
        }

        [Fact]
        public void SoftCall_StructInstanceMethod_Works()
        {
            TestStruct s = new TestStruct(3, 4);
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestStruct).GetMethod(nameof(TestStruct.Sum))!;
                // For instance methods on structs, 'this' should be the boxed struct
                call = new SoftCall(method, s);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.Equal(7, (int)result!);
        }

        [Fact]
        public void SoftCall_StructInstanceMethod_WithArgs_Works()
        {
            TestStruct s = new TestStruct(3, 4);
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestStruct).GetMethod(nameof(TestStruct.MultiplyBy))!;
                call = new SoftCall(method, s, 10);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.Equal(70, (int)result!);
        }

        [Fact]
        public void SoftCall_StructReturn_Works()
        {
            TestTarget target = new TestTarget();
            SoftCall? call = null;
            try
            {
                MethodInfo method = typeof(TestTarget).GetMethod(nameof(TestTarget.StructReturn))!;
                call = new SoftCall(method, target, 10, 20);
            }
            catch (Exception ex)
            {
                Assert.Fail($"SoftCall construction failed: {ex.Message}");
            }

            object? result = call.Invoke();
            Assert.IsType<TestStruct>(result);
            TestStruct s = (TestStruct)result!;
            Assert.Equal(10, s.X);
            Assert.Equal(20, s.Y);
        }
    }
}
