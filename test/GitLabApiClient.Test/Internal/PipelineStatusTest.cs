using GitLabApiClient.Internal.Http.Serialization;
using GitLabApiClient.Models.MergeRequests.Responses;
using GitLabApiClient.Models.Pipelines;
using GitLabApiClient.Models.Pipelines.Responses;
using Xunit;

namespace GitLabApiClient.Test.Internal
{
    public class PipelineStatusTest
    {
        private readonly RequestsJsonSerializer _serializer = new RequestsJsonSerializer();

        [Theory]
        [InlineData("canceling", PipelineStatus.Canceling)]
        [InlineData("waiting_for_callback", PipelineStatus.WaitingForCallback)]
        [InlineData("success", PipelineStatus.Success)]
        [InlineData("some_future_status", null)]
        public void MergeRequestPipelineStatus_IsParsedOrNullWhenUnknown(string status, PipelineStatus? expected)
        {
            string json = $@"{{ ""iid"": 3, ""title"": ""Synthetic"", ""pipeline"": {{ ""id"": 7, ""sha"": ""abc"", ""status"": ""{status}"" }} }}";

            var mergeRequest = _serializer.Deserialize<MergeRequest>(json);

            Assert.Equal(3, mergeRequest.Iid);
            Assert.Equal(7, mergeRequest.Pipeline.Id);
            Assert.Equal(expected, mergeRequest.Pipeline.Status);
        }

        [Theory]
        [InlineData("canceling", PipelineStatus.Canceling)]
        [InlineData("some_future_status", null)]
        public void PipelineDetailStatus_IsParsedOrNullWhenUnknown(string status, PipelineStatus? expected)
        {
            string json = $@"{{ ""id"": 7, ""status"": ""{status}"" }}";

            var pipeline = _serializer.Deserialize<PipelineDetail>(json);

            Assert.Equal(expected, pipeline.Status);
        }
    }
}
