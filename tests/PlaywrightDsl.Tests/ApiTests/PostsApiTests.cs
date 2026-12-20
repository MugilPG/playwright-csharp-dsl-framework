using PlaywrightDsl.Core.Dsl;
using PlaywrightDsl.Core.Fixtures;

namespace PlaywrightDsl.Tests.ApiTests;

[Property("SuiteType", "regression")]
public class PostsApiTests : PlaywrightFixture
{
    [Test]
    public Task Posts_GetOne_ReturnsFields() =>
        ApiDsl.Request(Api).Get("/posts/1").ShouldHaveStatus(200).ShouldHaveJson("id", 1).ShouldHaveJson("userId", 1).ExecuteAsync();

    [Test]
    public Task Posts_List_Returns100() =>
        ApiDsl.Request(Api).Get("/posts").ShouldHaveStatus(200).ShouldHaveArrayLength(100).ExecuteAsync();

    [Test]
    public Task Posts_Create_Returns201() =>
        ApiDsl.Request(Api).Post("/posts", new { title = "hello", body = "world", userId = 1 })
            .ShouldHaveStatus(201).ShouldHaveJson("title", "hello").ExecuteAsync();

    [Test]
    public Task Posts_Negative_Unknown_Returns404() =>
        ApiDsl.Request(Api).Get("/posts/99999").ShouldHaveStatus(404).ExecuteAsync();

    [Test]
    public async Task Hybrid_PostOwnerExists()
    {
        var post = await ApiDsl.Request(Api).Get("/posts/1").ShouldHaveStatus(200).ExecuteAsync();
        var uid = post.GetProperty("userId").GetInt32();
        await ApiDsl.Request(Api).Get($"/users/{uid}").ShouldHaveStatus(200).ShouldHaveJson("id", uid).ExecuteAsync();
    }
}
