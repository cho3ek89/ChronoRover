using Moq;

using System;
using System.Diagnostics.CodeAnalysis;

namespace ChronoRover.Tests.TestUtils;

[TypeMatcher]
[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
public sealed class AnyToken : ITypeMatcher, IEquatable<AnyToken>
{
    public bool Matches(Type typeArgument) => true;

    public bool Equals(AnyToken other) => false;

    public override bool Equals(object obj) => obj is AnyToken other && Equals(other);

    public override int GetHashCode() => 0;
}