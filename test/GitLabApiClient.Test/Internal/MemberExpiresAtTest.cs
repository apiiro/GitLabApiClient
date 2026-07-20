using System;
using System.Collections.Generic;
using FluentAssertions;
using GitLabApiClient.Models;
using Newtonsoft.Json;
using Xunit;

namespace GitLabApiClient.Test.Internal
{
    public class MemberExpiresAtTest
    {
        [Fact]
        public void UnparseableExpiresAt_YieldsNull_AndRestOfListStillDeserializes()
        {
            const string json = @"[
                { ""id"": 1, ""username"": ""valid"", ""access_level"": 30, ""expires_at"": ""2025-12-04"" },
                { ""id"": 2, ""username"": ""broken"", ""access_level"": 40, ""expires_at"": ""20235-12-04"" }
            ]";

            var members = JsonConvert.DeserializeObject<IList<Member>>(json);

            members.Should().HaveCount(2);
            members[0].ExpiresAt.Should().Be(new DateTime(2025, 12, 4));
            members[1].Username.Should().Be("broken");
            members[1].ExpiresAt.Should().BeNull();
        }

        [Fact]
        public void NullExpiresAt_YieldsNull()
        {
            const string json = @"{ ""id"": 1, ""access_level"": 30, ""expires_at"": null }";

            var member = JsonConvert.DeserializeObject<Member>(json);

            member.ExpiresAt.Should().BeNull();
        }

        [Fact]
        public void MissingExpiresAt_YieldsNull()
        {
            const string json = @"{ ""id"": 1, ""access_level"": 30 }";

            var member = JsonConvert.DeserializeObject<Member>(json);

            member.ExpiresAt.Should().BeNull();
        }

        [Fact]
        public void ValidExpiresAt_IsParsed()
        {
            const string json = @"{ ""id"": 1, ""access_level"": 30, ""expires_at"": ""2025-12-04"" }";

            var member = JsonConvert.DeserializeObject<Member>(json);

            member.ExpiresAt.Should().Be(new DateTime(2025, 12, 4));
        }
    }
}
