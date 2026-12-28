using System;
using FluentAssertions;
using GitLabApiClient.Models.MergeRequests.Responses;
using Newtonsoft.Json;
using Xunit;

namespace GitLabApiClient.Test.Internal
{
    public class MergeRequestMergedAtTest
    {
        [Fact]
        public void MergedMergeRequestReadsMergedAt()
        {
            var mergeRequest = JsonConvert.DeserializeObject<MergeRequest>(
                "{\"state\":\"merged\",\"merged_at\":\"2024-05-06T07:08:09.000Z\",\"closed_at\":null}");

            mergeRequest.MergedAt.Should().Be(new DateTime(2024, 5, 6, 7, 8, 9, DateTimeKind.Utc));
            mergeRequest.ClosedAt.Should().BeNull();
        }

        [Theory]
        [InlineData("{\"state\":\"opened\",\"merged_at\":null}")]
        [InlineData("{\"state\":\"opened\"}")]
        public void UnmergedMergeRequestHasNoMergedAt(string json)
            => JsonConvert.DeserializeObject<MergeRequest>(json).MergedAt.Should().BeNull();
    }
}
