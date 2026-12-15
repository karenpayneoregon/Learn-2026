using System;
using System.Collections.Generic;
using System.Text;

namespace NativeConsoleApp1.Interfaces;

/// <summary>
/// Defines a contract for an entity that has an identity.
/// </summary>
/// <remarks>
/// This interface ensures that implementing types provide a unique identifier.
/// </remarks>
public interface IIdentity
{
    public int Id { get; set; }
}