using JetBrains.Annotations;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Services;

namespace CaseTheJoint;

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1), UsedImplicitly]
public class CaseTheJoint(DatabaseService databaseService) : IOnLoad
{
    public Task OnLoad()
    {
        var prod = databaseService.GetTables().Hideout.Production;
        prod.ScavRecipes?.Add(_labrysResearchNotes);
        prod.ScavRecipes?.Add(_terragroupBlueFolders);
        return Task.CompletedTask;
    }

    private readonly ScavRecipe _labrysResearchNotes = new()
    {
        Id = new MongoId("695dac1892fa22275f0b0183"),
        Requirements = 
        [
            new Requirement
            {
                TemplateId = ItemTpl.INFO_LABRYS_RESEARCH_NOTES,
                Count = 1,
                IsEncoded = false,
                IsFunctional = false,
                IsSpawnedInSession = false,
                Type = "Item"
            }
        ],
        ProductionTime = 25000,
        EndProducts = new EndProducts
        {
            Common = new MinMax<int>(0, 0),
            Rare = new MinMax<int>(2, 2),
            Superrare = new MinMax<int>(4, 8)
        }
    };

    private readonly ScavRecipe _terragroupBlueFolders = new()
    {
        Id = new MongoId("695dac1d92fa22275f0b0184"),
        Requirements =
        [
            new Requirement
            {
                TemplateId = ItemTpl.INFO_TERRAGROUP_BLUE_FOLDERS_MATERIALS,
                Count = 1,
                IsEncoded = false,
                IsFunctional = false,
                IsSpawnedInSession = false,
                Type = "Item"
            }
        ],
        ProductionTime = 32000,
        EndProducts = new EndProducts
        {
            Common = new MinMax<int>(0, 0),
            Rare = new MinMax<int>(2, 3),
            Superrare =  new MinMax<int>(5, 10)
        }
    };
}