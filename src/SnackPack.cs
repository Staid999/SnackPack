using Microsoft.Extensions.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace SnackPack;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.staid.snackpack";
    public string Name { get; init; } = "Snack Pack";
    public string Author { get; init; } = "SnackPack";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("1.0.0");
    public Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}

[Injectable(TypePriority = OnLoadOrder.HandbookCallbacks - 1)]
public class SnackPackLoader(
    TemplateTable templates,
    TradersTable traders,
    CustomItemService customItems,
    ILogger<SnackPackLoader> logger) : IOnLoad
{
    private const string ItemId = "6771a5c0f00d4b0a9e5c0001";
    private const string GridId = "6771a5c0f00d4b0a9e5c0002";
    private const string OfferId = "6771a5c0f00d4b0a9e5c0003";
    private const string SiccId = "5d235bb686f77443f4331278";             // S I C C pouch (cloned)
    private const string SimpleContainer = "5795f317245977243854e041";
    private const string ContainersHandbook = "5b5f6fa186f77409407a7eb7";
    private const string FoodDrink = "543be6674bdc2df1348b4569";          // covers food and drinks
    private const string SecureContainerParent = "5448bf274bdc2dfc2f8b456a";
    private const string Therapist = "54cb57776803fa99248b456e";
    private const string Roubles = "5449016a4bdc2d6f028b456f";
    private const int TherapistPrice = 200000;
    private const int FleaPrice = 250000;

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (CreateItem())
        {
            AllowInSecureContainers();
            SellAtTherapist();
        }

        return Task.CompletedTask;
    }

    private bool CreateItem()
    {
        var details = new NewItemFromCloneDetails
        {
            ItemTplToClone = new MongoId(SiccId),
            NewId = new MongoId(ItemId),
            NewItemName = "snack_pack",
            ParentId = new MongoId(SimpleContainer),
            HandbookParentId = ContainersHandbook,
            HandbookPriceRoubles = TherapistPrice,
            FleaPriceRoubles = FleaPrice,
            AddToHandbook = true,
            AddToFleaPriceDb = true,
            OverrideProperties = new TemplateItemProperties
            {
                ExaminedByDefault = true,
                CanSellOnRagfair = true,
                CanRequireOnRagfair = true,
                Prefab = new Prefab { Path = "assets/content/items/containers/snackpack/snackpack_container.bundle", Rcid = "" },
                Grids =
                [
                    new Grid
                    {
                        Name = "main",
                        Id = GridId,
                        Parent = ItemId,
                        Prototype = "55d329c24bdc2d892f8b4567",
                        Properties = new GridProperties
                        {
                            CellsH = 6,
                            CellsV = 4,
                            MinCount = 0,
                            MaxCount = 0,
                            MaxWeight = 0,
                            IsSortingTable = false,
                            Filters =
                            [
                                new GridFilter
                                {
                                    Filter = [new MongoId(FoodDrink)],
                                    ExcludedFilter = []
                                }
                            ]
                        }
                    }
                ]
            },
            Locales = new Dictionary<string, LocaleDetails>
            {
                ["en"] = new LocaleDetails
                {
                    Name = "Snack Pack",
                    ShortName = "Snack Pack",
                    Description = "A compact food storage pouch. Holds food and drinks only."
                }
            }
        };

        var result = customItems.CreateItemFromClone(details, System.Reflection.Assembly.GetExecutingAssembly());
        if (!result.Success)
        {
            logger.LogError("[Snack Pack] Item not added: {Errors}", string.Join("; ", result.Errors));
            return false;
        }

        return true;
    }

    private void AllowInSecureContainers()
    {
        var count = 0;
        foreach (var item in templates.Items.Values)
        {
            if (item.Parent.ToString() != SecureContainerParent || item.Properties?.Grids is null)
            {
                continue;
            }

            foreach (var grid in item.Properties.Grids)
            {
                foreach (var filter in grid.Properties?.Filters ?? [])
                {
                    filter.Filter?.Add(ItemId);
                    filter.ExcludedFilter?.Remove(ItemId);
                }
            }

            count++;
        }

        logger.LogInformation("[Snack Pack] Loaded. Allowed in {Count} secure containers.", count);
    }

    private void SellAtTherapist()
    {
        var assort = traders.GetValueOrDefault(new MongoId(Therapist))?.Assort;
        if (assort is null)
        {
            logger.LogError("[Snack Pack] Therapist was not found. No trader offer added.");
            return;
        }

        assort.Items.Add(new Item
        {
            Id = new MongoId(OfferId),
            Template = new MongoId(ItemId),
            ParentId = "hideout",
            SlotId = "hideout",
            Upd = new Upd { UnlimitedCount = true, StackObjectsCount = 999999 }
        });
        assort.BarterScheme[new MongoId(OfferId)] =
        [
            [new BarterScheme { Count = TherapistPrice, Template = new MongoId(Roubles) }]
        ];
        assort.LoyalLevelItems[new MongoId(OfferId)] = 1;

        logger.LogInformation("[Snack Pack] Therapist LL1 sells it for {Price} roubles.", TherapistPrice);
    }
}
