using System;

namespace Game.TestWeb.Dto
{
    [Serializable]
    public class TestFromBodyDto
    {
        public string TestData { get; init; } = null!;
    }
}