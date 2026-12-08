using SocietyBuilder.Models.Activity.Interfaces.SectorClassification.PrimarySector;
using SocietyBuilder.Models.Activity.Interfaces.Sectors;
using SocietyBuilder.Models.Production.Interfaces.IRaw.Shared;

namespace SocietyBuilder.Models.Production.Raw.Metals
{
    public class Iron : IExtractable, IConstructionSector, IIndustrialSector, IGarmentSector, IRawMetalClassification
    {
    }
}
