// STUDY-PROJECT SHIM: minimal stand-ins for the test-categorization attributes and
// PlatformDetection helper that upstream dotnet/runtime tests get from the internal
// "Microsoft.DotNet.XUnitExtensions" Arcade package and Common/tests/System/PlatformDetection.cs
// (a large multi-OS-partial file). Neither is publicly available/needed outside the full repo,
// so these give the tests something to bind to instead of skipping/gating on CI-specific concerns.

using System;
using System.Reflection;

namespace System
{
    public static class PlatformDetection
    {
        public static bool IsDebuggerTypeProxyAttributeSupported => true;
        public static bool IsPreciseGcSupported => true;
        public static bool IsNonZeroLowerBoundArraySupported => true;
        public static bool IsRiscV64Process => System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture == System.Runtime.InteropServices.Architecture.RiscV64;
        public static bool IsInvariantGlobalization =>
            AppContext.TryGetSwitch("System.Globalization.Invariant", out bool isInvariant) && isInvariant;
    }

    [Flags]
    public enum TargetFrameworkMonikers
    {
        None = 0,
        NetFramework = 1,
    }
}

namespace Xunit
{
    [Flags]
    public enum TestRuntimes
    {
        None = 0,
        Mono = 1,
    }

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public sealed class OuterLoopAttribute : Attribute
    {
        public OuterLoopAttribute() { }
        public OuterLoopAttribute(string reason) { }
    }

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public sealed class ActiveIssueAttribute : Attribute
    {
        public ActiveIssueAttribute(string issue, TestRuntimes runtimes = TestRuntimes.None) { }
        public ActiveIssueAttribute(string issue, TestPlatforms platforms) { }
    }

    [Flags]
    public enum TestPlatforms
    {
        None = 0,
        Windows = 1,
        Linux = 2,
        OSX = 4,
        Any = ~0,
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class SkipOnTargetFrameworkAttribute : Attribute
    {
        public SkipOnTargetFrameworkAttribute(TargetFrameworkMonikers frameworks, string reason = null) { }
    }

    public sealed class ConditionalFactAttribute : FactAttribute
    {
        public ConditionalFactAttribute(Type calleeType, string conditionMemberName)
        {
            if (!ConditionalTestHelper.Evaluate(calleeType, conditionMemberName))
            {
                Skip = $"Condition not met: {calleeType.Name}.{conditionMemberName}";
            }
        }
    }

    public sealed class ConditionalTheoryAttribute : TheoryAttribute
    {
        public ConditionalTheoryAttribute(Type calleeType, string conditionMemberName)
        {
            if (!ConditionalTestHelper.Evaluate(calleeType, conditionMemberName))
            {
                Skip = $"Condition not met: {calleeType.Name}.{conditionMemberName}";
            }
        }
    }

    internal static class ConditionalTestHelper
    {
        public static bool Evaluate(Type type, string memberName)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy;

            PropertyInfo? property = type.GetProperty(memberName, flags);
            if (property != null)
            {
                return (bool)property.GetValue(null)!;
            }

            FieldInfo? field = type.GetField(memberName, flags);
            if (field != null)
            {
                return (bool)field.GetValue(null)!;
            }

            MethodInfo? method = type.GetMethod(memberName, flags, Type.EmptyTypes);
            if (method != null)
            {
                return (bool)method.Invoke(null, null)!;
            }

            throw new InvalidOperationException($"Could not find condition member '{memberName}' on '{type}'.");
        }
    }
}
