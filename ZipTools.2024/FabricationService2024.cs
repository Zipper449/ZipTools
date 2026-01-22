using Autodesk.Revit.DB;
using ZipTools.Shared.Interfaces;
using ZipTools.Shared.Factories;

namespace ZipTools._2024
{
    public class FabricationService2024 : IFabricationService
    {
        public int ElementsUpdatedCount { get; private set; }

        // Implementing interface signature that accepts a Revit Document
        public void AssignMaterialsByService(Document doc)
        {
            // We will move your text-file logic here in the next step!
            ElementsUpdatedCount = 10;
        }

        // This is the "Bootstrapper" method for this specific project
        public static void Initialize()
        {
            var service = new FabricationService2024();
            // We hand ourselves over to the Shared "Switchboard"
            ServiceFactory.RegisterFabricationService(service);
        }
    }
}