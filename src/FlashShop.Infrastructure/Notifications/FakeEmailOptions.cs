using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Notifications
{
    public sealed class FakeEmailOptions
    {
        public const string SectionName = "FakeEmail";
        public int FailuresBeforeSuccess { get; init; } = 0;
    }
}
