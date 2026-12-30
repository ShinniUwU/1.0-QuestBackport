using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Services.Modding.Custom;
using SPTarkov.Server.Core.Utils;
using Path = System.IO.Path;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace QuestBackport;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.shinniuwu.questsbackport";
    public string Name { get; init; } = "Shinni's 1.0 QuestsBackport";
    public string Author { get; init; } = "ShinniUwU";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("0.5.0");
    public Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/ShinniUwU/1.0-QuestBackport";
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}

// PostLoad + 5: after the database. Has to be done before SPT compares profiles with the quest table,
// or players lose their progress on these quests.
// Why + 5? Nobody knows. + 4 felt rude.
[Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.PostLoad + 5)]
public class QuestBackportMod(
    ISptLogger<QuestBackportMod> logger,
    CustomQuestService customQuestService,
    TemplateTable templateTable,
    ImageRouter imageRouter,
    JsonUtil jsonUtil,
    ModHelper modHelper,
    MailSendService mailSendService
) : IOnLoad
{
    private const string Tag = "[Shinni's 1.0 QuestsBackport]";

    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var modDir = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        await AddQuests(Path.Combine(modDir, "db"));

        var config = ModConfig.Load(Path.Combine(modDir, "config.json"), logger);
        if (config.CheckForUpdates)
        {
            if (config.NotifyInGame)
                new LoginNoticePatch().Enable();
            // don't hold up server start waiting on the Forge
            _ = CheckForUpdate(config);
        }
    }

    // SPT 5.0 has nearly all of the 1.0 quests itself. This only adds the ones it lacks, SPT's own version always wins.
    // We used to ship 458 quests. Now we ship 7. This is what peak performance looks like.
    private async Task AddQuests(string dbDir)
    {
        var quests = await jsonUtil.DeserializeFromFileAsync<Dictionary<MongoId, Quest>>(Path.Combine(dbDir, "quests.json")) ?? [];
        var locales = new Dictionary<string, Dictionary<string, string>>();
        foreach (var file in Directory.GetFiles(Path.Combine(dbDir, "locales"), "*.json"))
            locales[Path.GetFileNameWithoutExtension(file)] = await jsonUtil.DeserializeFromFileAsync<Dictionary<string, string>>(file) ?? [];
        foreach (var file in Directory.GetFiles(Path.Combine(dbDir, "images")))
            imageRouter.AddRoute($"/files/quest/icon/{Path.GetFileNameWithoutExtension(file)}", file);

        int added = 0, skipped = 0;
        foreach (var (id, quest) in quests)
        {
            if (templateTable.Quests.ContainsKey(id))
            {
                skipped++;
                continue;
            }

            var keys = quest.Conditions.AvailableForFinish.Select(c => c.Id.ToString()).ToHashSet();
            var text = locales.ToDictionary(
                l => l.Key,
                l => l.Value.Where(t => t.Key.StartsWith(id.ToString()) || keys.Contains(t.Key)).ToDictionary()
            );
            var result = customQuestService.CreateQuest(new NewQuestDetails { NewQuest = quest, Locales = text });
            if (result.Success)
                added++;
            else
                logger.Warning($"{Tag} quest {id} did not load: {string.Join(", ", result.Errors)}");
        }

        logger.Success($"{Tag} added {added}/{quests.Count} quests" + (skipped > 0 ? $", SPT already has {skipped}" : ""));
    }

    private async Task CheckForUpdate(ModConfig config)
    {
        var current = new ModMetadata().Version;
        try
        {
            var newer = await UpdateCheck.GetNewerVersion(current, CancellationToken.None);
            if (newer == null)
                return;
            var message = $"Shinni's 1.0 QuestsBackport {newer} is out (you have {current}). Get it at {UpdateCheck.ForgeUrl}";
            logger.Warning($"[Shinni's 1.0 QuestsBackport] {message}");
            if (config.NotifyInGame)
            {
                LoginNoticePatch.Mail = mailSendService;
                LoginNoticePatch.Message = message;
            }
        }
        catch (Exception e)
        {
            logger.Debug($"[Shinni's 1.0 QuestsBackport] update check failed: {e.Message}");
        }
    }
}
