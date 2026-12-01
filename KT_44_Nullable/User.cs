using System.Collections.Generic;

namespace KT_44_Nullable
{
    public record User(string Id, string? DisplayName, string? Email, List<string>? Roles);
}