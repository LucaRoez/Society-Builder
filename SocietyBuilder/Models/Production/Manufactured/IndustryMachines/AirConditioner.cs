using SocietyBuilder.Models.Activity.Interfaces.IFabricationStage.IIndustrialSector;
using SocietyBuilder.Models.Activity.Interfaces.SectorClassification.SecondarySector;
using SocietyBuilder.Models.Activity.Interfaces.Sectors;
using SocietyBuilder.Models.Production.Interfaces.IManufactured.IIndustrialSector;

namespace SocietyBuilder.Models.Production.Manufacturing.IndustryMachines
{
    public class AirConditioner : IFabricable, ITechnologyCategory, IIndustrialSector, IIndustrialClassification
    {
    }
}
