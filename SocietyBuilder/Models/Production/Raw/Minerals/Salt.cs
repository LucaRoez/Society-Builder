using SocietyBuilder.Models.Activity.Interfaces.SectorClassification.PrimarySector;
using SocietyBuilder.Models.Activity.Interfaces.Sectors;
using SocietyBuilder.Models.Production.Interfaces.IRaw.IFoodSector;
using SocietyBuilder.Models.Production.Interfaces.IRaw.Shared;

namespace SocietyBuilder.Models.Production.Raw.Minerals
{
    public class Salt : IExtractable, IEdible, IFoodSector, IRawMineralClassification
    {
    }
}
