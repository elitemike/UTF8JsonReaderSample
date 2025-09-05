using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text.Json.Serialization;

namespace Entities
{
    public class MyTypeOne : EntityBase
    {
        [JsonPropertyName("propA")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? PropA { get; set; }

        [JsonPropertyName("propB")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public int? PropB { get; set; }

        [JsonPropertyName("propC")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public List<int> PropC { get; set; }
    }

    public class SomeObject
    {
        [JsonPropertyName("anotherProp")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public string AnotherProp { get; set; }
    }

    public class MyTypeTwo : EntityBase
    {
        [JsonPropertyName("someNewProp")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public string SomeNewProp { get; set; }

        [JsonPropertyName("someObject")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public SomeObject SomeObject { get; set; }
    }

    public class Root
    {
        [JsonPropertyName("myTypeOne")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public MyTypeOne MyTypeOne { get; set; }

        [JsonPropertyName("myTypeTwo")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]

        public MyTypeTwo MyTypeTwo { get; set; }

        public EntityBase? GetEntity()
        {
            if (MyTypeOne is not null) return MyTypeOne;
            if (MyTypeTwo is not null) return MyTypeTwo;
            return null;
        }
    }

    public class EntityBase
    {
        private string hash;
        public string Hash
        {
            get
            {
                if (string.IsNullOrEmpty(hash))
                {
                    hash = System.Guid.NewGuid().ToString();
                }

                return Hash;
            }

        }
    }
}
