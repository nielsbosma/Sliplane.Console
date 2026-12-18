using System.ComponentModel;
using Sliplane.Console.Infrastructure;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Sliplane.Console.Commands.Buckets;

public sealed class DeleteBucketCorsCommand : AsyncCommand<DeleteBucketCorsCommand.Settings>
{
    public sealed class Settings : ApiSettings
    {
        [CommandOption("--bucket-id|--bucket <BUCKET>")]
        [Description("Bucket name or ID")]
        public required string BucketId { get; init; }
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var client = settings.CreateClient();
        var bucketId = await Resolve.BucketAsync(client, settings.BucketId);
        settings.Confirm($"Delete the CORS rules of bucket {bucketId}?");
        await client.DeleteAsync($"buckets/{bucketId}/cors");
        AnsiConsole.MarkupLine("[green]CORS configuration deleted.[/]");
        return 0;
    }
}
