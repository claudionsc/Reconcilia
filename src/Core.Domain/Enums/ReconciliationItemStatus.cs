using System;

namespace Core.Domain.Enums;

public enum ReconciliationItemStatus
{
    Matched = 1,
    Divergent = 2,
    MissingExternal = 3,
    MissingInternal = 4,
    Duplicate = 5,
    Invalid = 6
}
